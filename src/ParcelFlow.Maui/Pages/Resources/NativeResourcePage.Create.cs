using System.Text.Json.Nodes;
using System.Globalization;

namespace ParcelFlow.Maui;

public partial class NativeResourcePage
{
    private bool _creating;

    private async Task CreateAsync()
    {
        if (_creating) return;
        _creating = true;
        try
        {
            var created = _kind switch
            {
                "customers" => await CreateCustomerAsync(),
                "products" => await CreateProductAsync(),
                "orders" => await CreateOrderAsync(),
                "packages" => await CreatePackageAsync(),
                "shipments" => await CreateShipmentAsync(),
                "exceptions" => await CreateExceptionAsync(),
                _ => false,
            };
            if (!created) return;

            await LoadAsync();
            await DisplayAlert("Zapisano", "Rekord został utworzony przez ParcelFlow API.", "OK");
        }
        catch (Exception exception)
        {
            await DisplayAlert("Nie udało się zapisać", exception.GetBaseException().Message, "OK");
        }
        finally
        {
            _creating = false;
        }
    }

    private async Task<bool> CreateProductCategoryAsync()
    {
        var fields = new[]
        {
            FormText("code", "Kod kategorii", required: true),
            FormText("name", "Nazwa kategorii", required: true),
            FormText("description", "Opis", kind: NativeFormFieldKind.Multiline),
        };
        var values = await ShowFormAsync("Nowa kategoria", "Dodaj kategorię do katalogu produktów.", "products", fields);
        if (values is null) return false;

        await _api.PostAsync("/api/product-categories", new
        {
            code = StringValue(values, "code"),
            name = StringValue(values, "name"),
            description = StringValue(values, "description"),
        });
        await DisplayAlert("Kategoria", "Kategoria produktu została utworzona.", "OK");
        return true;
    }

    private async Task<bool> CreateCustomerAsync()
    {
        var fields = new[]
        {
            FormText("name", "Nazwa firmy", required: true, placeholder: "Nazwa klienta"),
            FormText("code", "Kod klienta", placeholder: "Opcjonalny kod"),
            FormText("email", "Adres e-mail", placeholder: "kontakt@firma.pl", kind: NativeFormFieldKind.Email, maxLength: 256),
            FormText("phone", "Telefon", placeholder: "+48 ...", maxLength: 64),
            FormText("addressLine1", "Ulica i numer", maxLength: 256),
            FormText("city", "Miasto", maxLength: 128),
            FormText("postalCode", "Kod pocztowy", maxLength: 32),
            FormText("country", "Kraj", defaultValue: "PL", maxLength: 64),
            FormToggle("isActive", "Klient aktywny", true),
        };
        var values = await ShowFormAsync("Nowy klient", "Uzupełnij dane firmy i dane kontaktowe.", "customers", fields);
        if (values is null) return false;

        await _api.PostAsync("/api/customers", new
        {
            name = StringValue(values, "name"),
            code = StringValue(values, "code"),
            email = StringValue(values, "email"),
            phone = StringValue(values, "phone"),
            addressLine1 = StringValue(values, "addressLine1"),
            city = StringValue(values, "city"),
            postalCode = StringValue(values, "postalCode"),
            country = StringValue(values, "country"),
            isActive = BoolValue(values, "isActive"),
        });
        return true;
    }

    private async Task<bool> CreateProductAsync()
    {
        var categories = ToOptions(
            await _api.GetArrayAsync("/api/lookups/product-categories"),
            obj => NativeJson.GetText(obj, "name") + " (" + NativeJson.GetText(obj, "code") + ")");
        if (categories.Count == 0)
            throw new InvalidOperationException("Najpierw utwórz kategorię produktu.");

        var fields = new[]
        {
            FormChoice("productCategoryId", "Kategoria", categories, required: true),
            FormText("sku", "SKU", required: true),
            FormText("name", "Nazwa produktu", required: true),
            FormNumber("unitPrice", "Cena jednostkowa", "0", required: true, isDecimal: true),
            FormNumber("weightKg", "Waga w kg", "0.5", isDecimal: true),
            FormToggle("isActive", "Produkt aktywny", true),
        };
        var values = await ShowFormAsync("Nowy produkt", "Dodaj produkt do katalogu i określ jego parametry.", "products", fields);
        if (values is null) return false;

        await _api.PostAsync("/api/products", new
        {
            sku = StringValue(values, "sku"),
            name = StringValue(values, "name"),
            productCategoryId = StringValue(values, "productCategoryId"),
            unitPrice = DecimalValue(values, "unitPrice") ?? 0m,
            weightKg = DecimalValue(values, "weightKg") ?? 0.5m,
            isActive = BoolValue(values, "isActive"),
        });
        return true;
    }

