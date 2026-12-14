using System.Globalization;
using System.Text.Json.Nodes;
using Microsoft.Maui.Storage;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Controls;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls.Shapes;
using Path = System.IO.Path;

namespace ParcelFlow.Maui;

public sealed class ReportsPage : NativeToolsPage
{
    public ReportsPage(ParcelFlowApiClient api, NativeSessionService session)
        : base("reports", api, session)
    {
    }

    private DatePicker? _fromDate;
    private DatePicker? _toDate;

    protected override Task LoadContentAsync()
    {
        BuildReportsForm();
                _feedback.Text = "Wybierz zakres dat, aby pobrać raporty z API.";
                return Task.CompletedTask;
    }

    private void BuildReportsForm()
    {
        AddSection("Zakres raportów", "Domyślnie ostatnie 30 dni. Dane pobierane są z API.");
        _fromDate = new DatePicker { Date = DateTime.Today.AddDays(-30), Format = "yyyy-MM-dd" };
        _toDate = new DatePicker { Date = DateTime.Today, Format = "yyyy-MM-dd" };
        AddLabeledControl("Od", _fromDate);
        AddLabeledControl("Do", _toDate);
        AddButton("Pobierz raporty", LoadReportsAsync);
    }

    private async Task LoadReportsAsync()
    {
        if (_fromDate is null || _toDate is null) return;
        if (_fromDate.Date > _toDate.Date)
        {
            await DisplayAlert("Zakres dat", "Data początkowa nie może być późniejsza niż końcowa.", "OK");
            return;
        }

        _body.Children.Clear();
        var from = _fromDate.Date!.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var to = _toDate.Date!.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        AddSection("Raport realizacji", from + " – " + to);
        var fulfillment = await _api.GetAsync("/api/reports/fulfillment?from=" + from + "&to=" + to) as JsonObject
            ?? throw new InvalidOperationException("Brak raportu realizacji.");
        AddMetric("Zamówienia przyjęte", NativeJson.GetText(fulfillment, "ordersReceived"));
        AddMetric("Zamówienia ukończone", NativeJson.GetText(fulfillment, "ordersCompleted"));
        AddMetric("Średni czas realizacji (h)", NativeJson.GetText(fulfillment, "averageOrderToPackageHours"));
        AddThroughputChart(fulfillment["throughputByDay"] as JsonArray);

        var packing = await _api.GetAsync("/api/reports/packing-stations?from=" + from + "&to=" + to) as JsonObject;
        AddSection("Stanowiska pakowania", "Wydajność operatorów i stanowisk.");
        if (packing?["stations"] is JsonArray stations)
        {
            foreach (var station in stations.OfType<JsonObject>())
            {
                AddStaticRow(
                    NativeJson.GetText(station, "stationName"),
                    "Operator: " + NativeJson.GetText(station, "operatorName") +
                    " · Średnio: " + NativeJson.GetText(station, "averagePackMinutes") + " min",
                    "Paczek: " + NativeJson.GetText(station, "packageCount"));
            }
        }

        var conveyor = await _api.GetAsync("/api/reports/conveyor-sorting?from=" + from + "&to=" + to) as JsonObject;
        AddSection("Sortownia", "Przepływ przesyłek przez linie i strefy.");
        if (conveyor is not null)
        {
            AddMetric("Przesyłki bez przypisania", NativeJson.GetText(conveyor, "unassignedShipments"));
            AddMetric("Paczki powiązane z incydentami", NativeJson.GetText(conveyor, "exceptionLinkedPackages"));
            if (conveyor["lines"] is JsonArray lines)
            {
                foreach (var line in lines.OfType<JsonObject>())
                {
                    AddStaticRow(
                        NativeJson.GetText(line, "code") + " · " + NativeJson.GetText(line, "name"),
                        NativeStatusLabel.Translate(NativeJson.GetText(line, "status", string.Empty)),
                        "Przesyłki: " + NativeJson.GetText(line, "shipmentCount"));
                }
            }
        }

        var exceptions = await _api.GetAsync("/api/reports/exceptions-sla?from=" + from + "&to=" + to) as JsonObject;
        AddSection("SLA incydentów", "Terminowość obsługi zgłoszeń.");
        if (exceptions is not null)
        {
            AddMetric("Otwarte", NativeJson.GetText(exceptions, "openCount"));
            AddMetric("W realizacji", NativeJson.GetText(exceptions, "inProgressCount"));
            AddMetric("Rozwiązane", NativeJson.GetText(exceptions, "resolvedCount"));
            AddMetric("Po SLA", NativeJson.GetText(exceptions, "overdueOpenCount"));
            AddMetric("Średni czas rozwiązania (h)", NativeJson.GetText(exceptions, "averageResolutionHours"));
        }

        AddButton("Eksport CSV realizacji", DownloadFulfillmentCsvAsync);
        AddButton("Zmień zakres", () =>
        {
            _body.Children.Clear();
            BuildReportsForm();
            return Task.CompletedTask;
        });
        _feedback.Text = "Raporty pobrane z API.";
    }

