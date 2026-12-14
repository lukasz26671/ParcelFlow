using System.Globalization;
using System.Text.Json.Nodes;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Storage;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls.Shapes;
using Path = System.IO.Path;

namespace ParcelFlow.Maui;

public partial class NativeResourcePage
{
    private async Task CreateAsync()
    {
        try
        {
            switch (_kind)
            {
                case "customers":
                    await CreateCustomerAsync();
                    break;
                case "products":
                    await CreateProductAsync();
                    break;
                case "orders":
                    await CreateOrderAsync();
                    break;
                case "packages":
                    await CreatePackageAsync();
                    break;
                case "shipments":
                    await CreateShipmentAsync();
                    break;
                case "exceptions":
                    await CreateExceptionAsync();
                    break;
                default:
                    return;
            }

            await LoadAsync();
            await DisplayAlert("Zapisano", "Operacja została wykonana przez ParcelFlow API.", "OK");
        }
        catch (Exception exception)
        {
            await DisplayAlert("Nie udało się zapisać", exception.GetBaseException().Message, "OK");
        }
    }

    private async Task CreateProductCategoryAsync()
    {
        var code = await PromptAsync("Nowa kategoria", "Kod", required: true);
        if (code is null) return;
        var name = await PromptAsync("Nowa kategoria", "Nazwa", required: true);
        if (name is null) return;
        var description = await PromptAsync("Nowa kategoria", "Opis (opcjonalnie)");
        await _api.PostAsync("/api/product-categories", new { code, name, description });
        await DisplayAlert("Kategoria", "Kategoria produktu została utworzona.", "OK");
    }

    private async Task CreateCustomerAsync()
    {
        var name = await PromptAsync("Nowy klient", "Nazwa firmy", required: true);
        if (name is null) return;
        var payload = new
        {
            code = await PromptAsync("Kod klienta", "Kod (opcjonalnie)"),
            name,
            email = await PromptAsync("E-mail", "E-mail (opcjonalnie)"),
            phone = await PromptAsync("Telefon", "Telefon (opcjonalnie)"),
            addressLine1 = await PromptAsync("Adres", "Ulica i numer"),
            city = await PromptAsync("Miasto", "Miasto"),
            postalCode = await PromptAsync("Kod pocztowy", "Kod pocztowy"),
            country = await PromptAsync("Kraj", "Kraj", defaultValue: "Polska"),
            isActive = true,
        };
        await _api.PostAsync("/api/customers", payload);
    }

    private async Task CreateProductAsync()
    {
        var categories = await _api.GetArrayAsync("/api/lookups/product-categories");
        var categoryId = await ChooseIdAsync(categories, "Kategoria produktu", obj =>
            NativeJson.GetText(obj, "name") + " (" + NativeJson.GetText(obj, "code") + ")");
        if (categoryId is null) return;
        var sku = await PromptAsync("Nowy produkt", "SKU", required: true);
        if (sku is null) return;
        var name = await PromptAsync("Nowy produkt", "Nazwa", required: true);
        if (name is null) return;
        var price = await PromptDecimalAsync("Nowy produkt", "Cena jednostkowa", "0");
        var weight = await PromptDecimalAsync("Nowy produkt", "Waga w kg", "0.5");
        await _api.PostAsync("/api/products", new
        {
            sku, name, productCategoryId = categoryId,
            unitPrice = price, weightKg = weight, isActive = true,
        });
    }

    private async Task CreateOrderAsync()
    {
        var customers = await _api.GetArrayAsync("/api/lookups/customers");
        var products = await _api.GetArrayAsync("/api/lookups/products");
        var customerId = await ChooseIdAsync(customers, "Wybierz klienta", obj =>
            NativeJson.GetText(obj, "name") + " (" + NativeJson.GetText(obj, "code") + ")");
        var productId = await ChooseIdAsync(products, "Wybierz produkt", obj =>
            NativeJson.GetText(obj, "sku") + " · " + NativeJson.GetText(obj, "name"));
        if (customerId is null || productId is null) return;
        var quantity = await PromptIntegerAsync("Ilość produktu", "Podaj ilość", "1");
        var orderNumber = await PromptAsync("Numer zamówienia", "Pozostaw puste, aby wygenerować automatycznie");
        var notes = await PromptAsync("Uwagi", "Uwagi do zamówienia");
        await _api.PostAsync("/api/orders", new
        {
            customerId,
            orderNumber,
            notes,
            items = new[] { new { productId, quantity } },
        });
    }

