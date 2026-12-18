using System.Globalization;
using System.Text.Json.Nodes;
using ParcelFlow.Domain.Entities.Orders;

namespace ParcelFlow.Maui.Services.Forms;

public sealed class PackOrderWorkflow(ParcelFlowApiClient api, Page page)
{
    public async Task<string?> RunAsync(string? preselectedOrderId = null)
    {
        var orderId = preselectedOrderId;
        if (string.IsNullOrWhiteSpace(orderId))
        {
            var orders = await LoadPackableOrderOptionsAsync();
            if (orders.Count == 0)
                throw new InvalidOperationException(
                    "Brak zamówień w statusie Przyjęte lub W pakowaniu. Utwórz nowe zamówienie albo sprawdź kolejkę na stanowisku pakowania.");

            var orderResult = await EntityFormPage.ShowAsync(
                page,
                "Wybierz zamówienie",
                "Można pakować tylko zamówienia w statusie Przyjęte lub W pakowaniu.",
                AppIcon.Orders,
                [FormFieldFactory.Choice("orderId", "Zamówienie", orders, required: true)],
                UiText.Next);
            orderId = FormValues.From(orderResult)?.String("orderId");
            if (string.IsNullOrWhiteSpace(orderId))
                return null;
        }

        var order = await api.GetAsync(ApiRoutes.Order(orderId)) as JsonObject
            ?? throw new InvalidOperationException("Nie udało się pobrać zamówienia.");

        var status = Json.GetText(order, JsonFields.Status, string.Empty);
        if (!Enum.TryParse<OrderStatus>(status, ignoreCase: true, out var orderStatus) ||
            orderStatus is not (OrderStatus.Received or OrderStatus.Packing))
        {
            throw new InvalidOperationException(
                "Zamówienie nie może być pakowane w statusie „" + StatusLabel.Translate(status, ResourceKind.Orders) +
                "”. Dozwolone: Przyjęte, W pakowaniu.");
        }

        var orderItems = order[JsonFields.Items] as JsonArray ?? [];
        var itemOptions = ApiLookups.ToOptions(orderItems, obj =>
            Json.GetText(obj, JsonFields.ProductSku) + " · " + Json.GetText(obj, JsonFields.ProductName) +
            " (ilość: " + Json.GetText(obj, JsonFields.Quantity) + ")");
        if (itemOptions.Count == 0)
            throw new InvalidOperationException("Wybrane zamówienie nie zawiera pozycji do spakowania.");

        var itemResult = await EntityFormPage.ShowAsync(
            page,
            "Wybierz pozycję",
            "Wybierz pozycję zamówienia, która ma zostać umieszczona w paczce.",
            AppIcon.Orders,
            [FormFieldFactory.Choice("orderItemId", "Pozycja zamówienia", itemOptions, required: true)],
            UiText.Next);
        var orderItemId = FormValues.From(itemResult)?.String("orderItemId");
        if (string.IsNullOrWhiteSpace(orderItemId))
            return null;

        var selectedItem = orderItems.OfType<JsonObject>()
            .FirstOrDefault(obj => Json.GetText(obj, JsonFields.Id) == orderItemId)
            ?? throw new InvalidOperationException(
                "Wybrana pozycja nie należy już do tego zamówienia. Odśwież listę i spróbuj ponownie.");

        var quantityText = Json.GetText(selectedItem, JsonFields.Quantity, "1");
        var defaultQuantity = int.TryParse(quantityText, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed)
            ? parsed.ToString(CultureInfo.InvariantCulture)
            : "1";

        IReadOnlyList<FormOption> types;
        IReadOnlyList<FormOption> stations;
        IReadOnlyList<FormOption> employees;
        try
        {
            types = ApiLookups.ToOptions(
                await api.GetArrayAsync(ApiRoutes.Lookups.PackageTypes),
                obj => Json.GetText(obj, JsonFields.Name));
            stations = ApiLookups.ToOptions(
                await api.GetArrayAsync(ApiRoutes.Lookups.PackingStations),
                obj => Json.GetText(obj, JsonFields.Name));
            employees = ApiLookups.ToOptions(
                await api.GetArrayAsync(ApiRoutes.Lookups.Employees),
                obj => Json.GetText(obj, JsonFields.DisplayName));
        }
        catch (ApiException exception)
        {
            throw new InvalidOperationException(
                "Nie udało się pobrać słowników pakowania (typ, stanowisko, operator). " +
                "Sprawdź uprawnienie Packages.Pack i dane seed. " + exception.Message,
                exception);
        }

        if (types.Count == 0 || stations.Count == 0 || employees.Count == 0)
            throw new InvalidOperationException(
                "Brakuje typu paczki, stanowiska pakowania lub operatora w danych słownikowych.");

        var fields = new[]
        {
            FormFieldFactory.Choice("packageTypeId", "Typ paczki", types, required: true),
            FormFieldFactory.Choice("packingStationId", "Stanowisko pakowania", stations, required: true),
            FormFieldFactory.Choice("packedByEmployeeId", "Operator", employees, required: true),
            FormFieldFactory.Number("quantity", "Ilość do spakowania", defaultQuantity, required: true),
            FormFieldFactory.Number("weightKg", "Waga paczki w kg", string.Empty, isDecimal: true),
        };
        var values = FormValues.From(await EntityFormPage.ShowAsync(
            page,
            "Nowa paczka",
            "Wybierz parametry pakowania. Domyślna ilość odpowiada całej wybranej pozycji.",
            AppIcon.Packages,
            fields));
        if (values is null)
            return null;

        var created = await api.PostAsync(ApiRoutes.Packages, new
        {
            orderId,
            packageTypeId = values.String("packageTypeId"),
            packingStationId = values.String("packingStationId"),
            packedByEmployeeId = values.String("packedByEmployeeId"),
            weightKg = values.Decimal("weightKg"),
            items = new[]
            {
                new
                {
                    orderItemId,
                    quantity = values.Int("quantity") ?? int.Parse(defaultQuantity, CultureInfo.InvariantCulture),
                },
            },
        });
        return Json.TryGetEntityId(created) ?? string.Empty;
    }

    private async Task<IReadOnlyList<FormOption>> LoadPackableOrderOptionsAsync()
    {
        var received = await api.GetArrayAsync(
            ApiRoutes.OrdersPage(1, 100, JsonFields.OrderedAtUtc, "desc", nameof(OrderStatus.Received)));
        var packing = await api.GetArrayAsync(
            ApiRoutes.OrdersPage(1, 100, JsonFields.OrderedAtUtc, "desc", nameof(OrderStatus.Packing)));

        var merged = received.OfType<JsonObject>()
            .Concat(packing.OfType<JsonObject>())
            .GroupBy(obj => Json.GetText(obj, JsonFields.Id, string.Empty), StringComparer.OrdinalIgnoreCase)
            .Select(group => group.First())
            .Where(obj => !string.IsNullOrWhiteSpace(Json.GetText(obj, JsonFields.Id, string.Empty)))
            .ToArray();

        return ApiLookups.ToOptions(
            new JsonArray(merged.Select(obj => (JsonNode)obj.DeepClone()).ToArray()),
            obj => Json.GetText(obj, JsonFields.OrderNumber) + " · " +
                   Json.GetText(obj, JsonFields.CustomerName) + " · " +
                   StatusLabel.Translate(Json.GetText(obj, JsonFields.Status, string.Empty), ResourceKind.Orders));
    }
}
