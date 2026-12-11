using ParcelFlow.Domain.Ids;
namespace ParcelFlow.Application.Features.Shipments;

public sealed record ShipmentListItemDto(
    ShipmentId Id,
    string TrackingNumber,
    PackageId PackageId,
    string PackageNumber,
    CarrierId CarrierId,
    string CarrierName,
    string Status,
    DateTimeOffset? ShippedAtUtc,
    DateTimeOffset? DeliveredAtUtc,
    int EventCount);
