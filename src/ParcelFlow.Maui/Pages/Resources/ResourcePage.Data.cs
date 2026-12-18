using System.Collections.ObjectModel;
using System.Globalization;
using System.Text.Json.Nodes;

namespace ParcelFlow.Maui.Pages.Resources;

public partial class ResourcePage
{
    private readonly ObservableCollection<ListRow> _visibleRows = [];

    internal ObservableCollection<ListRow> VisibleRows => _visibleRows;

    private void CancelPendingSearchReload()
    {
        _searchDebounce?.Cancel();
        _searchDebounce = null;
    }

    private async Task ReloadAfterMutationAsync(string? selectEntityId = null, bool clearSearch = false)
    {
        CancelPendingSearchReload();
        if (clearSearch)
            SearchInput.Text = string.Empty;

        await LoadPageAsync(1);
        if (string.IsNullOrWhiteSpace(selectEntityId))
            return;

        var row = _rows.FirstOrDefault(item =>
            string.Equals(item.Id, selectEntityId, StringComparison.OrdinalIgnoreCase));
        if (row is null)
            return;

        ResourceCollection.SelectedItem = row;
    }

    private async Task LoadPageAsync(int page)
    {
        CancelPendingSearchReload();

        var request = new CancellationTokenSource();
        var previous = _activeLoad;
        _activeLoad = request;
        previous?.Cancel();

        await _loadSemaphore.WaitAsync();
        try
        {
            if (!ReferenceEquals(_activeLoad, request))
                return;

            BeginLoad();
            var targetPage = Math.Max(1, page);
            var path = BuildLoadPath(targetPage);
            var node = await _api.GetAsync(path, request.Token);
            request.Token.ThrowIfCancellationRequested();
            if (!ReferenceEquals(_activeLoad, request))
                return;

            _rows.Clear();
            MergeRows(ExtractItems(node));
            _page = targetPage;
            _totalCount = ReadTotalCount(node);
            if (!_definition.Paged)
                _totalCount = _rows.Count;
            ApplySearch();
            UpdateCountAndFeedback();
            UpdatePager();
            await ApplyPendingSelectionAsync();
        }
        catch (OperationCanceledException) when (request.IsCancellationRequested)
        {
        }
        catch (Exception exception)
        {
            if (ReferenceEquals(_activeLoad, request))
            {
                FeedbackLabel.Text = "Błąd API: " + exception.GetBaseException().Message;
                FeedbackLabel.SetDynamicResource(Label.TextColorProperty, "AppDanger");
            }
        }
        finally
        {
            if (ReferenceEquals(_activeLoad, request))
                EndLoad();
            _loadSemaphore.Release();
            request.Dispose();
        }
    }

    private void BeginLoad()
    {
        _loading = true;
        FeedbackLabel.Text = UiText.FetchingData;
        FeedbackLabel.SetDynamicResource(Label.TextColorProperty, "AppMuted");
        LoadingIndicator.IsVisible = true;
        LoadingIndicator.IsRunning = true;
        RefreshButton.IsEnabled = false;
        PrevPageButton.IsEnabled = false;
        NextPageButton.IsEnabled = false;

        _rows.Clear();
        ResourceCollection.SelectedItem = null;
        SelectionHint.IsVisible = true;
        SelectionHint.Text = UiText.SelectRecordHint;
        DetailLayout.Clear();
        DetailActions.Clear();
    }

    private void EndLoad()
    {
        _activeLoad = null;
        _loading = false;
        LoadingIndicator.IsRunning = false;
        LoadingIndicator.IsVisible = false;
        RefreshButton.IsEnabled = true;
        UpdatePager();
    }

    private void UpdatePager()
    {
        if (!_definition.Paged)
        {
            PrevPageButton.IsVisible = false;
            NextPageButton.IsVisible = false;
            PageLabel.Text = _totalCount.ToString(CultureInfo.InvariantCulture) + " rekordów";
            return;
        }

        PrevPageButton.IsVisible = true;
        NextPageButton.IsVisible = true;
        PrevPageButton.Text = UiText.PreviousPage;
        NextPageButton.Text = UiText.NextPage;

        if (_totalCount == 0)
        {
            PageLabel.Text = UiText.PageLabelEmpty;
            PrevPageButton.IsEnabled = false;
            NextPageButton.IsEnabled = false;
            return;
        }

        var totalPages = TotalPages;
        var from = ((_page - 1) * _pageSize) + 1;
        var to = Math.Min(_page * _pageSize, _totalCount);
        PageLabel.Text =
            from.ToString(CultureInfo.InvariantCulture) + "–" +
            to.ToString(CultureInfo.InvariantCulture) + " / " +
            _totalCount.ToString(CultureInfo.InvariantCulture) +
            " · strona " +
            _page.ToString(CultureInfo.InvariantCulture) + " / " +
            totalPages.ToString(CultureInfo.InvariantCulture);
        PrevPageButton.IsEnabled = !_loading && _page > 1;
        NextPageButton.IsEnabled = !_loading && _page < totalPages;
    }

