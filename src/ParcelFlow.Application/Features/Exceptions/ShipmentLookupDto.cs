using ParcelFlow.Domain.Ids;
namespace ParcelFlow.Application.Features.Exceptions;

public sealed record ShipmentLookupDto(ShipmentId Id, string TrackingNumber, string PackageNumber);
