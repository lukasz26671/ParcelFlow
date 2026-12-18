using System.Globalization;
using System.Text.Json.Nodes;
using ParcelFlow.Domain.Entities.Orders;
using ParcelFlow.Domain.Entities.Warehouse;

namespace ParcelFlow.Maui.Pages.Tools;

public sealed class SupervisorPage : ToolsPage
{
    public SupervisorPage(ParcelFlowApiClient api, SessionService session)
        : base(ToolKind.Supervisor, api, session)
    {
    }

    protected override Task LoadContentAsync() => LoadSupervisorAsync();

    private async Task LoadSupervisorAsync()
    {
        AddSection("Nadzór operacyjny", "Skrót kolejek i wyjątków wymagających decyzji.", AppIcon.Supervisor);
        var received = await SafeArrayAsync(
            ApiRoutes.OrdersPage(1, 100, JsonFields.OrderedAtUtc, "asc", OrderStatus.Received.ToString()));
        var packing = await SafeArrayAsync(
            ApiRoutes.OrdersPage(1, 100, JsonFields.OrderedAtUtc, "asc", OrderStatus.Packing.ToString()));
        var packages = await SafeArrayAsync(ApiRoutes.Lookups.Packages);
        var incidents = await SafeArrayAsync(ApiRoutes.ExceptionsOpen());
        var shipments = await SafeArrayAsync(ApiRoutes.ShipmentsRecent());
        var conveyors = await SafeArrayAsync(ApiRoutes.Conveyors);

        var queueCount = received.Count + packing.Count;
        var awaitingShipment = packages.OfType<JsonObject>()
            .Count(item => !string.Equals(
                Json.GetText(item, JsonFields.HasActiveShipment, "false"),
                "true",
                StringComparison.OrdinalIgnoreCase));
        var faulted = conveyors.OfType<JsonObject>()
            .Count(item => string.Equals(
                Json.GetText(item, JsonFields.Status, string.Empty),
                ConveyorLineStatus.Faulted.ToString(),
                StringComparison.OrdinalIgnoreCase));

        AddMetric("Zamówienia do pakowania", queueCount.ToString(CultureInfo.InvariantCulture), AppIcon.Orders);
        AddMetric("Paczki oczekujące na wysyłkę", awaitingShipment.ToString(CultureInfo.InvariantCulture), AppIcon.Packages);
        AddMetric("Otwarte incydenty", incidents.Count.ToString(CultureInfo.InvariantCulture), AppIcon.Exceptions);
        AddMetric("Linie w awarii", faulted.ToString(CultureInfo.InvariantCulture), AppIcon.Conveyors);

        AddSection("Otwarte incydenty", "Incydenty można rozwiązać bez opuszczania widoku nadzoru.", AppIcon.Exceptions);
        foreach (var item in incidents.OfType<JsonObject>())
        {
            var id = Json.GetText(item, JsonFields.Id, string.Empty);
            var title = Json.GetText(item, JsonFields.CaseNumber);
            var subtitle = Json.GetText(item, JsonFields.Reason) + " · " + Json.GetText(item, JsonFields.PackageNumber);
            var status = StatusLabel.Translate(
                Json.GetText(item, JsonFields.Status, string.Empty), ResourceKind.Exceptions);
            if (_session.Can(AppPermissions.IncidentsResolve))
            {
                AddRowCard(title, subtitle, status, async () =>
                {
                    await _api.PostAsync(ApiRoutes.ExceptionResolve(id));
                    await LoadAsync(force: true);
                }, AppIcon.Exceptions);
            }
            else
            {
                AddStaticRow(title, subtitle, status, AppIcon.Exceptions);
            }
        }

        AddSection("Ostatnie wysyłki", "Najnowsze rekordy przesyłek.", AppIcon.Shipments);
        foreach (var item in shipments.OfType<JsonObject>().Take(8))
        {
            AddStaticRow(
                Json.GetText(item, JsonFields.TrackingNumber),
                Json.GetText(item, JsonFields.PackageNumber) + " · " + Json.GetText(item, JsonFields.CarrierName),
                StatusLabel.Translate(Json.GetText(item, JsonFields.Status, string.Empty), ResourceKind.Shipments),
                AppIcon.Shipments);
        }

        Feedback.Text = "Nadzór pobiera dane z aktualnych endpointów API.";
    }
}