    private string BuildLoadPath(int targetPage)
    {
        if (!_definition.Paged)
            return _definition.Endpoint;

        return new PagedQuery(
            _definition.Endpoint,
            _sortBy,
            SearchInput.Text?.Trim(),
            targetPage,
            _pageSize,
            _sortDir).ToPath();
    }

    private static JsonArray ExtractItems(JsonNode? node) => node switch
    {
        JsonArray array => array,
        JsonObject obj when obj[JsonFields.Items] is JsonArray pagedItems => pagedItems,
        _ => [],
    };

    private void MergeRows(JsonArray items)
    {
        foreach (var item in items.OfType<JsonObject>())
        {
            var row = MapRow(item);
            if (_rows.All(existing => !string.Equals(existing.Id, row.Id, StringComparison.OrdinalIgnoreCase)))
                _rows.Add(row);
        }
    }

    private int ReadTotalCount(JsonNode? node)
    {
        if (node is JsonObject paged &&
            int.TryParse(Json.GetText(paged, JsonFields.TotalCount, "0"), NumberStyles.Integer,
                CultureInfo.InvariantCulture, out var total))
        {
            return total;
        }

        return _rows.Count;
    }

    private void UpdateCountAndFeedback()
    {
        CountLabel.Text = _definition.Paged
            ? $"{_rows.Count} na stronie · {_totalCount} łącznie"
            : $"{_rows.Count} rekordów";

        FeedbackLabel.Text = _rows.Count == 0
            ? UiText.NoData
            : $"Dane pobrane z ParcelFlow API · strona {_page}";
        FeedbackLabel.SetDynamicResource(Label.TextColorProperty, "AppMuted");
    }

    private async void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (_creating)
            return;

        _searchDebounce?.Cancel();
        var debounce = new CancellationTokenSource();
        _searchDebounce = debounce;

