using System.Globalization;
using System.Text.Json.Nodes;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Storage;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls.Shapes;
using Path = System.IO.Path;

namespace ParcelFlow.Maui;

public partial class NativeResourcePage
{
    private async Task LoadAsync(bool append = false)
    {
        var request = new CancellationTokenSource();
        var previous = _activeLoad;
        _activeLoad = request;
        previous?.Cancel();

        await _loadSemaphore.WaitAsync();
        try
        {
            if (!ReferenceEquals(_activeLoad, request))
                return;

            _loading = true;
            _feedback.Text = append ? "Pobieranie kolejnych rekordów..." : "Pobieranie danych z API...";
            _feedback.SetDynamicResource(Label.TextColorProperty, "AppMuted");
            LoadingIndicator.IsVisible = true;
            LoadingIndicator.IsRunning = true;
            RefreshButton.IsEnabled = false;
            LoadMoreButton.IsEnabled = false;
            LoadMoreButton.Text = append ? "Wczytywanie..." : "Wczytaj więcej";

            if (!append)
            {
                _page = 0;
                _totalCount = 0;
                _hasMore = false;
                _rows.Clear();
                ResourceCollection.SelectedItem = null;
                SelectionHint.IsVisible = true;
                SelectionHint.Text = "Wybierz rekord z listy, aby zobaczyć jego szczegóły i dostępne operacje.";
                _detail.Clear();
                _detailActions.Clear();
            }

            var targetPage = append ? _page + 1 : 1;
            var path = _definition.Endpoint;
            if (_definition.Paged)
            {
                var query = new List<string>
                {
                    "page=" + targetPage.ToString(CultureInfo.InvariantCulture),
                    "pageSize=50",
                    "sortBy=" + Uri.EscapeDataString(_definition.SortBy),
                    "sortDir=desc",
                };

                var search = SearchInput.Text?.Trim();
                if (!string.IsNullOrWhiteSpace(search))
                    query.Add("search=" + Uri.EscapeDataString(search));

                path += "?" + string.Join("&", query);
            }

            var node = await _api.GetAsync(path, request.Token);
            request.Token.ThrowIfCancellationRequested();
            if (!ReferenceEquals(_activeLoad, request))
                return;

            var items = node switch
            {
                JsonArray array => array,
                JsonObject obj when obj["items"] is JsonArray pagedItems => pagedItems,
                _ => new JsonArray(),
            };

            foreach (var item in items.OfType<JsonObject>())
            {
                var row = MapRow(item);
                if (_rows.All(existing => !string.Equals(existing.Id, row.Id, StringComparison.OrdinalIgnoreCase)))
                    _rows.Add(row);
            }

            _page = targetPage;
            _totalCount = node is JsonObject paged &&
                          int.TryParse(NativeJson.GetText(paged, "totalCount", "0"), NumberStyles.Integer,
                              CultureInfo.InvariantCulture, out var total)
                ? total
                : _rows.Count;
            _hasMore = _definition.Paged && _rows.Count < _totalCount;

            ApplySearch();
            _count.Text = _definition.Paged
                ? $"{_rows.Count} z {_totalCount} rekordów"
                : $"{_rows.Count} rekordów";

            _feedback.Text = _rows.Count == 0
                ? "Brak danych do wyświetlenia."
                : $"Dane pobrane z ParcelFlow API · {_rows.Count} z {_totalCount}";
            _feedback.SetDynamicResource(Label.TextColorProperty, "AppMuted");
        }
        catch (OperationCanceledException) when (request.IsCancellationRequested)
        {
        }
        catch (Exception exception)
        {
            if (ReferenceEquals(_activeLoad, request))
            {
                _feedback.Text = "Błąd API: " + exception.GetBaseException().Message;
                _feedback.SetDynamicResource(Label.TextColorProperty, "AppDanger");
            }
        }
        finally
        {
            if (ReferenceEquals(_activeLoad, request))
            {
                _activeLoad = null;
                _loading = false;
                LoadingIndicator.IsRunning = false;
                LoadingIndicator.IsVisible = false;
                RefreshButton.IsEnabled = true;
                LoadMoreButton.IsVisible = _hasMore;
                LoadMoreButton.IsEnabled = _hasMore;
                LoadMoreButton.Text = "Wczytaj więcej";
            }

            _loadSemaphore.Release();
            request.Dispose();
        }
    }

