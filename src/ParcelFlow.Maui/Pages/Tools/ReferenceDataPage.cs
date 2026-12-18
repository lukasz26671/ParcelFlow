using System.Globalization;
using System.Text.Json.Nodes;

namespace ParcelFlow.Maui.Pages.Tools;

/// <summary>
/// Read-only browser for tables without a dedicated ResourcePage (no-FK / lookup masters).
/// Tabs + local grid with client-side pagination.
/// </summary>
public sealed class ReferenceDataPage : ToolsPage
{
    private const int PageSize = 12;

    private readonly List<Button> _tabs = [];
    private readonly Dictionary<ReferenceTableKind, IReadOnlyList<ReferenceTableRow>> _cache = new();
    private VerticalStackLayout? _tableHost;
    private Label? _pageLabel;
    private Button? _prevButton;
    private Button? _nextButton;
    private int _selectedIndex;
    private int _page = 1;
    private bool _switching;

    public ReferenceDataPage(ParcelFlowApiClient api, SessionService session)
        : base(ToolKind.ReferenceData, api, session)
    {
    }

    protected override async Task LoadContentAsync()
    {
        _tabs.Clear();
        _cache.Clear();
        _selectedIndex = 0;
        _page = 1;

        AddSection(
            "Dane referencyjne",
            "Zakładki + lokalna tabela z paginacją (podgląd System.Read).",
            AppIcon.Database);

        var tabStrip = new ScrollView
        {
            Orientation = ScrollOrientation.Horizontal,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Never,
            HeightRequest = 44,
        };
        var tabRow = new HorizontalStackLayout { Spacing = 8 };
        tabStrip.Content = tabRow;
        Body.Add(tabStrip);

        for (var index = 0; index < ReferenceTableCatalog.All.Count; index++)
        {
            var table = ReferenceTableCatalog.All[index];
            var tabIndex = index;
            var button = new Button
            {
                Text = table.Title,
                FontSize = 12,
                Padding = new Thickness(14, 8),
                HeightRequest = 36,
            };
            button.Clicked += async (_, _) => await SelectTabAsync(tabIndex);
            _tabs.Add(button);
            tabRow.Add(button);
        }

        _tableHost = new VerticalStackLayout { Spacing = 10 };
        Body.Add(_tableHost);

        var pager = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Auto),
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(GridLength.Auto),
            },
            ColumnSpacing = 10,
        };
        _prevButton = new Button { Text = "Poprzednia", FontSize = 12, Padding = new Thickness(12, 6) };
        Icons.Apply(_prevButton, AppIcon.Arrow);
        _prevButton.Clicked += (_, _) =>
        {
            if (_page <= 1)
                return;
            _page--;
            RenderCurrentPage();
        };
        _pageLabel = new Label
        {
            FontSize = 12,
            HorizontalTextAlignment = TextAlignment.Center,
            VerticalTextAlignment = TextAlignment.Center,
        };
        _pageLabel.SetDynamicResource(Label.TextColorProperty, "AppMuted");
        _nextButton = new Button { Text = "Następna", FontSize = 12, Padding = new Thickness(12, 6) };
        Icons.Apply(_nextButton, AppIcon.Arrow);
        _nextButton.Clicked += (_, _) =>
        {
            var totalPages = CurrentTotalPages();
            if (_page >= totalPages)
                return;
            _page++;
            RenderCurrentPage();
        };
        pager.Add(_prevButton);
        Grid.SetColumn(_pageLabel, 1);
        pager.Add(_pageLabel);
        Grid.SetColumn(_nextButton, 2);
        pager.Add(_nextButton);
        Body.Add(pager);

        var refresh = new Button { Text = "Odśwież tabelę", HorizontalOptions = LayoutOptions.Start };
        Icons.Apply(refresh, AppIcon.Refresh);
        refresh.Clicked += async (_, _) =>
        {
            _cache.Remove(ReferenceTableCatalog.All[_selectedIndex].Kind);
            await SelectTabAsync(_selectedIndex, forceReload: true);
        };
        Body.Add(refresh);

        await SelectTabAsync(0, forceReload: true);
    }

    private async Task SelectTabAsync(int index, bool forceReload = false)
    {
        if (_tableHost is null || index < 0 || index >= ReferenceTableCatalog.All.Count)
            return;
        if (_switching)
            return;
        if (!forceReload && index == _selectedIndex && _cache.ContainsKey(ReferenceTableCatalog.All[index].Kind))
        {
            _selectedIndex = index;
            ApplyTabStyles();
            _page = 1;
            RenderCurrentPage();
            return;
        }

        _switching = true;
        try
        {
            _selectedIndex = index;
            _page = 1;
            ApplyTabStyles();

            var table = ReferenceTableCatalog.All[index];
            Feedback.Text = "Ładowanie: " + table.Title + "…";
            Feedback.SetDynamicResource(Label.TextColorProperty, "AppMuted");

            try
            {
                if (!_cache.ContainsKey(table.Kind))
                    _cache[table.Kind] = await FetchRowsAsync(table);

                RenderCurrentPage();
                Feedback.Text = table.TableName + " · " +
                                _cache[table.Kind].Count.ToString(CultureInfo.InvariantCulture) + " rekordów · " +
                                DateTime.Now.ToString("HH:mm", CultureInfo.InvariantCulture);
                Feedback.SetDynamicResource(Label.TextColorProperty, "AppSuccess");
            }
            catch (Exception exception)
            {
                _tableHost.Children.Clear();
                _tableHost.Add(new Notice(
                    "Nie udało się pobrać: " + exception.GetBaseException().Message,
                    isWarning: true));
                UpdatePager(0, 0);
                Feedback.Text = "Błąd ładowania tabeli.";
                Feedback.SetDynamicResource(Label.TextColorProperty, "AppDanger");
            }
        }
        finally
        {
            _switching = false;
        }
    }

    private void RenderCurrentPage()
    {
        if (_tableHost is null)
            return;

        var table = ReferenceTableCatalog.All[_selectedIndex];
        var rows = _cache.GetValueOrDefault(table.Kind) ?? [];
        var headers = HeadersFor(table.Kind);
        var totalPages = Math.Max(1, (int)Math.Ceiling(rows.Count / (double)PageSize));
        _page = Math.Clamp(_page, 1, totalPages);

        var pageRows = rows
            .Skip((_page - 1) * PageSize)
            .Take(PageSize)
            .ToArray();

        _tableHost.Children.Clear();
        _tableHost.Add(new SectionHeader(
            table.Title,
            table.TableName + " · " + table.Description,
            Icons.Key(table.Icon)));

        if (rows.Count == 0)
        {
            _tableHost.Add(new Notice("Brak rekordów w tej tabeli.", isWarning: false));
            UpdatePager(0, 0);
            return;
        }

        var scroll = new ScrollView
        {
            Orientation = ScrollOrientation.Horizontal,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Default,
        };
        var grid = BuildGrid(headers, pageRows);
        scroll.Content = grid;
        var frame = new Border
        {
            Padding = 0,
            StrokeThickness = 1,
            Content = scroll,
        };
        frame.SetDynamicResource(Border.StrokeProperty, "AppBorder");
        frame.SetDynamicResource(Border.BackgroundColorProperty, "AppSurface");
        frame.StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 10 };
        _tableHost.Add(frame);

        UpdatePager(rows.Count, totalPages);
    }

    private static Grid BuildGrid(IReadOnlyList<string> headers, IReadOnlyList<ReferenceTableRow> rows)
    {
        var columns = headers.Count;
        var grid = new Grid
        {
            ColumnSpacing = 0,
            RowSpacing = 0,
            Padding = new Thickness(0),
            MinimumWidthRequest = Math.Max(640, columns * 160),
        };
        for (var c = 0; c < columns; c++)
            grid.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(1, GridUnitType.Star)));

        grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        for (var c = 0; c < columns; c++)
        {
            var header = CreateCell(headers[c], header: true, alt: false);
            Grid.SetColumn(header, c);
            Grid.SetRow(header, 0);
            grid.Add(header);
        }

        for (var r = 0; r < rows.Count; r++)
        {
            grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            var row = rows[r];
            for (var c = 0; c < columns; c++)
            {
                var value = c < row.Cells.Count ? row.Cells[c] : "—";
                var cell = CreateCell(value, header: false, alt: r % 2 == 1);
                Grid.SetColumn(cell, c);
                Grid.SetRow(cell, r + 1);
                grid.Add(cell);
            }
        }

        return grid;
    }

    private static Border CreateCell(string text, bool header, bool alt)
    {
        var label = new Label
        {
            Text = string.IsNullOrWhiteSpace(text) ? "—" : text,
            FontSize = header ? 11 : 12,
            FontAttributes = header ? FontAttributes.Bold : FontAttributes.None,
            LineBreakMode = LineBreakMode.TailTruncation,
            VerticalTextAlignment = TextAlignment.Center,
        };
        label.SetDynamicResource(Label.TextColorProperty, header ? "AppMuted" : "AppText");

        var border = new Border
        {
            Padding = new Thickness(12, 10),
            StrokeThickness = 0,
            Content = label,
            MinimumWidthRequest = 140,
        };
        border.SetDynamicResource(
            Border.BackgroundColorProperty,
            header ? "AppSurfaceRaised" : alt ? "AppBackground" : "AppSurface");
        return border;
    }

    private void UpdatePager(int totalRows, int totalPages)
    {
        if (_pageLabel is null || _prevButton is null || _nextButton is null)
            return;

        if (totalRows == 0)
        {
            _pageLabel.Text = "Brak danych";
            _prevButton.IsEnabled = false;
            _nextButton.IsEnabled = false;
            return;
        }

        var from = ((_page - 1) * PageSize) + 1;
        var to = Math.Min(_page * PageSize, totalRows);
        _pageLabel.Text =
            from.ToString(CultureInfo.InvariantCulture) + "–" +
            to.ToString(CultureInfo.InvariantCulture) + " / " +
            totalRows.ToString(CultureInfo.InvariantCulture) +
            " · strona " +
            _page.ToString(CultureInfo.InvariantCulture) + " / " +
            totalPages.ToString(CultureInfo.InvariantCulture);
        _prevButton.IsEnabled = _page > 1;
        _nextButton.IsEnabled = _page < totalPages;
    }

    private int CurrentTotalPages()
    {
        var table = ReferenceTableCatalog.All[_selectedIndex];
        var rows = _cache.GetValueOrDefault(table.Kind) ?? [];
        return Math.Max(1, (int)Math.Ceiling(rows.Count / (double)PageSize));
    }

    private void ApplyTabStyles()
    {
        for (var i = 0; i < _tabs.Count; i++)
        {
            var active = i == _selectedIndex;
            var button = _tabs[i];
            button.SetDynamicResource(
                BackgroundColorProperty,
                active ? "AppAccent" : "AppButtonBackground");
            button.SetDynamicResource(
                Button.TextColorProperty,
                active ? "AppAccentText" : "AppText");
            button.SetDynamicResource(
                Button.BorderColorProperty,
                active ? "AppAccent" : "AppInputBorder");
            button.BorderWidth = 1;
            button.FontAttributes = active ? FontAttributes.Bold : FontAttributes.None;
        }
    }

    private async Task<IReadOnlyList<ReferenceTableRow>> FetchRowsAsync(ReferenceTableDefinition table)
    {
        IEnumerable<JsonObject> items;
        if (table.Paged)
        {
            var node = await _api.GetAsync(table.Endpoint);
            var array = node is JsonObject obj && obj[JsonFields.Items] is JsonArray pageItems
                ? pageItems
                : [];
            items = array.OfType<JsonObject>();
        }
        else
        {
            items = (await _api.GetArrayAsync(table.Endpoint)).OfType<JsonObject>();
        }

        return items.Select(item => new ReferenceTableRow { Cells = MapCells(table.Kind, item) }).ToArray();
    }

    private static IReadOnlyList<string> HeadersFor(ReferenceTableKind kind) => kind switch
    {
        ReferenceTableKind.AuditEntries => (string[])["Akcja", "Typ encji", "Opis", "Data"],
        ReferenceTableKind.DictionaryItems => (string[])["Kod", "Nazwa", "Typ słownika", "Id"],
        ReferenceTableKind.DocumentNumberSeries => (string[])["Seria", "Rok", "Następny numer"],
        ReferenceTableKind.Employees => (string[])["Nazwa", "Numer", "Id"],
        _ => (string[])["Nazwa", "Kod", "Id"],
    };

    private static IReadOnlyList<string> MapCells(ReferenceTableKind kind, JsonObject item) =>
        kind switch
        {
            ReferenceTableKind.AuditEntries => (string[])
            [
                Json.GetText(item, "action"),
                Json.GetText(item, "entityType"),
                Json.GetText(item, "summary"),
                Json.FormatDate(Json.GetText(item, "occurredAtUtc")),
            ],
            ReferenceTableKind.DictionaryItems => (string[])
            [
                Json.GetText(item, JsonFields.Code),
                Json.GetText(item, JsonFields.Name),
                Json.GetText(item, "dictionaryType"),
                Json.GetText(item, JsonFields.Id),
            ],
            ReferenceTableKind.DocumentNumberSeries => (string[])
            [
                Json.GetText(item, "series"),
                Json.GetText(item, "periodYear"),
                Json.GetText(item, "nextValue"),
            ],
            ReferenceTableKind.Employees => (string[])
            [
                Json.GetText(item, JsonFields.DisplayName),
                Json.GetText(item, "employeeNumber"),
                Json.GetText(item, JsonFields.Id),
            ],
            _ => (string[])
            [
                Json.GetText(item, JsonFields.Name, Json.GetText(item, JsonFields.Code)),
                Json.GetText(item, JsonFields.Code),
                Json.GetText(item, JsonFields.Id),
            ],
        };
}