    private async Task<bool> CreateOrderAsync()
    {
        var customers = ToOptions(await _api.GetArrayAsync("/api/lookups/customers"),
            obj => NativeJson.GetText(obj, "name") + " (" + NativeJson.GetText(obj, "code") + ")");
        var products = ToOptions(await _api.GetArrayAsync("/api/lookups/products"),
            obj => NativeJson.GetText(obj, "sku") + " · " + NativeJson.GetText(obj, "name"));
        if (customers.Count == 0 || products.Count == 0)
            throw new InvalidOperationException("Do utworzenia zamówienia potrzebny jest co najmniej jeden klient i jeden produkt.");

        var fields = new[]
        {
            FormChoice("customerId", "Klient", customers, required: true),
            FormText("orderNumber", "Numer zamówienia", placeholder: "Pozostaw puste, aby wygenerować automatycznie"),
            FormChoice("productId", "Produkt", products, required: true),
            FormNumber("quantity", "Ilość", "1", required: true),
            FormText("notes", "Uwagi", kind: NativeFormFieldKind.Multiline),
        };
        var values = await ShowFormAsync("Nowe zamówienie", "Wybierz odbiorcę, produkt i ilość. Formularz tworzy jedną pozycję.", "orders", fields);
        if (values is null) return false;

        await _api.PostAsync("/api/orders", new
        {
            customerId = StringValue(values, "customerId"),
            orderNumber = StringValue(values, "orderNumber"),
            notes = StringValue(values, "notes"),
            items = new[]
            {
                new
                {
                    productId = StringValue(values, "productId"),
                    quantity = IntValue(values, "quantity") ?? 1,
                },
            },
        });
        return true;
    }

    private async Task<bool> CreatePackageAsync()
    {
        var orders = ToOptions(
            await _api.GetArrayAsync("/api/orders?page=1&pageSize=100&sortBy=orderedAtUtc&sortDir=desc"),
            obj => NativeJson.GetText(obj, "orderNumber") + " · " + NativeJson.GetText(obj, "customerName"));
        if (orders.Count == 0)
            throw new InvalidOperationException("Brak zamówień dostępnych do pakowania.");

        var orderResult = await ShowFormAsync(
            "Wybierz zamówienie",
            "Najpierw wskaż zamówienie, dla którego ma powstać paczka.",
            "orders",
            [FormChoice("orderId", "Zamówienie", orders, required: true)],
            submitText: "Dalej");
        if (orderResult is null) return false;

        var orderId = StringValue(orderResult, "orderId");
        if (string.IsNullOrWhiteSpace(orderId)) return false;

        var order = await _api.GetAsync("/api/orders/" + Uri.EscapeDataString(orderId)) as JsonObject;
        var orderItems = order?["items"] as JsonArray ?? new JsonArray();
        var itemOptions = ToOptions(orderItems, obj =>
            NativeJson.GetText(obj, "productSku") + " · " + NativeJson.GetText(obj, "productName") +
            " (ilość: " + NativeJson.GetText(obj, "quantity") + ")");
        if (itemOptions.Count == 0)
            throw new InvalidOperationException("Wybrane zamówienie nie zawiera pozycji do spakowania.");

        var itemResult = await ShowFormAsync(
            "Wybierz pozycję",
            "Wybierz pozycję zamówienia, która ma zostać umieszczona w paczce.",
            "orders",
            [FormChoice("orderItemId", "Pozycja zamówienia", itemOptions, required: true)],
            submitText: "Dalej");
        if (itemResult is null) return false;

        var orderItemId = StringValue(itemResult, "orderItemId");
        if (string.IsNullOrWhiteSpace(orderItemId)) return false;

        var selectedItem = orderItems.OfType<JsonObject>()
            .FirstOrDefault(obj => NativeJson.GetText(obj, "id") == orderItemId);
        if (selectedItem is null)
            throw new InvalidOperationException("Wybrana pozycja nie należy już do tego zamówienia. Odśwież listę i spróbuj ponownie.");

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
            FormChoice("packageTypeId", "Typ paczki", types, required: true),
            FormChoice("packingStationId", "Stanowisko pakowania", stations, required: true),
            FormChoice("packedByEmployeeId", "Operator", employees, required: true),
            FormNumber("quantity", "Ilość do spakowania", defaultQuantity, required: true),
            FormNumber("weightKg", "Waga paczki w kg", string.Empty, isDecimal: true),
        };
        var values = await ShowFormAsync(
            "Nowa paczka",
            "Wybierz parametry pakowania. Domyślna ilość odpowiada całej wybranej pozycji.",
            "packages",
            fields);
        if (values is null) return false;

