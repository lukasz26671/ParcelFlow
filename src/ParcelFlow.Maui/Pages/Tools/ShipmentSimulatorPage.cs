using System.Text.Json.Nodes;

namespace ParcelFlow.Maui.Pages.Tools;

public sealed class ShipmentSimulatorPage : ToolsPage
{
    public ShipmentSimulatorPage(ParcelFlowApiClient api, SessionService session)
        : base(ToolKind.Simulator, api, session)
    {
    }

    protected override Task LoadContentAsync() => LoadSimulatorAsync();

    private async Task LoadSimulatorAsync()
    {
        AddSection("Symulator przesyłek", "Steruj symulacją domenową uruchomioną po stronie API.", AppIcon.Simulator);
        var status = await _api.GetAsync(ApiRoutes.ShipmentSimulationStatus) as JsonObject
            ?? throw new InvalidOperationException("API nie zwróciło statusu symulatora.");

        AddMetric("Status", StatusLabel.Translate(Json.GetText(status, JsonFields.Status, "Idle")), AppIcon.Activity);
        AddMetric("Aktywne przesyłki", Json.GetText(status, "eligibleShipmentCount"), AppIcon.Shipments);
        AddMetric("Dostarczone", Json.GetText(status, "deliveredCount"), AppIcon.Check);
        AddMetric("Zwroty", Json.GetText(status, "returnedCount"), AppIcon.Refresh);
        AddMetric("Incydenty", Json.GetText(status, "exceptionCount"), AppIcon.Exceptions);
        AddMetric("Wykonane kroki", Json.GetText(status, "stepsCompleted"), AppIcon.Chart);

        AddSection("Sterowanie", "Start uruchamia symulację na serwerze. Tick wykonuje pojedynczy krok.", AppIcon.Play);
        AddButton("Start · Live", async () => await StartSimulationAsync("Live"), AppIcon.Play);
        AddButton("Start · Historyczny", async () => await StartSimulationAsync("Historical"), AppIcon.Calendar);
        AddButton("Pauza", async () => await SimulationActionAsync("pause"), AppIcon.Pause);
        AddButton("Wznów", async () => await SimulationActionAsync("resume"), AppIcon.Play);
        AddButton("Pojedynczy krok", async () => await SimulationActionAsync("tick"), AppIcon.Arrow);
        AddButton("Zatrzymaj", async () => await SimulationActionAsync("stop"), AppIcon.Stop);

        var lastError = Json.GetText(status, "lastError", string.Empty);
        if (!string.IsNullOrWhiteSpace(lastError))
            AddText("Ostatni błąd: " + lastError, true);

        if (status["recentDecisions"] is JsonArray decisions)
        {
            AddSection("Ostatnie decyzje symulacji", "Ostatnie zmiany statusów zwrócone przez API.", AppIcon.Activity);
            foreach (var decision in decisions.OfType<JsonObject>().Take(12))
            {
                AddStaticRow(
                    Json.GetText(decision, JsonFields.TrackingNumber, Json.GetText(decision, "shipmentId")),
                    Json.GetText(decision, "statusBefore") + " → " + Json.GetText(decision, "statusAfter"),
                    Json.FormatDate(Json.GetText(decision, JsonFields.OccurredAtUtc)),
                    AppIcon.Shipments);
            }
        }

        Feedback.Text = "Ostatni odczyt: " + DateTime.Now.ToString("HH:mm");
    }

    private async Task StartSimulationAsync(string mode)
    {
        DateTimeOffset? rangeFrom = null;
        DateTimeOffset? rangeTo = null;

        if (mode == "Historical")
        {
            var fields = new[]
            {
                new FormField
                {
                    Key = "from",
                    Label = "Data początkowa",
                    Kind = FormFieldKind.Date,
                    DateValue = DateTime.Today.AddDays(-7),
                    IsRequired = true,
                },
                new FormField
                {
                    Key = "to",
                    Label = "Data końcowa",
                    Kind = FormFieldKind.Date,
                    DateValue = DateTime.Today,
                    IsRequired = true,
                },
            };
            var values = await EntityFormPage.ShowAsync(
                this,
                "Symulacja historyczna",
                "Wybierz zakres czasu, dla którego API ma odtworzyć przebieg przesyłek.",
                Icons.Key(AppIcon.Simulator),
                fields,
                "Uruchom symulację");
            if (values is null)
                return;

            var from = values.TryGetValue("from", out var fromValue) && fromValue is DateTime fromDate
                ? fromDate.Date
                : DateTime.Today.AddDays(-7);
            var to = values.TryGetValue("to", out var toValue) && toValue is DateTime toDate
                ? toDate.Date
                : DateTime.Today;
            if (from > to)
            {
                await DisplayAlertAsync("Zakres symulacji", "Data początkowa nie może być późniejsza niż końcowa.", UiText.Ok);
                return;
            }

            rangeFrom = new DateTimeOffset(DateTime.SpecifyKind(from, DateTimeKind.Local)).ToUniversalTime();
            rangeTo = new DateTimeOffset(DateTime.SpecifyKind(to.AddDays(1).AddTicks(-1), DateTimeKind.Local)).ToUniversalTime();
        }

        await _api.PostAsync(ApiRoutes.ShipmentSimulationStart, new
        {
            mode,
            rangeFromUtc = rangeFrom,
            rangeToUtc = rangeTo,
            seed = (int)(DateTimeOffset.UtcNow.ToUnixTimeSeconds() % int.MaxValue),
            speedMultiplier = 1d,
            maxShipmentsPerTick = 25,
        });
        await LoadAsync(force: true);
    }

    private async Task SimulationActionAsync(string action)
    {
        await _api.PostAsync(ApiRoutes.ShipmentSimulationAction(action));
        await LoadAsync(force: true);
    }
}
