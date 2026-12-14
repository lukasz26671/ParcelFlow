namespace ParcelFlow.Maui;

    internal sealed record NativeResourceDefinition(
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
        public static NativeResourceDefinition For(string kind) => kind switch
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
