using System.Globalization;
using System.Text.Json.Nodes;

namespace ParcelFlow.Maui.Pages.Tools;


public sealed class ReferenceDataPage : ToolsPage
{
    private readonly List<Button> _tabs = [];
    private VerticalStackLayout? _tableHost;
    private int _selectedIndex;
    private bool _switching;

    public ReferenceDataPage(ParcelFlowApiClient api, SessionService session)
        : base(ToolKind.ReferenceData, api, session)
    {
    }

    protected override async Task LoadContentAsync()
    {
        _tabs.Clear();
        _selectedIndex = 0;

        AddSection(
            "Dane referencyjne",
            "Wybierz tabelę",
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

        _tableHost = new VerticalStackLayout { Spacing = 12 };
        Body.Add(_tableHost);

        var refresh = new Button { Text = "Odśwież tabelę", HorizontalOptions = LayoutOptions.Start };
        Icons.Apply(refresh, AppIcon.Refresh);
        refresh.Clicked += async (_, _) => await SelectTabAsync(_selectedIndex, forceReload: true);
        Body.Add(refresh);

        await SelectTabAsync(0, forceReload: true);
    }

    private async Task SelectTabAsync(int index, bool forceReload = false)
    {
        if (_tableHost is null || index < 0 || index >= ReferenceTableCatalog.All.Count)
            return;
        if (_switching)
            return;
        if (!forceReload && index == _selectedIndex && _tableHost.Children.Count > 0)
            return;

        _switching = true;
        try
        {
            _selectedIndex = index;
            ApplyTabStyles();

            var table = ReferenceTableCatalog.All[index];
            _tableHost.Children.Clear();
            _tableHost.Add(new SectionHeader(
                table.Title,
                table.TableName + " · " + table.Description,
                Icons.Key(table.Icon)));

            Feedback.Text = "Ładowanie: " + table.Title + "…";
            Feedback.SetDynamicResource(Label.TextColorProperty, "AppMuted");

            try
            {
                await RenderTableAsync(table, _tableHost);
                Feedback.Text = table.TableName + " · " + DateTime.Now.ToString("HH:mm", CultureInfo.InvariantCulture);
                Feedback.SetDynamicResource(Label.TextColorProperty, "AppSuccess");
            }
            catch (Exception exception)
            {
                _tableHost.Add(new Notice(
                    "Nie udało się pobrać: " + exception.GetBaseException().Message,
                    isWarning: true));
                Feedback.Text = "Błąd ładowania tabeli.";
                Feedback.SetDynamicResource(Label.TextColorProperty, "AppDanger");
            }
        }
        finally
        {
            _switching = false;
        }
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

    private async Task RenderTableAsync(ReferenceTableDefinition table, VerticalStackLayout host)
    {
        JsonArray rows;
        string countLabel;
        if (table.Paged)
        {
            var node = await _api.GetAsync(table.Endpoint);
            rows = node is JsonObject obj && obj[JsonFields.Items] is JsonArray items ? items : [];
            var total = node is JsonObject paged
                ? Json.GetText(paged, JsonFields.TotalCount, rows.Count.ToString(CultureInfo.InvariantCulture))
                : rows.Count.ToString(CultureInfo.InvariantCulture);
            countLabel = rows.Count.ToString(CultureInfo.InvariantCulture) + " / " + total;
        }
        else
        {
            rows = await _api.GetArrayAsync(table.Endpoint);
            countLabel = rows.Count.ToString(CultureInfo.InvariantCulture);
        }

        host.Add(new MetricCard("Rekordów", countLabel, Icons.Key(table.Icon)));

        if (rows.Count == 0)
        {
            host.Add(new Notice("Brak rekordów w tej tabeli.", isWarning: false));
            return;
        }

        foreach (var item in rows.OfType<JsonObject>().Take(50))
        {
            var mapped = MapRow(table.Kind, item);
            host.Add(new DataCard(mapped.Title, mapped.Subtitle, mapped.Meta, Icons.Key(table.Icon)));
        }

        if (rows.Count > 50)
        {
            host.Add(new Notice(
                "Pokazano pierwsze 50 z " + rows.Count.ToString(CultureInfo.InvariantCulture) + " rekordów.",
                isWarning: false));
        }
    }

    private static (string Title, string Subtitle, string Meta) MapRow(
        ReferenceTableKind kind,
        JsonObject item) =>
        kind switch
        {
            ReferenceTableKind.AuditEntries => (
                Json.GetText(item, "action") + " · " + Json.GetText(item, "entityType"),
                Json.GetText(item, "summary"),
                Json.FormatDate(Json.GetText(item, "occurredAtUtc"))),
            ReferenceTableKind.DictionaryItems => (
                Json.GetText(item, JsonFields.Code) + " · " + Json.GetText(item, JsonFields.Name),
                Json.GetText(item, "dictionaryType"),
                Json.GetText(item, JsonFields.Id)),
            ReferenceTableKind.DocumentNumberSeries => (
                Json.GetText(item, "series"),
                "Rok: " + Json.GetText(item, "periodYear"),
                "Następny: " + Json.GetText(item, "nextValue")),
            ReferenceTableKind.Employees => (
                Json.GetText(item, JsonFields.DisplayName),
                Json.GetText(item, "employeeNumber"),
                Json.GetText(item, JsonFields.Id)),
            ReferenceTableKind.PackingStations => (
                Json.GetText(item, JsonFields.Name),
                Json.GetText(item, JsonFields.Code),
                Json.GetText(item, JsonFields.Id)),
            ReferenceTableKind.SortingZones => (
                Json.GetText(item, JsonFields.Name),
                Json.GetText(item, JsonFields.Code),
                Json.GetText(item, JsonFields.Id)),
            _ => (
                Json.GetText(item, JsonFields.Name, Json.GetText(item, JsonFields.Code)),
                Json.GetText(item, JsonFields.Code),
                Json.GetText(item, JsonFields.Id)),
        };
}
