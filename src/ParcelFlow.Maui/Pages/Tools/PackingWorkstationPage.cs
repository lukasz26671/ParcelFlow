using System.Globalization;
using System.Text.Json.Nodes;

namespace ParcelFlow.Maui;

public sealed class PackingWorkstationPage : NativeToolsPage
{
    public PackingWorkstationPage(ParcelFlowApiClient api, NativeSessionService session)
        : base("packing-workstation", api, session)
    {
    }

    protected override Task LoadContentAsync() => LoadPackingWorkstationAsync();

    private async Task LoadPackingWorkstationAsync()
    {
        AddSection("Stanowisko pakowania", "Zamówienia w statusie Przyjęte oraz W pakowaniu.");
        var received = await _api.GetArrayAsync("/api/orders?status=Received&page=1&pageSize=50&sortBy=orderedAtUtc&sortDir=asc");
        var packing = await _api.GetArrayAsync("/api/orders?status=Packing&page=1&pageSize=50&sortBy=orderedAtUtc&sortDir=asc");
        var orders = received.OfType<JsonObject>().Concat(packing.OfType<JsonObject>()).ToArray();

        AddMetric("Kolejka pakowania", orders.Length.ToString(CultureInfo.InvariantCulture));
        if (orders.Length == 0)
            AddText("Brak zamówień gotowych do pakowania.", false);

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
        var order = await _api.GetAsync("/api/orders/" + Uri.EscapeDataString(orderId)) as JsonObject
            ?? throw new InvalidOperationException("Nie udało się pobrać zamówienia.");
        var items = order["items"] as JsonArray ?? new JsonArray();
        var itemOptions = ToOptions(items, obj =>
            NativeJson.GetText(obj, "productSku") + " · " + NativeJson.GetText(obj, "productName") +
            " (" + NativeJson.GetText(obj, "quantity") + ")");
        if (itemOptions.Count == 0)
            throw new InvalidOperationException("Zamówienie nie zawiera pozycji do spakowania.");

        var itemResult = await NativeEntityFormPage.ShowAsync(
            this,
            "Wybierz pozycję",
            "Wskaż pozycję zamówienia do umieszczenia w paczce.",
            "orders",
            [Choice("orderItemId", "Pozycja zamówienia", itemOptions)],
            "Dalej");
        if (itemResult is null) return;

        var itemId = ReadString(itemResult, "orderItemId");
        var selectedItem = items.OfType<JsonObject>()
            .FirstOrDefault(item => NativeJson.GetText(item, "id") == itemId);
        if (selectedItem is null)
            throw new InvalidOperationException("Wybrana pozycja nie należy już do tego zamówienia.");

        var quantityText = NativeJson.GetText(selectedItem, "quantity", "1");
        var defaultQuantity = int.TryParse(quantityText, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed)
            ? parsed.ToString(CultureInfo.InvariantCulture)
            : "1";
        var types = ToOptions(await _api.GetArrayAsync("/api/lookups/package-types"), obj => NativeJson.GetText(obj, "name"));
        var stations = ToOptions(await _api.GetArrayAsync("/api/lookups/packing-stations"), obj => NativeJson.GetText(obj, "name"));
        var employees = ToOptions(await _api.GetArrayAsync("/api/lookups/employees"), obj => NativeJson.GetText(obj, "displayName"));
        if (types.Count == 0 || stations.Count == 0 || employees.Count == 0)
            throw new InvalidOperationException("Brakuje typu paczki, stanowiska pakowania lub operatora w danych słownikowych.");

        var fields = new[]
        {
            Choice("packageTypeId", "Typ paczki", types),
            Choice("packingStationId", "Stanowisko pakowania", stations),
            Choice("packedByEmployeeId", "Operator", employees),
            new NativeFormField
            {
                Key = "quantity",
                Label = "Ilość do spakowania",
                Kind = NativeFormFieldKind.Integer,
                Value = defaultQuantity,
                IsRequired = true,
                MaxLength = 9,
            },
            new NativeFormField
            {
                Key = "weightKg",
                Label = "Waga paczki w kg",
                Kind = NativeFormFieldKind.Decimal,
                Placeholder = "Opcjonalnie",
            },
        };

        var values = await NativeEntityFormPage.ShowAsync(
            this,
            "Parametry paczki",
            "Domyślna ilość odpowiada całej wybranej pozycji. Możesz ją zmienić.",
            "packages",
            fields);
        if (values is null) return;

        await _api.PostAsync("/api/packages", new
        {
            orderId,
            packageTypeId = ReadString(values, "packageTypeId"),
            packingStationId = ReadString(values, "packingStationId"),
            packedByEmployeeId = ReadString(values, "packedByEmployeeId"),
            weightKg = ReadDecimal(values, "weightKg"),
            items = new[]
            {
                new
                {
                    orderItemId = itemId,
                    quantity = ReadInt(values, "quantity") ?? int.Parse(defaultQuantity, CultureInfo.InvariantCulture),
                },
            },
        });
        await DisplayAlert("Pakowanie", "Paczka została utworzona.", "OK");
        await LoadAsync();
    }

    private static IReadOnlyList<NativeFormOption> ToOptions(JsonArray options, Func<JsonObject, string> label) =>
        options.OfType<JsonObject>()
            .Select(obj => new NativeFormOption
            {
                Id = NativeJson.GetText(obj, "id", string.Empty),
                Label = label(obj),
            })
            .Where(item => !string.IsNullOrWhiteSpace(item.Id))
            .ToArray();

    private static NativeFormField Choice(string key, string label, IReadOnlyList<NativeFormOption> options) =>
        new()
        {
            Key = key,
            Label = label,
            Kind = NativeFormFieldKind.Choice,
            Options = options,
            IsRequired = true,
        };

    private static string? ReadString(IReadOnlyDictionary<string, object?> values, string key) =>
        values.TryGetValue(key, out var value) ? value as string : null;

    private static int? ReadInt(IReadOnlyDictionary<string, object?> values, string key) =>
        values.TryGetValue(key, out var value) && value is int number ? number : null;

    private static decimal? ReadDecimal(IReadOnlyDictionary<string, object?> values, string key) =>
        values.TryGetValue(key, out var value) && value is decimal number ? number : null;
}
