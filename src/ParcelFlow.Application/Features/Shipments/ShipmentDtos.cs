namespace ParcelFlow.Application.Features.Shipments;

public sealed record ShipmentListItemDto(
    Guid Id,
    string TrackingNumber,
    Guid PackageId,
    string PackageNumber,
    Guid CarrierId,
    string CarrierName,
    string Status,
    DateTimeOffset? ShippedAtUtc,
    DateTimeOffset? DeliveredAtUtc,
    int EventCount);

public sealed record ShipmentDetailDto(
    Guid Id,
    string TrackingNumber,
    Guid PackageId,
    string PackageNumber,
    Guid CarrierId,
    string CarrierName,
    Guid? SortingZoneId,
    string? SortingZoneName,
    string Status,
    DateTimeOffset? ShippedAtUtc,
    DateTimeOffset? DeliveredAtUtc,
    IReadOnlyList<ShipmentEventDto> Events);

public sealed record ShipmentEventDto(
    Guid Id,
    string EventType,
    DateTimeOffset OccurredAtUtc,
    string? Notes,
    string? EmployeeName);

public sealed record CarrierLookupDto(Guid Id, string Code, string Name);

public sealed record SortingZoneLookupDto(Guid Id, string Code, string Name);

public sealed record PackageLookupDto(
    Guid Id,
    string PackageNumber,
    string OrderNumber,
    string Status,
    bool HasActiveShipment);