        await _api.PostAsync("/api/packages", new
        {
            orderId,
            packageTypeId = StringValue(values, "packageTypeId"),
            packingStationId = StringValue(values, "packingStationId"),
            packedByEmployeeId = StringValue(values, "packedByEmployeeId"),
            weightKg = DecimalValue(values, "weightKg"),
            items = new[]
            {
                new
                {
                    orderItemId,
                    quantity = IntValue(values, "quantity") ?? int.Parse(defaultQuantity, CultureInfo.InvariantCulture),
                },
            },
        });
        return true;
    }

    private async Task<bool> CreateShipmentAsync()
    {
        var packages = ToOptions(await _api.GetArrayAsync("/api/lookups/packages"), obj =>
            NativeJson.GetText(obj, "packageNumber") + " · " + NativeJson.GetText(obj, "orderNumber"));
        var carriers = ToOptions(await _api.GetArrayAsync("/api/lookups/carriers"), obj => NativeJson.GetText(obj, "name"));
        var zones = ToOptions(await _api.GetArrayAsync("/api/lookups/sorting-zones"), obj => NativeJson.GetText(obj, "name"));
        var employees = ToOptions(await _api.GetArrayAsync("/api/lookups/employees"), obj => NativeJson.GetText(obj, "displayName"));
        if (packages.Count == 0 || carriers.Count == 0)
            throw new InvalidOperationException("Do wysyłki potrzebna jest gotowa paczka i co najmniej jeden przewoźnik.");

        var fields = new[]
        {
            FormChoice("packageId", "Paczka", packages, required: true),
            FormChoice("carrierId", "Przewoźnik", carriers, required: true),
            FormChoice("sortingZoneId", "Strefa sortowania (opcjonalnie)", zones, optional: true),
            FormChoice("employeeId", "Operator (opcjonalnie)", employees, optional: true),
            FormText("eventNotes", "Uwagi do zdarzenia początkowego", kind: NativeFormFieldKind.Multiline),
        };
        var values = await ShowFormAsync("Nowa wysyłka", "Przygotuj przesyłkę i wybierz przewoźnika.", "shipments", fields);
        if (values is null) return false;

        await _api.PostAsync("/api/shipments", new
        {
            packageId = StringValue(values, "packageId"),
            carrierId = StringValue(values, "carrierId"),
            sortingZoneId = StringValue(values, "sortingZoneId"),
            employeeId = StringValue(values, "employeeId"),
            eventNotes = StringValue(values, "eventNotes"),
        });
        return true;
    }

    private async Task<bool> CreateExceptionAsync()
    {
        var reasons = ToOptions(await _api.GetArrayAsync("/api/lookups/exception-reasons"), obj =>
            NativeJson.GetText(obj, "name") + " (" + NativeJson.GetText(obj, "code") + ")");
        var shipments = ToOptions(await _api.GetArrayAsync("/api/lookups/shipments"), obj =>
            NativeJson.GetText(obj, "trackingNumber") + " · " + NativeJson.GetText(obj, "packageNumber"));
        if (reasons.Count == 0)
            throw new InvalidOperationException("Brak skonfigurowanych powodów incydentów.");

        var fields = new[]
        {
            FormChoice("exceptionReasonCodeId", "Powód incydentu", reasons, required: true),
            FormChoice("shipmentId", "Powiązana przesyłka (opcjonalnie)", shipments, optional: true),
            FormText("notes", "Opis incydentu", kind: NativeFormFieldKind.Multiline),
        };
        var values = await ShowFormAsync("Nowy incydent", "Opisz problem i opcjonalnie powiąż go z przesyłką.", "exceptions", fields);
        if (values is null) return false;

        await _api.PostAsync("/api/exceptions", new
        {
            exceptionReasonCodeId = StringValue(values, "exceptionReasonCodeId"),
            shipmentId = StringValue(values, "shipmentId"),
            notes = StringValue(values, "notes"),
        });
        return true;
    }

    private Task<IReadOnlyDictionary<string, object?>?> ShowFormAsync(
        string title,
        string subtitle,
        string iconKey,
        IReadOnlyList<NativeFormField> fields,
        string submitText = "Utwórz") =>
        NativeEntityFormPage.ShowAsync(this, title, subtitle, iconKey, fields, submitText);

    private static NativeFormField FormText(
        string key, string label, bool required = false, string? defaultValue = null,
        string? placeholder = null, NativeFormFieldKind kind = NativeFormFieldKind.Text, int maxLength = 512) =>
        new()
        {
            Key = key, Label = label, IsRequired = required, Kind = kind,
            Value = defaultValue ?? string.Empty, Placeholder = placeholder ?? string.Empty, MaxLength = maxLength,
        };

    private static NativeFormField FormNumber(
        string key, string label, string defaultValue, bool required = false, bool isDecimal = false) =>
        FormText(key, label, required, defaultValue,
            isDecimal ? "np. 0,5" : "Liczba większa od zera",
            isDecimal ? NativeFormFieldKind.Decimal : NativeFormFieldKind.Integer);

    private static NativeFormField FormToggle(string key, string label, bool defaultValue) =>
        new() { Key = key, Label = label, Kind = NativeFormFieldKind.Toggle, BoolValue = defaultValue };

    private static NativeFormField FormChoice(
        string key, string label, IReadOnlyList<NativeFormOption> options, bool required = false, bool optional = false) =>
        new()
        {
            Key = key, Label = label,
            Kind = optional ? NativeFormFieldKind.OptionalChoice : NativeFormFieldKind.Choice,
            Options = options, IsRequired = required,
            Placeholder = optional ? "Nie wybieraj" : "Wybierz pozycję",
        };

    private static IReadOnlyList<NativeFormOption> ToOptions(JsonArray options, Func<JsonObject, string> label) =>
        options.OfType<JsonObject>()
            .Select(obj => new NativeFormOption
            {
                Id = NativeJson.GetText(obj, "id", string.Empty),
                Label = label(obj),
            })
            .Where(item => !string.IsNullOrWhiteSpace(item.Id))
            .ToArray();

    private static string? StringValue(IReadOnlyDictionary<string, object?> values, string key) =>
        values.TryGetValue(key, out var value) ? value as string : null;

    private static bool BoolValue(IReadOnlyDictionary<string, object?> values, string key) =>
        values.TryGetValue(key, out var value) && value is bool flag && flag;

    private static decimal? DecimalValue(IReadOnlyDictionary<string, object?> values, string key) =>
        values.TryGetValue(key, out var value) && value is decimal amount ? amount : null;

    private static int? IntValue(IReadOnlyDictionary<string, object?> values, string key) =>
        values.TryGetValue(key, out var value) && value is int amount ? amount : null;

    private async Task<string?> ChooseIdAsync(
        JsonArray options,
        string title,
        Func<JsonObject, string> label)
    {
        var mapped = options.OfType<JsonObject>()
            .Select(obj => new NativeFormOption
            {
                Id = NativeJson.GetText(obj, "id", string.Empty),
                Label = label(obj),
            })
            .Where(item => !string.IsNullOrWhiteSpace(item.Id))
            .ToArray();

        if (mapped.Length == 0)
        {
            await DisplayAlert(title, "API nie zwróciło dostępnych pozycji.", "OK");
            return null;
        }

        var field = new NativeFormField
        {
            Key = "selectedId",
            Label = title,
            Kind = NativeFormFieldKind.Choice,
            Options = mapped,
            IsRequired = true,
        };
        var result = await NativeEntityFormPage.ShowAsync(
            this,
            title,
            "Wybierz pozycję z danych dostępnych w ParcelFlow API.",
            "search",
            [field],
            "Wybierz");

        return result?.GetValueOrDefault("selectedId") as string;
    }

}