    private async Task CreatePackageAsync()
    {
        var orders = await _api.GetArrayAsync("/api/orders?page=1&pageSize=100&sortBy=orderedAtUtc&sortDir=desc");
        var orderId = await ChooseIdAsync(orders, "Wybierz zamówienie", obj =>
            NativeJson.GetText(obj, "orderNumber") + " · " + NativeJson.GetText(obj, "customerName"));
        if (orderId is null) return;
        var order = await _api.GetAsync("/api/orders/" + orderId) as JsonObject;
        var orderItems = order?["items"] as JsonArray ?? new JsonArray();
        if (orderItems.Count == 0) throw new InvalidOperationException("Zamówienie nie zawiera pozycji do spakowania.");
        var orderItemId = await ChooseIdAsync(orderItems, "Wybierz pozycję zamówienia", obj =>
            NativeJson.GetText(obj, "productSku") + " · " + NativeJson.GetText(obj, "productName") +
            " (ilość: " + NativeJson.GetText(obj, "quantity") + ")");
        var types = await _api.GetArrayAsync("/api/lookups/package-types");
        var stations = await _api.GetArrayAsync("/api/lookups/packing-stations");
        var employees = await _api.GetArrayAsync("/api/lookups/employees");
        var typeId = await ChooseIdAsync(types, "Typ paczki", obj => NativeJson.GetText(obj, "name"));
        var stationId = await ChooseIdAsync(stations, "Stanowisko pakowania", obj => NativeJson.GetText(obj, "name"));
        var employeeId = await ChooseIdAsync(employees, "Operator", obj => NativeJson.GetText(obj, "displayName"));
        if (orderItemId is null || typeId is null || stationId is null || employeeId is null) return;
        var selectedItem = orderItems.OfType<JsonObject>().First(obj => NativeJson.GetText(obj, "id") == orderItemId);
        var quantity = await PromptIntegerAsync("Ilość do spakowania", "Ilość", NativeJson.GetText(selectedItem, "quantity", "1"));
        await _api.PostAsync("/api/packages", new
        {
            orderId,
            packageTypeId = typeId,
            packingStationId = stationId,
            packedByEmployeeId = employeeId,
            weightKg = (decimal?)null,
            items = new[] { new { orderItemId, quantity } },
        });
    }

    private async Task CreateShipmentAsync()
    {
        var packages = await _api.GetArrayAsync("/api/lookups/packages");
        var carriers = await _api.GetArrayAsync("/api/lookups/carriers");
        var zones = await _api.GetArrayAsync("/api/lookups/sorting-zones");
        var employees = await _api.GetArrayAsync("/api/lookups/employees");
        var packageId = await ChooseIdAsync(packages, "Wybierz paczkę", obj =>
            NativeJson.GetText(obj, "packageNumber") + " · " + NativeJson.GetText(obj, "orderNumber"));
        var carrierId = await ChooseIdAsync(carriers, "Przewoźnik", obj => NativeJson.GetText(obj, "name"));
        if (packageId is null || carrierId is null) return;
        var zoneId = await ChooseIdAsync(zones, "Strefa sortowania (opcjonalnie)", obj => NativeJson.GetText(obj, "name"));
        var employeeId = await ChooseIdAsync(employees, "Operator (opcjonalnie)", obj => NativeJson.GetText(obj, "displayName"));
        var notes = await PromptAsync("Uwagi", "Uwagi do zdarzenia początkowego");
        await _api.PostAsync("/api/shipments", new
        {
            packageId,
            carrierId,
            sortingZoneId = zoneId,
            employeeId,
            eventNotes = notes,
        });
    }

    private async Task CreateExceptionAsync()
    {
        var reasons = await _api.GetArrayAsync("/api/lookups/exception-reasons");
        var shipments = await _api.GetArrayAsync("/api/lookups/shipments");
        var reasonId = await ChooseIdAsync(reasons, "Powód incydentu", obj =>
            NativeJson.GetText(obj, "name") + " (" + NativeJson.GetText(obj, "code") + ")");
        if (reasonId is null) return;
        var shipmentId = await ChooseIdAsync(shipments, "Powiązana przesyłka (opcjonalnie)", obj =>
            NativeJson.GetText(obj, "trackingNumber") + " · " + NativeJson.GetText(obj, "packageNumber"));
        var notes = await PromptAsync("Opis", "Opis incydentu");
        await _api.PostAsync("/api/exceptions", new
        {
            exceptionReasonCodeId = reasonId,
            shipmentId,
            notes,
        });
    }

    private async Task<string?> ChooseIdAsync(
        JsonArray options,
        string title,
        Func<JsonObject, string> label)
    {
        if (options.Count == 0)
        {
            await DisplayAlert(title, "API nie zwróciło dostępnych pozycji.", "OK");
            return null;
        }

        var map = options.OfType<JsonObject>()
            .Select(obj => (Id: NativeJson.GetText(obj, "id", string.Empty), Label: label(obj)))
            .Where(item => !string.IsNullOrWhiteSpace(item.Id))
            .ToArray();

        var selected = await DisplayActionSheet(title, "Anuluj", null, map.Select(item => item.Label).ToArray());
        if (string.IsNullOrWhiteSpace(selected) || selected == "Anuluj") return null;
        return map.FirstOrDefault(item => item.Label == selected).Id;
    }

    private Task<string?> PromptAsync(
        string title,
        string message,
        bool required = false,
        string? defaultValue = null) =>
        DisplayPromptAsync(
            title,
            message,
            "Dalej",
            "Anuluj",
            initialValue: defaultValue,
            maxLength: 512,
            keyboard: Keyboard.Default);

    private async Task<decimal> PromptDecimalAsync(string title, string message, string defaultValue)
    {
        var value = await DisplayPromptAsync(title, message, "OK", "Anuluj",
            initialValue: defaultValue, keyboard: Keyboard.Numeric);
        if (value is null) return decimal.Parse(defaultValue, CultureInfo.InvariantCulture);
        if (!decimal.TryParse(value, NumberStyles.Number, CultureInfo.CurrentCulture, out var result) &&
            !decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out result))
        {
            throw new InvalidOperationException("Wartość musi być liczbą.");
        }
        return result;
    }

    private async Task<int> PromptIntegerAsync(string title, string message, string defaultValue)
    {
        var value = await DisplayPromptAsync(title, message, "OK", "Anuluj",
            initialValue: defaultValue, keyboard: Keyboard.Numeric);
        return int.TryParse(value, out var result) && result > 0
            ? result
            : int.Parse(defaultValue, CultureInfo.InvariantCulture);
    }
}