        try
        {
            await Task.Delay(350, debounce.Token);
            if (_definition.Paged)
                await LoadPageAsync(1);
            else
                ApplySearch();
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

    private ListRow MapRow(JsonObject item)
    {
        var title = Json.GetText(item, _definition.TitleField);
        var subtitleParts = _definition.SubtitleFields
            .Select(field => Json.GetText(item, field, string.Empty))
            .Where(value => !string.IsNullOrWhiteSpace(value) && value != "—");
        var subtitle = string.Join(" · ", subtitleParts);
        var status = Json.GetText(item, _definition.StatusField, string.Empty);
        var meta = _definition.MetaField is null
            ? string.Empty
            : Json.GetText(item, _definition.MetaField, string.Empty);

        if (_definition.FormatMetaAsMoney)
            meta = Json.FormatMoney(meta);

        return new ListRow
        {
            Id = Json.GetText(item, JsonFields.Id, Guid.NewGuid().ToString()),
            Title = title,
            Subtitle = subtitle,
            Status = StatusLabel.Translate(status, _kind),
            Meta = meta,
            Data = (JsonObject)item.DeepClone(),
            IconGlyph = Icons.Glyph(_definition.Icon),
        };
    }

    private void ApplySearch()
    {
        var query = SearchInput.Text?.Trim();
        IEnumerable<ListRow> filtered = string.IsNullOrWhiteSpace(query)
            ? _rows
            : _rows.Where(row =>
                row.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                row.Subtitle.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                row.Status.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                row.Meta.Contains(query, StringComparison.OrdinalIgnoreCase));

        if (!_definition.Paged || !string.IsNullOrWhiteSpace(query))
            filtered = SortVisibleRows(filtered);

        var visible = filtered.ToList();
        _visibleRows.Clear();
        foreach (var row in visible)
            _visibleRows.Add(row);

        if (!_definition.Paged)
            CountLabel.Text = visible.Count + " rekordów";
    }

    private IEnumerable<ListRow> SortVisibleRows(IEnumerable<ListRow> rows)
    {
        var descending = string.Equals(_sortDir, "desc", StringComparison.OrdinalIgnoreCase);
        return descending
            ? rows.OrderByDescending(SortKey, StringComparer.OrdinalIgnoreCase)
            : rows.OrderBy(SortKey, StringComparer.OrdinalIgnoreCase);
    }

    private string SortKey(ListRow row) =>
        Json.GetText(row.Data, _sortBy, string.Empty);

    private async void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        var version = Interlocked.Increment(ref _selectionVersion);
        if (e.CurrentSelection.FirstOrDefault() is not ListRow row)
        {
            SelectionHint.IsVisible = true;
            return;
        }

        SelectionHint.IsVisible = true;
        SelectionHint.Text = UiText.FetchingDetails;
        DetailLayout.Clear();
        DetailActions.Clear();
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
            await BuildDetailActionsAsync(row, detail);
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
            DetailLayout.Add(errorLabel);
        }
    }

    private void AddDetailFields(JsonObject detail)
    {
        foreach (var property in detail)
        {
            if (DetailFormatter.ShouldSkipProperty(property.Key) ||
                EntityRelations.IsRelationIdField(property.Key))
                continue;

            DetailLayout.Add(new DetailField(
                DetailFormatter.FormatPropertyName(property.Key),
                DetailFormatter.FormatValue(property.Key, property.Value),
                Icons.Key(DetailFormatter.GetFieldIcon(property.Key))));
        }

        AddRelatedRecordLinks(detail);
    }

    private void AddRelatedRecordLinks(JsonObject detail)
    {
        var links = EntityRelations.FromDetail(detail)
            .Where(link =>
                link.Kind != _kind ||
                !string.Equals(link.EntityId, Json.GetText(detail, JsonFields.Id, string.Empty),
                    StringComparison.OrdinalIgnoreCase))
            .ToArray();
        if (links.Length == 0)
            return;

        DetailLayout.Add(new SectionHeader(
            UiText.RelatedRecords,
            "Kliknij, aby otworzyć powiązany rejestr.",
            Icons.Key(AppIcon.Open))
        {
            Margin = new Thickness(0, 8, 0, 2),
        });

        foreach (var link in links)
        {
            var card = new DataCard(
                link.ActionLabel,
                link.DisplayLabel,
                ResourceDefinition.For(link.Kind).Title,
                Icons.Key(AppIcon.Open),
                isInteractive: true);
            var target = link;
            card.Clicked += async (_, _) =>
            {
                try
                {
                    await ResourceNavigator.OpenAsync(
                        this,
                        target.Kind,
                        _api,
                        _session,
                        target.EntityId,
                        searchHint: target.DisplayLabel);
                }
                catch (Exception exception)
                {
                    await DisplayAlertAsync(
                        UiText.OperationFailedTitle,
                        exception.GetBaseException().Message,
                        UiText.Ok);
                }
            };
            DetailLayout.Add(card);
        }
    }

    private async Task ApplyPendingSelectionAsync()
    {
        if (string.IsNullOrWhiteSpace(_pendingSelectId))
            return;

        var id = _pendingSelectId;
        var row = FindRowById(id) ?? await ResolveMissingRowAsync(id);
        if (row is null)
            return;

        if (_rows.All(existing => !string.Equals(existing.Id, row.Id, StringComparison.OrdinalIgnoreCase)))
            _rows.Insert(0, row);

        // Keep the deep-linked row visible even when the search box has a hint.
        if (!_visibleRows.Any(item => string.Equals(item.Id, row.Id, StringComparison.OrdinalIgnoreCase)))
            _visibleRows.Insert(0, row);

        _pendingSelectId = null;
        ResourceCollection.SelectedItem = null;
        ResourceCollection.SelectedItem = row;
        ResourceCollection.ScrollTo(row, position: ScrollToPosition.Center, animate: false);
    }

    private ListRow? FindRowById(string id) =>
        _visibleRows.FirstOrDefault(item => string.Equals(item.Id, id, StringComparison.OrdinalIgnoreCase))
        ?? _rows.FirstOrDefault(item => string.Equals(item.Id, id, StringComparison.OrdinalIgnoreCase));

    private async Task<ListRow?> ResolveMissingRowAsync(string id)
    {
        try
        {
            if (_definition.HasDetail &&
                await _api.GetAsync(_definition.DetailEndpoint + Uri.EscapeDataString(id)) is JsonObject detail)
            {
                return MapRow(detail);
            }

            // Masters without detail endpoint: try lookup catalogs.
            var lookupPath = _kind switch
            {
                ResourceKind.Customers => ApiRoutes.Lookups.Customers,
                ResourceKind.Products => ApiRoutes.Lookups.Products,
                _ => null,
            };
            if (lookupPath is null)
                return null;

            var match = (await _api.GetArrayAsync(lookupPath))
                .OfType<JsonObject>()
                .FirstOrDefault(item =>
                    string.Equals(Json.GetText(item, JsonFields.Id, string.Empty), id,
                        StringComparison.OrdinalIgnoreCase));
            return match is null ? null : MapRow(match);
        }
        catch
        {
            return null;
        }
    }
}
