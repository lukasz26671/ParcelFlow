using ParcelFlow.Common;

namespace ParcelFlow.Maui.Pages.Resources;

internal sealed record ResourceDefinition(
    ResourceKind Kind,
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
    string CreateLabel,
    string? CreatePermission,
    AppIcon Icon,
    bool FormatMetaAsMoney = false)
{
    public string RouteKey => Kind.GetDisplayName();

    public IReadOnlyList<string> SortFields
    {
        get
        {
            var fields = new List<string> { SortBy, TitleField, StatusField };
            fields.AddRange(SubtitleFields);
            if (!string.IsNullOrWhiteSpace(MetaField))
                fields.Add(MetaField);
            return fields
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();
        }
    }

    public static ResourceDefinition For(ResourceKind kind) => kind switch
    {
        ResourceKind.Customers => new(
            Kind: kind,
            Title: "Klienci",
            Description: "Kartoteka odbiorców i dane do zamówień.",
            Endpoint: ApiRoutes.Customers,
            DetailEndpoint: string.Empty,
            TitleField: JsonFields.Name,
            SubtitleFields: [JsonFields.Code, JsonFields.City],
            StatusField: JsonFields.IsActive,
            MetaField: JsonFields.OrderCount,
            SortBy: JsonFields.Name,
            Paged: true,
            HasDetail: false,
            CanCreate: true,
            CreateLabel: "Nowy klient",
            CreatePermission: AppPermissions.OrdersCreate,
            Icon: AppIcon.Customers),
        ResourceKind.Products => new(
            Kind: kind,
            Title: "Produkty",
            Description: "Katalog SKU, ceny, wagi i kategorie.",
            Endpoint: ApiRoutes.Products,
            DetailEndpoint: string.Empty,
            TitleField: JsonFields.Name,
            SubtitleFields: [JsonFields.Sku, JsonFields.CategoryName],
            StatusField: JsonFields.IsActive,
            MetaField: JsonFields.UnitPrice,
            SortBy: JsonFields.Sku,
            Paged: true,
            HasDetail: false,
            CanCreate: true,
            CreateLabel: "Nowy produkt",
            CreatePermission: AppPermissions.OrdersCreate,
            Icon: AppIcon.Products,
            FormatMetaAsMoney: true),
        ResourceKind.Orders => new(
            Kind: kind,
            Title: "Zamówienia",
            Description: "Rejestr zamówień i ich pozycje.",
            Endpoint: ApiRoutes.Orders,
            DetailEndpoint: ApiRoutes.Orders + "/",
            TitleField: JsonFields.OrderNumber,
            SubtitleFields: [JsonFields.CustomerName],
            StatusField: JsonFields.Status,
            MetaField: JsonFields.TotalAmount,
            SortBy: JsonFields.OrderedAtUtc,
            Paged: true,
            HasDetail: true,
            CanCreate: true,
            CreateLabel: "Nowe zamówienie",
            CreatePermission: AppPermissions.OrdersCreate,
            Icon: AppIcon.Orders,
            FormatMetaAsMoney: true),
        ResourceKind.Packages => new(
            Kind: kind,
            Title: "Paczki",
            Description: "Paczki, typy opakowań i zawartość.",
            Endpoint: ApiRoutes.Packages,
            DetailEndpoint: ApiRoutes.Packages + "/",
            TitleField: JsonFields.PackageNumber,
            SubtitleFields: [JsonFields.OrderNumber, JsonFields.PackageTypeName],
            StatusField: JsonFields.Status,
            MetaField: JsonFields.ItemCount,
            SortBy: JsonFields.PackedAtUtc,
            Paged: true,
            HasDetail: true,
            CanCreate: true,
            CreateLabel: "Nowa paczka",
            CreatePermission: AppPermissions.PackagesPack,
            Icon: AppIcon.Packages),
        ResourceKind.Shipments => new(
            Kind: kind,
            Title: "Wysyłki",
            Description: "Przesyłki, przewoźnicy i historia zdarzeń.",
            Endpoint: ApiRoutes.Shipments,
            DetailEndpoint: ApiRoutes.Shipments + "/",
            TitleField: JsonFields.TrackingNumber,
            SubtitleFields: [JsonFields.PackageNumber, JsonFields.CarrierName],
            StatusField: JsonFields.Status,
            MetaField: JsonFields.EventCount,
            SortBy: JsonFields.TrackingNumber,
            Paged: true,
            HasDetail: true,
            CanCreate: true,
            CreateLabel: "Nowa wysyłka",
            CreatePermission: AppPermissions.ShipmentsCreate,
            Icon: AppIcon.Shipments),
        ResourceKind.Exceptions => new(
            Kind: kind,
            Title: "Incydenty",
            Description: "Sprawy operacyjne wymagające obsługi.",
            Endpoint: ApiRoutes.Exceptions,
            DetailEndpoint: ApiRoutes.Exceptions + "/",
            TitleField: JsonFields.CaseNumber,
            SubtitleFields: [JsonFields.Reason, JsonFields.PackageNumber],
            StatusField: JsonFields.Status,
            MetaField: JsonFields.OpenedAtUtc,
            SortBy: JsonFields.OpenedAtUtc,
            Paged: true,
            HasDetail: true,
            CanCreate: true,
            CreateLabel: "Nowy incydent",
            CreatePermission: AppPermissions.IncidentsCreate,
            Icon: AppIcon.Exceptions),
        ResourceKind.Conveyors => new(
            Kind: kind,
            Title: "Sortownia",
            Description: "Linie sortujące, ich status i ręczna symulacja przypisania.",
            Endpoint: ApiRoutes.Conveyors,
            DetailEndpoint: string.Empty,
            TitleField: JsonFields.Name,
            SubtitleFields: [JsonFields.Code],
            StatusField: JsonFields.Status,
            MetaField: JsonFields.ZoneCount,
            SortBy: JsonFields.Code,
            Paged: false,
            HasDetail: false,
            CanCreate: false,
            CreateLabel: string.Empty,
            CreatePermission: null,
            Icon: AppIcon.Conveyors),
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Nieznany rejestr ParcelFlow."),
    };
}
