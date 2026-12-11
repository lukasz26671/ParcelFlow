using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Application.Features.Conveyors;

public sealed record AssignPackageSortingResultDto(
    PackageId PackageId,
    string PackageNumber,
    string Status,
    SortingZoneId SortingZoneId,
    string SortingZoneCode,
    ShipmentId? ShipmentId);
