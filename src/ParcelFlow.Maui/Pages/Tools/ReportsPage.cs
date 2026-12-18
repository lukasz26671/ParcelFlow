using System.Globalization;
using System.Text.Json.Nodes;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Storage;
using Path = System.IO.Path;

namespace ParcelFlow.Maui.Pages.Tools;

public sealed class ReportsPage : ToolsPage
{
    private DatePicker? _fromDate;
    private DatePicker? _toDate;

    public ReportsPage(ParcelFlowApiClient api, SessionService session)
        : base(ToolKind.Reports, api, session)
    {
    }

    protected override Task LoadContentAsync()
    {
        BuildReportsForm();
        Feedback.Text = "Wybierz zakres dat raportu";
        return Task.CompletedTask;
    }

    private void BuildReportsForm()
    {
        AddSection("Zakres raportów", "Domyślnie ostatnie 30 dni.", AppIcon.Calendar);
        _fromDate = new DatePicker { Date = DateTime.Today.AddDays(-30), Format = "yyyy-MM-dd" };
        _toDate = new DatePicker { Date = DateTime.Today, Format = "yyyy-MM-dd" };
        AddLabeledControl("Od", _fromDate);
        AddLabeledControl("Do", _toDate);
        AddButton("Pobierz raporty", LoadReportsAsync, AppIcon.Download);
    }

    private async Task LoadReportsAsync()
    {
        if (_fromDate is null || _toDate is null)
            return;
        if (_fromDate.Date > _toDate.Date)
        {
            await DisplayAlertAsync("Zakres dat", "Data początkowa nie może być późniejsza niż końcowa.", UiText.Ok);
            return;
        }

        Body.Children.Clear();
        var from = _fromDate.Date!.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var to = _toDate.Date!.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        AddSection("Raport realizacji", from + " – " + to, AppIcon.Reports);
        var fulfillment = await _api.GetAsync("/api/reports/fulfillment?from=" + from + "&to=" + to) as JsonObject
            ?? throw new InvalidOperationException("Brak raportu realizacji.");
        AddMetric("Zamówienia przyjęte", Json.GetText(fulfillment, "ordersReceived"), AppIcon.Orders);
        AddMetric("Zamówienia ukończone", Json.GetText(fulfillment, "ordersCompleted"), AppIcon.Check);
        AddMetric("Średni czas realizacji", FormatHours(Json.GetText(fulfillment, "averageOrderToPackageHours")), AppIcon.Clock);
        AddThroughputChart(fulfillment["throughputByDay"] as JsonArray);

        var packing = await _api.GetAsync("/api/reports/packing-stations?from=" + from + "&to=" + to) as JsonObject;
        AddSection("Stanowiska pakowania", "Wydajność operatorów i stanowisk.", AppIcon.Packing);
        if (packing?["stations"] is JsonArray stations)
        {
            foreach (var station in stations.OfType<JsonObject>())
            {
                AddStaticRow(
                    Json.GetText(station, "stationName"),
                    "Operator: " + Json.GetText(station, "operatorName") +
                    " · Średnio: " + Json.GetText(station, "averagePackMinutes") + " min",
                    "Paczek: " + Json.GetText(station, "packageCount"),
                    AppIcon.Packing);
            }
        }

        var conveyor = await _api.GetAsync("/api/reports/conveyor-sorting?from=" + from + "&to=" + to) as JsonObject;
        AddSection("Sortownia", "Przepływ przesyłek przez linie i strefy.", AppIcon.Conveyors);
        if (conveyor is not null)
        {
            AddMetric("Przesyłki bez przypisania", Json.GetText(conveyor, "unassignedShipments"), AppIcon.Shipments);
            AddMetric("Paczki powiązane z incydentami", Json.GetText(conveyor, "exceptionLinkedPackages"), AppIcon.Exceptions);
            if (conveyor["lines"] is JsonArray lines)
            {
                foreach (var line in lines.OfType<JsonObject>())
                {
                    AddStaticRow(
                        Json.GetText(line, JsonFields.Code) + " · " + Json.GetText(line, JsonFields.Name),
                        StatusLabel.Translate(Json.GetText(line, JsonFields.Status, string.Empty), ResourceKind.Conveyors),
                        "Przesyłki: " + Json.GetText(line, "shipmentCount"),
                        AppIcon.Conveyors);
                }
            }
        }

        var exceptions = await _api.GetAsync("/api/reports/exceptions-sla?from=" + from + "&to=" + to) as JsonObject;
        AddSection("SLA incydentów", "Terminowość obsługi zgłoszeń.", AppIcon.Exceptions);
        if (exceptions is not null)
        {
            AddMetric("Otwarte", Json.GetText(exceptions, "openCount"), AppIcon.Warning);
            AddMetric("W realizacji", Json.GetText(exceptions, "inProgressCount"), AppIcon.Activity);
            AddMetric("Rozwiązane", Json.GetText(exceptions, "resolvedCount"), AppIcon.Check);
            AddMetric("Po SLA", Json.GetText(exceptions, "overdueOpenCount"), AppIcon.Clock);
            AddMetric("Średni czas rozwiązania", FormatHours(Json.GetText(exceptions, "averageResolutionHours")), AppIcon.Chart);
        }

        AddButton("Eksport CSV realizacji", DownloadFulfillmentCsvAsync, AppIcon.Download);
        AddButton("Zmień zakres", () =>
        {
            Body.Children.Clear();
            BuildReportsForm();
            return Task.CompletedTask;
        }, AppIcon.Filter);
        Feedback.Text = "Raporty pobrane z API.";
    }

