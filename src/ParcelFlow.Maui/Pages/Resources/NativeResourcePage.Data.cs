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
    private async Task LoadAsync()
    {
        if (_loading)
        {
            return;
        }

        _loading = true;
        _feedback.Text = "Pobieranie danych z API...";
        _feedback.TextColor = Color.FromArgb("#94A3B8");
        LoadingIndicator.IsVisible = true;
        LoadingIndicator.IsRunning = true;
        RefreshButton.IsEnabled = false;
        ResourceCollection.SelectedItem = null;
        SelectionHint.IsVisible = true;
        try
        {
            var path = _definition.Endpoint;
            if (_definition.Paged)
            {
                path += "?page=1&pageSize=100&sortBy=" + Uri.EscapeDataString(_definition.SortBy) + "&sortDir=desc";
            }

            var node = await _api.GetAsync(path);
            var items = node switch
            {
                JsonArray array => array,
                JsonObject obj when obj["items"] is JsonArray pagedItems => pagedItems,
                _ => new JsonArray(),
            };

            _rows.Clear();
            foreach (var item in items.OfType<JsonObject>())
            {
                _rows.Add(MapRow(item));
            }

            _count.Text = node is JsonObject paged
                ? NativeJson.GetText(paged, "totalCount", _rows.Count.ToString(CultureInfo.InvariantCulture)) + " rekordów"
                : _rows.Count + " rekordów";

            ApplySearch();
            _feedback.Text = _rows.Count == 0 ? "Brak danych do wyświetlenia." : "Dane pobrane z ParcelFlow API.";
            _detail.Clear();
            _detailActions.Clear();
        }
        catch (Exception exception)
        {
            _feedback.Text = "Błąd API: " + exception.GetBaseException().Message;
            _feedback.TextColor = Color.FromArgb("#FCA5A5");
        }
        finally
        {
            _loading = false;
            LoadingIndicator.IsRunning = false;
            LoadingIndicator.IsVisible = false;
            RefreshButton.IsEnabled = true;
        }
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
        var filtered = string.IsNullOrWhiteSpace(query)
            ? _rows
            : _rows.Where(row =>
                row.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                row.Subtitle.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                row.Status.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                row.Meta.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();

        _collection.ItemsSource = filtered;
        _count.Text = filtered.Count + " / " + _rows.Count + " rekordów";
    }

    private async void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not NativeListRow row)
        {
            SelectionHint.IsVisible = true;
            return;
        }

        SelectionHint.IsVisible = false;

        _detail.Clear();
        _detailActions.Clear();
        try
        {
            JsonObject detail = row.Data;
            if (_definition.HasDetail)
            {
                var response = await _api.GetAsync(_definition.DetailEndpoint + Uri.EscapeDataString(row.Id));
                if (response is JsonObject detailObject)
                {
                    detail = detailObject;
                }
            }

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

            var label = new Label
            {
                Text = FormatPropertyName(property.Key),
                FontSize = 10,
                FontAttributes = FontAttributes.Bold,
            };
            label.SetDynamicResource(Label.TextColorProperty, "AppMuted");
            var value = new Label
            {
                Text = FormatDetailValue(property.Key, property.Value),
                FontSize = 13,
                LineBreakMode = LineBreakMode.WordWrap,
            };
            value.SetDynamicResource(Label.TextColorProperty, "AppText");
            var fieldContent = new VerticalStackLayout
            {
                Spacing = 4,
                Children =
                {
                    new HorizontalStackLayout
                    {
                        Spacing = 7,
                        Children =
                        {
                            NativeIcons.Label(GetFieldIcon(property.Key), Color.FromArgb("#60A5FA"), 11),
                            label,
                        },
                    },
                    value,
                },
            };
            var fieldCard = new Border
            {
                Padding = new Thickness(10, 8),
                StrokeShape = new RoundRectangle { CornerRadius = 9 },
                Content = fieldContent,
            };
            fieldCard.SetDynamicResource(VisualElement.BackgroundColorProperty, "AppSurfaceRaised");
            fieldCard.SetDynamicResource(Border.StrokeProperty, "AppBorder");
            _detail.Add(fieldCard);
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
