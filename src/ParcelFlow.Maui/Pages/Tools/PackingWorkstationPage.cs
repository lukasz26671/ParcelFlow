using System.Globalization;
using System.Text.Json.Nodes;
using Microsoft.Maui.Storage;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Controls;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls.Shapes;
using Path = System.IO.Path;

namespace ParcelFlow.Maui;

public sealed class PackingWorkstationPage : NativeToolsPage
{
    public PackingWorkstationPage(ParcelFlowApiClient api, NativeSessionService session)
        : base("packing-workstation", api, session)
    {
    }

    protected override Task LoadContentAsync()
    {
        return LoadPackingWorkstationAsync();
    }

    private async Task LoadPackingWorkstationAsync()
    {
        AddSection("Stanowisko pakowania", "Zamówienia w statusie Przyjęte oraz W pakowaniu.");
        var received = await _api.GetArrayAsync("/api/orders?status=Received&page=1&pageSize=50&sortBy=orderedAtUtc&sortDir=asc");
        var packing = await _api.GetArrayAsync("/api/orders?status=Packing&page=1&pageSize=50&sortBy=orderedAtUtc&sortDir=asc");
        var orders = received.OfType<JsonObject>().Concat(packing.OfType<JsonObject>()).ToArray();

        AddMetric("Kolejka pakowania", orders.Length.ToString(CultureInfo.InvariantCulture));
        if (orders.Length == 0)
        {
            AddText("Brak zamówień gotowych do pakowania.", false);
        }

        foreach (var order in orders)
        {
            var id = NativeJson.GetText(order, "id", string.Empty);
            AddRowCard(
                NativeJson.GetText(order, "orderNumber"),
                NativeJson.GetText(order, "customerName") + " · " + NativeStatusLabel.Translate(NativeJson.GetText(order, "status", string.Empty)),
                "Pozycje: " + NativeJson.GetText(order, "itemCount"),
                async () => await PackOrderAsync(id),
                "orders");
        }

        _feedback.Text = "Kolejka pobrana z API. Odśwież, aby zobaczyć nowe zamówienia.";
        AddButton("Odśwież kolejkę", LoadAsync);
    }

    private async Task PackOrderAsync(string orderId)
    {
        var order = await _api.GetAsync("/api/orders/" + orderId) as JsonObject
            ?? throw new InvalidOperationException("Nie udało się pobrać zamówienia.");
        var items = order["items"] as JsonArray ?? new JsonArray();
        if (items.Count == 0) throw new InvalidOperationException("Zamówienie nie ma pozycji.");

        var itemId = await ChooseIdAsync(items, "Pozycja do spakowania", obj =>
            NativeJson.GetText(obj, "productSku") + " · " + NativeJson.GetText(obj, "productName") +
            " (" + NativeJson.GetText(obj, "quantity") + ")");
        if (itemId is null) return;

        var typeId = await ChooseIdAsync(await _api.GetArrayAsync("/api/lookups/package-types"),
            "Typ paczki", obj => NativeJson.GetText(obj, "name"));
        var stationId = await ChooseIdAsync(await _api.GetArrayAsync("/api/lookups/packing-stations"),
            "Stanowisko", obj => NativeJson.GetText(obj, "name"));
        var employeeId = await ChooseIdAsync(await _api.GetArrayAsync("/api/lookups/employees"),
            "Operator", obj => NativeJson.GetText(obj, "displayName"));
        if (typeId is null || stationId is null || employeeId is null) return;

        var item = items.OfType<JsonObject>().First(x => NativeJson.GetText(x, "id") == itemId);
        var qty = await PromptPositiveIntegerAsync("Ilość", "Ilość do spakowania", NativeJson.GetText(item, "quantity", "1"));
        await _api.PostAsync("/api/packages", new
        {
            orderId,
            packageTypeId = typeId,
            packingStationId = stationId,
            packedByEmployeeId = employeeId,
            weightKg = (decimal?)null,
            items = new[] { new { orderItemId = itemId, quantity = qty } },
        });
        await DisplayAlert("Pakowanie", "Paczka została utworzona.", "OK");
        await LoadAsync();
    }
}