    private async void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
    {
        _searchDebounce?.Cancel();
        var debounce = new CancellationTokenSource();
        _searchDebounce = debounce;

        try
        {
            await Task.Delay(350, debounce.Token);
            await LoadAsync();
        }
        catch (OperationCanceledException) when (debounce.IsCancellationRequested)
        {
        }
        finally
        {
            if (ReferenceEquals(_searchDebounce, debounce))
                _searchDebounce = null;
            debounce.Dispose();
        }
    }

    private async void OnSearchPressed(object? sender, EventArgs e)
    {
        _searchDebounce?.Cancel();
        await LoadAsync();
    }

    private NativeListRow MapRow(JsonObject item)
    {
        var title = NativeJson.GetText(item, _definition.TitleField);
        var subtitleParts = _definition.SubtitleFields
            .Select(field => NativeJson.GetText(item, field, string.Empty))
            .Where(value => !string.IsNullOrWhiteSpace(value) && value != "—");
        var subtitle = string.Join(" · ", subtitleParts);
        var status = NativeJson.GetText(item, _definition.StatusField, string.Empty);
        var meta = _definition.MetaField is null
            ? string.Empty
            : NativeJson.GetText(item, _definition.MetaField, string.Empty);

        if (_kind is "products" or "orders")
        {
            meta = NativeJson.FormatMoney(meta);
        }

        return new NativeListRow
        {
            Id = NativeJson.GetText(item, "id", Guid.NewGuid().ToString()),
            Title = title,
            Subtitle = subtitle,
            Status = NativeStatusLabel.Translate(status),
            Meta = meta,
            Data = (JsonObject)item.DeepClone(),
            IconGlyph = NativeIcons.Glyph(NativeIcons.ForRoute(_kind)),
        };
    }

    private void ApplySearch()
    {
        var query = _searchBar.Text?.Trim();
        var filtered = !_definition.Paged || string.IsNullOrWhiteSpace(query)
            ? _rows
            : _rows.Where(row =>
                row.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                row.Subtitle.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                row.Status.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                row.Meta.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();

        _collection.ItemsSource = filtered.ToList();
        if (!_definition.Paged)
            _count.Text = filtered.Count + " rekordów";
    }

    private async void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        var version = Interlocked.Increment(ref _selectionVersion);
        if (e.CurrentSelection.FirstOrDefault() is not NativeListRow row)
        {
            SelectionHint.IsVisible = true;
            return;
        }

        SelectionHint.IsVisible = true;
        SelectionHint.Text = "Pobieranie szczegółów rekordu...";
        _detail.Clear();
        _detailActions.Clear();
        try
        {
            JsonObject detail = row.Data;
            if (_definition.HasDetail)
            {
                var response = await _api.GetAsync(_definition.DetailEndpoint + Uri.EscapeDataString(row.Id));
                if (version != Volatile.Read(ref _selectionVersion))
                    return;

                if (response is JsonObject detailObject)
                    detail = detailObject;
            }

            if (version != Volatile.Read(ref _selectionVersion))
                return;

            SelectionHint.IsVisible = false;
            AddDetailFields(detail);
            if (_kind == "exceptions" &&
                HasPermission("Incidents.Resolve") &&
                string.Equals(NativeJson.GetText(detail, "status", string.Empty), "Open", StringComparison.OrdinalIgnoreCase))
            {
                AddAction("Rozwiąż incydent", async () =>
                {
                    await _api.PostAsync("/api/exceptions/" + row.Id + "/resolve");
                    await LoadAsync();
                    await DisplayAlert("Incydent", "Incydent został rozwiązany.", "OK");
                });
            }

            if (_kind == "conveyors" && HasPermission("Sortation.Assign"))
            {
                AddAction("Zmień status linii", async () => await ChangeConveyorStatusAsync(row));
                AddAction("Przypisz sortowanie", SortPackageAsync);
            }

            if (_kind == "packages" && HasPermission("Packages.Label.Print"))
            {
                AddAction("Pobierz etykietę PDF", async () =>
                {
                    var bytes = await _api.DownloadAsync("/api/packages/" + row.Id + "/label.pdf");
                    var filePath = Path.Combine(FileSystem.CacheDirectory, "parcelflow-label-" + row.Id + ".pdf");
                    await File.WriteAllBytesAsync(filePath, bytes);
                    await Launcher.Default.OpenAsync(new OpenFileRequest("Etykieta paczki", new ReadOnlyFile(filePath)));
                });
                AddAction("Odśwież szczegóły", async () => await SelectAgainAsync(row));
            }
        }
        catch (Exception exception)
        {
            if (version != Volatile.Read(ref _selectionVersion))
                return;

            SelectionHint.IsVisible = false;
            var errorLabel = new Label
            {
                Text = exception.GetBaseException().Message,
                FontSize = 12,
            };
            errorLabel.SetDynamicResource(Label.TextColorProperty, "AppDanger");
            _detail.Add(errorLabel);
        }
    }