    private void AddThroughputChart(JsonArray? throughput)
    {
        AddSection("Przepływ dzienny", "Liczba zamówień przyjętych i paczek spakowanych.");

        var points = throughput?.OfType<JsonObject>().TakeLast(14).ToArray() ?? [];
        if (points.Length == 0)
        {
            AddText("Brak danych dziennych dla wybranego zakresu.", false);
            return;
        }

        static double ReadCount(JsonObject item, string key) =>
            double.TryParse(
                NativeJson.GetText(item, key, "0"),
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
            var day = NativeJson.GetText(point, "day", string.Empty);
            var received = ReadCount(point, "ordersReceived");
            var packed = ReadCount(point, "packagesPacked");

            var labels = new VerticalStackLayout
            {
                Spacing = 2,
                WidthRequest = 88,
                VerticalOptions = LayoutOptions.Center,
                Children =
                {
                    new Label
                    {
                        Text = day.Length >= 10 ? day[5..10] : day,
                        FontSize = 10,
                        FontAttributes = FontAttributes.Bold,
                        TextColor = Color.FromArgb("#C5D6EB"),
                    },
                    new Label
                    {
                        Text = $"{received:0} / {packed:0}",
                        FontSize = 9,
                        TextColor = Color.FromArgb("#7188A6"),
                    },
                },
            };

            var bars = new VerticalStackLayout
            {
                Spacing = 5,
                VerticalOptions = LayoutOptions.Center,
                Children =
                {
                    new ProgressBar
                    {
                        Progress = Math.Clamp(received / maximum, 0, 1),
                        ProgressColor = Color.FromArgb("#60A5FA"),
                        BackgroundColor = Color.FromArgb("#263B55"),
                        HeightRequest = 7,
                    },
                    new ProgressBar
                    {
                        Progress = Math.Clamp(packed / maximum, 0, 1),
                        ProgressColor = Color.FromArgb("#34D399"),
                        BackgroundColor = Color.FromArgb("#263B55"),
                        HeightRequest = 7,
                    },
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

        _body.Add(new Border
        {
            Padding = 14,
            BackgroundColor = Color.FromArgb("#111C2D"),
            Stroke = Color.FromArgb("#273B55"),
            StrokeShape = new RoundRectangle { CornerRadius = 12 },
            Content = chartContent,
        });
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
                    TextColor = Color.FromArgb("#A8BAD1"),
                    VerticalTextAlignment = TextAlignment.Center,
                },
            },
        };

    private async Task DownloadFulfillmentCsvAsync()
    {
        if (_fromDate is null || _toDate is null) return;
        var from = _fromDate.Date!.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var to = _toDate.Date!.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var bytes = await _api.DownloadAsync("/api/reports/fulfillment/export.csv?from=" + from + "&to=" + to);
        var path = Path.Combine(FileSystem.CacheDirectory, "parcelflow-fulfillment-" + from + "-" + to + ".csv");
        await File.WriteAllBytesAsync(path, bytes);
        await Launcher.Default.OpenAsync(new OpenFileRequest("Raport realizacji CSV", new ReadOnlyFile(path)));
    }
}
