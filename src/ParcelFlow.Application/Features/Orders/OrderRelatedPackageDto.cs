using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Application.Features.Orders;

public sealed record OrderRelatedPackageDto(
    PackageId Id,
    string PackageNumber,
    string Status,
    ShipmentId? ShipmentId,
    string? TrackingNumber,
    ExceptionCaseId? OpenExceptionId,
    string? OpenExceptionNumber);
