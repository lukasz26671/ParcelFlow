using System.Globalization;
using System.Text.Json.Nodes;
using Microsoft.Maui.Storage;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Controls;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls.Shapes;
using Path = System.IO.Path;

namespace ParcelFlow.Maui;

public sealed class ShipmentSimulatorPage : NativeToolsPage
{
    public ShipmentSimulatorPage(ParcelFlowApiClient api, NativeSessionService session)
        : base("simulator", api, session)
    {
    }

    protected override Task LoadContentAsync()
    {
        return LoadSimulatorAsync();
    }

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
        {
            AddText("Ostatni błąd: " + lastError, true);
        }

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
        var payload = new
        {
            mode,
            rangeFromUtc = mode == "Historical" ? DateTimeOffset.UtcNow.AddDays(-7) : (DateTimeOffset?)null,
            rangeToUtc = mode == "Historical" ? DateTimeOffset.UtcNow : (DateTimeOffset?)null,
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
