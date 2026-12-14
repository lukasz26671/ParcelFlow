using System.Globalization;
using System.Text.Json.Nodes;
using Microsoft.Maui.Storage;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Controls;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls.Shapes;
using Path = System.IO.Path;

namespace ParcelFlow.Maui;

public sealed class SupervisorPage : NativeToolsPage
{
    public SupervisorPage(ParcelFlowApiClient api, NativeSessionService session)
        : base("supervisor", api, session)
    {
    }

    protected override Task LoadContentAsync()
    {
        return LoadSupervisorAsync();
    }

    private async Task LoadSupervisorAsync()
    {
        AddSection("Nadzór operacyjny", "Skrót kolejek i wyjątków wymagających decyzji.");
        var received = await SafeArrayAsync("/api/orders?status=Received&page=1&pageSize=100");
        var packing = await SafeArrayAsync("/api/orders?status=Packing&page=1&pageSize=100");
        var packages = await SafeArrayAsync("/api/lookups/packages");
        var incidents = await SafeArrayAsync("/api/exceptions?status=Open&page=1&pageSize=100");
        var shipments = await SafeArrayAsync("/api/shipments?page=1&pageSize=8&sortBy=trackingNumber&sortDir=desc");
        var conveyors = await SafeArrayAsync("/api/conveyors");

        var queueCount = received.Count + packing.Count;
        var awaitingShipment = packages.OfType<JsonObject>()
            .Count(item => !string.Equals(NativeJson.GetText(item, "hasActiveShipment", "false"), "true", StringComparison.OrdinalIgnoreCase));
        var faulted = conveyors.OfType<JsonObject>()
            .Count(item => string.Equals(NativeJson.GetText(item, "status", string.Empty), "Faulted", StringComparison.OrdinalIgnoreCase));

        AddMetric("Zamówienia do pakowania", queueCount.ToString(CultureInfo.InvariantCulture));
        AddMetric("Paczki oczekujące na wysyłkę", awaitingShipment.ToString(CultureInfo.InvariantCulture));
        AddMetric("Otwarte incydenty", incidents.Count.ToString(CultureInfo.InvariantCulture));
        AddMetric("Linie w awarii", faulted.ToString(CultureInfo.InvariantCulture));

        AddSection("Otwarte incydenty", "Incydenty można rozwiązać bez opuszczania widoku nadzoru.");
        foreach (var item in incidents.OfType<JsonObject>())
        {
            var id = NativeJson.GetText(item, "id", string.Empty);
            var title = NativeJson.GetText(item, "caseNumber");
            var subtitle = NativeJson.GetText(item, "reason") + " · " + NativeJson.GetText(item, "packageNumber");
            var status = NativeStatusLabel.Translate(NativeJson.GetText(item, "status", string.Empty));
            if (_session.Can("Incidents.Resolve"))
            {
                AddRowCard(title, subtitle, status, async () =>
                {
                    await _api.PostAsync("/api/exceptions/" + id + "/resolve");
                    await LoadAsync();
                }, "exceptions");
            }
            else
            {
                AddStaticRow(title, subtitle, status, "exceptions");
            }
        }

        AddSection("Ostatnie wysyłki", "Najnowsze rekordy przesyłek.");
        foreach (var item in shipments.OfType<JsonObject>().Take(8))
        {
            AddStaticRow(
                NativeJson.GetText(item, "trackingNumber"),
                NativeJson.GetText(item, "packageNumber") + " · " + NativeJson.GetText(item, "carrierName"),
                NativeStatusLabel.Translate(NativeJson.GetText(item, "status", string.Empty)));
        }

        _feedback.Text = "Nadzór pobiera dane z aktualnych endpointów API.";
    }
}
