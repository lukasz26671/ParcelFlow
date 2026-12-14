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
    private void AddAction(string title, Func<Task> action)
    {
        var icon = title.Contains("PDF", StringComparison.OrdinalIgnoreCase) ? "download"
            : title.Contains("status", StringComparison.OrdinalIgnoreCase) ? "activity"
            : title.Contains("sort", StringComparison.OrdinalIgnoreCase) ? "conveyors"
            : title.Contains("odświe", StringComparison.OrdinalIgnoreCase) ? "refresh"
            : "check";
        var button = new Button { Text = title };
        NativeIcons.Apply(button, icon, primary: true);
        button.Clicked += async (_, _) =>
        {
            try
            {
                await action();
            }
            catch (Exception exception)
            {
                await DisplayAlert("Operacja nieudana", exception.GetBaseException().Message, "OK");
            }
        };
        _detailActions.Add(button);
    }

    private async Task SelectAgainAsync(NativeListRow row)
    {
        await LoadAsync();
        var refreshed = _rows.FirstOrDefault(x => x.Id == row.Id);
        if (refreshed is not null)
        {
            _collection.SelectedItem = refreshed;
        }
    }

    private async Task ChangeConveyorStatusAsync(NativeListRow row)
    {
        var selected = await DisplayActionSheet(
            "Wybierz status linii", "Anuluj", null,
            "Running", "Idle", "Faulted", "Offline");
        if (string.IsNullOrWhiteSpace(selected) || selected == "Anuluj") return;
        await _api.PostAsync("/api/conveyors/" + row.Id + "/status", new { status = selected });
        await LoadAsync();
    }

    private async Task SortPackageAsync()
    {
        var packages = await _api.GetArrayAsync("/api/lookups/packages");
        var zones = await _api.GetArrayAsync("/api/lookups/sorting-zones");
        var packageId = await ChooseIdAsync(packages, "Wybierz paczkę", obj =>
            NativeJson.GetText(obj, "packageNumber") + " · " + NativeJson.GetText(obj, "orderNumber"));
        var zoneId = await ChooseIdAsync(zones, "Wybierz strefę", obj =>
            NativeJson.GetText(obj, "name") + " (" + NativeJson.GetText(obj, "code") + ")");
        if (packageId is null || zoneId is null) return;
        await _api.PostAsync("/api/conveyors/simulate/sort", new { packageId, sortingZoneId = zoneId });
        await DisplayAlert("Sortowanie", "Paczka została przypisana do strefy.", "OK");
    }

    private bool HasPermission(string permission) => _session?.Can(permission) ?? true;

    private string CreatePermission => _kind switch
    {
        "customers" or "products" or "orders" => "Orders.Create",
        "packages" => "Packages.Pack",
        "shipments" => "Shipments.Create",
        "exceptions" => "Incidents.Create",
        _ => string.Empty,
    };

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

    private static string FormatPropertyName(string name)
    {
        var text = System.Text.RegularExpressions.Regex.Replace(name, "([a-z])([A-Z])", "$1 $2");
        return text switch
        {
            "Created At Utc" => "Data utworzenia",
            "Ordered At Utc" => "Data zamówienia",
            "Packed At Utc" => "Data pakowania",
            "Shipped At Utc" => "Data wysyłki",
            "Delivered At Utc" => "Data dostarczenia",
            _ => text,
        };
    }

    private sealed record ResourceDefinition(
        string Title,
        string Description,
        string Endpoint,
        string DetailEndpoint,
        string TitleField,
        string[] SubtitleFields,
        string StatusField,
        string? MetaField,
        string SortBy,
        bool Paged,
        bool HasDetail,
        bool CanCreate,
        string CreateLabel)
    {
        public static ResourceDefinition For(string kind) => kind switch
        {
            "customers" => new("Klienci", "Kartoteka odbiorców i dane do zamówień.", "/api/customers", string.Empty, "name", ["code", "city"], "isActive", "orderCount", "name", true, false, true, "Nowy klient"),
            "products" => new("Produkty", "Katalog SKU, ceny, wagi i kategorie.", "/api/products", string.Empty, "name", ["sku", "categoryName"], "isActive", "unitPrice", "sku", true, false, true, "Nowy produkt"),
            "orders" => new("Zamówienia", "Rejestr zamówień i ich pozycje.", "/api/orders", "/api/orders/", "orderNumber", ["customerName"], "status", "totalAmount", "orderedAtUtc", true, true, true, "Nowe zamówienie"),
            "packages" => new("Paczki", "Paczki, typy opakowań i zawartość.", "/api/packages", "/api/packages/", "packageNumber", ["orderNumber", "packageTypeName"], "status", "itemCount", "packedAtUtc", true, true, true, "Nowa paczka"),
            "shipments" => new("Wysyłki", "Przesyłki, przewoźnicy i historia zdarzeń.", "/api/shipments", "/api/shipments/", "trackingNumber", ["packageNumber", "carrierName"], "status", "eventCount", "trackingNumber", true, true, true, "Nowa wysyłka"),
            "exceptions" => new("Incydenty", "Sprawy operacyjne wymagające obsługi.", "/api/exceptions", "/api/exceptions/", "caseNumber", ["reason", "packageNumber"], "status", "openedAtUtc", "openedAtUtc", true, true, true, "Nowy incydent"),
            "conveyors" => new("Sortownia", "Linie sortujące, ich status i ręczna symulacja przypisania.", "/api/conveyors", string.Empty, "name", ["code"], "status", "zoneCount", "code", false, false, false, string.Empty),
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Nieznany rejestr ParcelFlow."),
        };
    }
}

public static class NativeStatusLabel
{
    public static string Translate(string status) => status switch
    {
        "true" => "Aktywny",
        "false" => "Nieaktywny",
        "Received" => "Przyjęte",
        "Packing" => "W pakowaniu",
        "Packed" => "Spakowane",
        "Created" => "Utworzona",
        "HandedOver" => "Przekazana",
        "InTransit" => "W transporcie",
        "Delivered" => "Dostarczona",
        "Returned" => "Zwrócona",
        "Open" => "Otwarte",
        "InProgress" => "W realizacji",
        "Resolved" => "Rozwiązane",
        "Running" => "Praca",
        "Idle" => "Bezczynna",
        "Faulted" => "Awaria",
        "Offline" => "Offline",
        _ => status,
    };
}