    private void AddThroughputChart(JsonArray? throughput)
    {
        AddSection("Przepływ dzienny", "Liczba zamówień przyjętych i paczek spakowanych.", AppIcon.Chart);

        var points = throughput?.OfType<JsonObject>().TakeLast(14).ToArray() ?? [];
        if (points.Length == 0)
        {
            AddText("Brak danych dziennych dla wybranego zakresu.", false);
            return;
        }

        static double ReadCount(JsonObject item, string key) =>
            double.TryParse(
                Json.GetText(item, key, "0"),
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out var value)
                ? Math.Max(0, value)
                : 0;

        var maximum = Math.Max(1, points.Max(item =>
            Math.Max(ReadCount(item, "ordersReceived"), ReadCount(item, "packagesPacked"))));

        var chartContent = new VerticalStackLayout { Spacing = 10 };
        var legend = new HorizontalStackLayout
        {
            Spacing = 18,
            Children =
            {
                BuildLegendItem("#60A5FA", "Przyjęte"),
                BuildLegendItem("#34D399", "Spakowane"),
            },
        };
        chartContent.Children.Add(legend);

        foreach (var point in points)
        {
            var day = Json.GetText(point, "day", string.Empty);
            var received = ReadCount(point, "ordersReceived");
            var packed = ReadCount(point, "packagesPacked");

            var labels = new VerticalStackLayout
            {
                Spacing = 2,
                WidthRequest = 88,
                VerticalOptions = LayoutOptions.Center,
                Children =
                {
                    CreateChartLabel(day.Length >= 10 ? day[5..10] : day, 10, true, "AppText"),
                    CreateChartLabel($"{received:0} / {packed:0}", 9, false, "AppMuted"),
                },
            };

            var bars = new VerticalStackLayout
            {
                Spacing = 5,
                VerticalOptions = LayoutOptions.Center,
                Children =
                {
                    CreateChartBar(received, maximum, "AppAccent"),
                    CreateChartBar(packed, maximum, "AppSuccess"),
                },
            };

            var row = new Grid
            {
                ColumnDefinitions = { new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star) },
                ColumnSpacing = 12,
                Children = { labels, bars },
            };
            Grid.SetColumn(bars, 1);
            chartContent.Children.Add(row);
        }

        var chartBorder = new Border
        {
            Padding = 14,
            StrokeShape = new RoundRectangle { CornerRadius = 12 },
            Content = chartContent,
        };
        chartBorder.SetDynamicResource(VisualElement.BackgroundColorProperty, "AppCard");
        chartBorder.SetDynamicResource(Border.StrokeProperty, "AppBorder");
        Body.Add(chartBorder);
    }

    private static Label CreateChartLabel(string text, double size, bool bold, string resource)
    {
        var label = new Label
        {
            Text = text,
            FontSize = size,
            FontAttributes = bold ? FontAttributes.Bold : FontAttributes.None,
        };
        label.SetDynamicResource(Label.TextColorProperty, resource);
        return label;
    }

    private static ProgressBar CreateChartBar(double value, double maximum, string colorResource)
    {
        var bar = new ProgressBar
        {
            Progress = Math.Clamp(value / maximum, 0, 1),
            HeightRequest = 7,
        };
        bar.SetDynamicResource(ProgressBar.ProgressColorProperty, colorResource);
        bar.SetDynamicResource(ProgressBar.BackgroundColorProperty, "AppBorder");
        return bar;
    }

    private static View BuildLegendItem(string color, string label) =>
        new HorizontalStackLayout
        {
            Spacing = 6,
            Children =
            {
                new Border
                {
                    WidthRequest = 9,
                    HeightRequest = 9,
                    Padding = 0,
                    BackgroundColor = Color.FromArgb(color),
                    Stroke = Colors.Transparent,
                    StrokeShape = new RoundRectangle { CornerRadius = 3 },
                    VerticalOptions = LayoutOptions.Center,
                },
                new Label
                {
                    Text = label,
                    FontSize = 10,
                    VerticalTextAlignment = TextAlignment.Center,
                },
            },
        };

    private async Task DownloadFulfillmentCsvAsync()
    {
        if (_fromDate is null || _toDate is null)
            return;
        var from = _fromDate.Date!.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var to = _toDate.Date!.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var bytes = await _api.DownloadAsync("/api/reports/fulfillment/export.csv?from=" + from + "&to=" + to);
        var path = Path.Combine(FileSystem.CacheDirectory, "parcelflow-fulfillment-" + from + "-" + to + ".csv");
        await File.WriteAllBytesAsync(path, bytes);
        await Launcher.Default.OpenAsync(new OpenFileRequest("Raport realizacji CSV", new ReadOnlyFile(path)));
    }

    private static string FormatHours(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw) || raw == "—")
            return raw;

        if (!double.TryParse(raw, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var hours) &&
            !double.TryParse(raw, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.GetCultureInfo("pl-PL"), out hours))
        {
            return raw;
        }

        return hours.ToString("0.#", CultureInfo.GetCultureInfo("pl-PL")) + " h";
    }
}
