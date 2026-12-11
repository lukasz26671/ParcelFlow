using ParcelFlow.Domain.Ids;
namespace ParcelFlow.Application.Features.Shipments;

public sealed record ShipmentDetailDto(
    ShipmentId Id,
    string TrackingNumber,
    PackageId PackageId,
    string PackageNumber,
    CarrierId CarrierId,
    string CarrierName,
    SortingZoneId? SortingZoneId,
    string? SortingZoneName,
    string Status,
    DateTimeOffset? ShippedAtUtc,
    DateTimeOffset? DeliveredAtUtc,
    IReadOnlyList<ShipmentEventDto> Events);