    private void AddDetailFields(JsonObject detail)
    {
        foreach (var property in detail)
        {
            if (string.Equals(property.Key, "id", StringComparison.OrdinalIgnoreCase) ||
                property.Key.EndsWith("Id", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            _detail.Add(new NativeDetailField(
                FormatPropertyName(property.Key),
                FormatDetailValue(property.Key, property.Value),
                GetFieldIcon(property.Key)));
        }
    }

    private static string GetFieldIcon(string propertyName)
    {
        if (propertyName.Contains("status", StringComparison.OrdinalIgnoreCase)) return "activity";
        if (propertyName.Contains("date", StringComparison.OrdinalIgnoreCase) ||
            propertyName.EndsWith("AtUtc", StringComparison.OrdinalIgnoreCase)) return "calendar";
        if (propertyName.Contains("amount", StringComparison.OrdinalIgnoreCase) ||
            propertyName.Contains("price", StringComparison.OrdinalIgnoreCase)) return "money";
        if (propertyName.Contains("name", StringComparison.OrdinalIgnoreCase)) return "customers";
        if (propertyName.Contains("number", StringComparison.OrdinalIgnoreCase) ||
            propertyName.Contains("code", StringComparison.OrdinalIgnoreCase)) return "orders";
        return "open";
    }

    private static string FormatDetailValue(string key, JsonNode? value)
    {
        if (value is JsonArray array)
        {
            if (array.Count == 0) return "Brak";
            return string.Join(Environment.NewLine, array.Take(8).Select(item =>
            {
                if (item is not JsonObject obj) return ParcelFlowApiClient.Text(item);
                var preferred = new[] { "productName", "productSku", "orderNumber", "packageNumber", "eventType", "status", "quantity", "notes", "occurredAtUtc" };
                return string.Join(" · ", preferred
                    .Where(name => obj[name] is not null)
                    .Select(name => ParcelFlowApiClient.Text(obj[name])));
            }));
        }

        var text = ParcelFlowApiClient.Text(value);
        return key.EndsWith("AtUtc", StringComparison.OrdinalIgnoreCase)
            ? NativeJson.FormatDate(text)
            : key.Contains("Amount", StringComparison.OrdinalIgnoreCase) || key.Contains("Price", StringComparison.OrdinalIgnoreCase)
                ? NativeJson.FormatMoney(text)
                : text;
    }

    private static string FormatPropertyName(string name)
    {
        var text = System.Text.RegularExpressions.Regex.Replace(name, "([a-z])([A-Z])", "$1 $2");
        return text switch
        {
            "Created At Utc" => "Data utworzenia",
            "Ordered At Utc" => "Data zamówienia",
            "Packed At Utc" => "Data pakowania",
            "Shipped At Utc" => "Data wysyłki",
            "Delivered At Utc" => "Data dostarczenia",
            _ => text,
        };
    }
}
