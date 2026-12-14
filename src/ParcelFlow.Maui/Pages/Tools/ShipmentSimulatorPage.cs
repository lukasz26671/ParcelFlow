using System.Globalization;
using System.Text.Json.Nodes;

namespace ParcelFlow.Maui;

public sealed class ShipmentSimulatorPage : NativeToolsPage
{
    public ShipmentSimulatorPage(ParcelFlowApiClient api, NativeSessionService session)
        : base("simulator", api, session)
    {
    }

    protected override Task LoadContentAsync() => LoadSimulatorAsync();

    private async Task LoadSimulatorAsync()
    {
        AddSection("Symulator przesyłek", "Steruj symulacją domenową uruchomioną po stronie API.");
        var status = await _api.GetAsync("/api/shipment-simulation/status") as JsonObject
            ?? throw new InvalidOperationException("API nie zwróciło statusu symulatora.");

        AddMetric("Status", NativeStatusLabel.Translate(NativeJson.GetText(status, "status", "Idle")));
        AddMetric("Aktywne przesyłki", NativeJson.GetText(status, "eligibleShipmentCount"));
        AddMetric("Dostarczone", NativeJson.GetText(status, "deliveredCount"));
        AddMetric("Zwroty", NativeJson.GetText(status, "returnedCount"));
        AddMetric("Incydenty", NativeJson.GetText(status, "exceptionCount"));
        AddMetric("Wykonane kroki", NativeJson.GetText(status, "stepsCompleted"));

        AddSection("Sterowanie", "Start uruchamia symulację na serwerze. Tick wykonuje pojedynczy krok.");
        AddButton("Start · Live", async () => await StartSimulationAsync("Live"));
        AddButton("Start · Historyczny", async () => await StartSimulationAsync("Historical"));
        AddButton("Pauza", async () => await SimulationActionAsync("pause"));
        AddButton("Wznów", async () => await SimulationActionAsync("resume"));
        AddButton("Pojedynczy krok", async () => await SimulationActionAsync("tick"));
        AddButton("Zatrzymaj", async () => await SimulationActionAsync("stop"));

        var lastError = NativeJson.GetText(status, "lastError", string.Empty);
        if (!string.IsNullOrWhiteSpace(lastError))
            AddText("Ostatni błąd: " + lastError, true);

        if (status["recentDecisions"] is JsonArray decisions)
        {
            AddSection("Ostatnie decyzje symulacji", "Ostatnie zmiany statusów zwrócone przez API.");
            foreach (var decision in decisions.OfType<JsonObject>().Take(12))
            {
                AddStaticRow(
                    NativeJson.GetText(decision, "trackingNumber", NativeJson.GetText(decision, "shipmentId")),
                    NativeJson.GetText(decision, "statusBefore") + " → " + NativeJson.GetText(decision, "statusAfter"),
                    NativeJson.FormatDate(NativeJson.GetText(decision, "occurredAtUtc")));
            }
        }

        _feedback.Text = "Ostatni odczyt: " + DateTime.Now.ToString("HH:mm");
    }

    private async Task StartSimulationAsync(string mode)
    {
        DateTimeOffset? rangeFrom = null;
        DateTimeOffset? rangeTo = null;

        if (mode == "Historical")
        {
            var fields = new[]
            {
                new NativeFormField
                {
                    Key = "from",
                    Label = "Data początkowa",
                    Kind = NativeFormFieldKind.Date,
                    DateValue = DateTime.Today.AddDays(-7),
                    IsRequired = true,
                },
                new NativeFormField
                {
                    Key = "to",
                    Label = "Data końcowa",
                    Kind = NativeFormFieldKind.Date,
                    DateValue = DateTime.Today,
                    IsRequired = true,
                },
            };
            var values = await NativeEntityFormPage.ShowAsync(
                this,
                "Symulacja historyczna",
                "Wybierz zakres czasu, dla którego API ma odtworzyć przebieg przesyłek.",
                "simulator",
                fields,
                "Uruchom symulację");
            if (values is null) return;

            var from = values.TryGetValue("from", out var fromValue) && fromValue is DateTime fromDate
                ? fromDate.Date
                : DateTime.Today.AddDays(-7);
            var to = values.TryGetValue("to", out var toValue) && toValue is DateTime toDate
                ? toDate.Date
                : DateTime.Today;
            if (from > to)
            {
                await DisplayAlert("Zakres symulacji", "Data początkowa nie może być późniejsza niż końcowa.", "OK");
                return;
            }

            rangeFrom = new DateTimeOffset(DateTime.SpecifyKind(from, DateTimeKind.Local)).ToUniversalTime();
            rangeTo = new DateTimeOffset(DateTime.SpecifyKind(to.AddDays(1).AddTicks(-1), DateTimeKind.Local)).ToUniversalTime();
        }

        var payload = new
        {
            mode,
            rangeFromUtc = rangeFrom,
            rangeToUtc = rangeTo,
            seed = (int)(DateTimeOffset.UtcNow.ToUnixTimeSeconds() % int.MaxValue),
            speedMultiplier = 1d,
            maxShipmentsPerTick = 25,
        };
        await _api.PostAsync("/api/shipment-simulation/start", payload);
        await LoadAsync();
    }

    private async Task SimulationActionAsync(string action)
    {
        await _api.PostAsync("/api/shipment-simulation/" + action);
        await LoadAsync();
    }
}
