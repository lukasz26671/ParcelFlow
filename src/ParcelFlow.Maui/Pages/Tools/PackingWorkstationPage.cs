using System.Globalization;
using ParcelFlow.Domain.Entities.Orders;

namespace ParcelFlow.Maui.Pages.Tools;

public sealed class PackingWorkstationPage : ToolsPage
{
    public PackingWorkstationPage(ParcelFlowApiClient api, SessionService session)
        : base(ToolKind.PackingWorkstation, api, session)
    {
    }

    protected override Task LoadContentAsync() => LoadPackingWorkstationAsync();

    private async Task LoadPackingWorkstationAsync()
    {
        AddSection("Stanowisko pakowania", "Zamówienia w statusie Przyjęte oraz W pakowaniu.", AppIcon.Packing);
        var received = await _api.GetArrayAsync(
            ApiRoutes.OrdersPage(1, 50, JsonFields.OrderedAtUtc, "asc", nameof(OrderStatus.Received)));
        var packing = await _api.GetArrayAsync(
            ApiRoutes.OrdersPage(1, 50, JsonFields.OrderedAtUtc, "asc", nameof(OrderStatus.Packing)));
        var orders = received.OfType<System.Text.Json.Nodes.JsonObject>()
            .Concat(packing.OfType<System.Text.Json.Nodes.JsonObject>())
            .ToArray();

        AddMetric("Kolejka pakowania", orders.Length.ToString(CultureInfo.InvariantCulture), AppIcon.Orders);
        if (orders.Length == 0)
            AddText("Brak zamówień gotowych do pakowania.", false);

        foreach (var order in orders)
        {
            var id = Json.GetText(order, JsonFields.Id, string.Empty);
            AddRowCard(
                Json.GetText(order, JsonFields.OrderNumber),
                Json.GetText(order, JsonFields.CustomerName) + " · " +
                StatusLabel.Translate(Json.GetText(order, JsonFields.Status, string.Empty), ResourceKind.Orders),
                "Pozycje: " + Json.GetText(order, JsonFields.ItemCount),
                async () => await PackOrderAsync(id),
                AppIcon.Orders);
        }

        Feedback.Text = "Kolejka pobrana z API. Odśwież, aby zobaczyć nowe zamówienia.";
        AddButton("Odśwież kolejkę", () => LoadAsync(), AppIcon.Refresh);
    }

    private async Task PackOrderAsync(string orderId)
    {
        try
        {
            if (await new PackOrderWorkflow(_api, this).RunAsync(orderId) is null)
                return;

            await DisplayAlertAsync(UiText.PackingTitle, UiText.PackingMessage, UiText.Ok);
            await LoadAsync(force: true);
        }
        catch (Exception exception)
        {
            await DisplayAlertAsync(UiText.SaveFailedTitle, exception.GetBaseException().Message, UiText.Ok);
        }
    }
}
