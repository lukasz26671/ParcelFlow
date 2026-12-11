using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Application.Features.Reports;

public sealed record SortingZoneStatDto(
    SortingZoneId ZoneId,
    string Code,
    string Name,
    string LineCode,
    int ShipmentCount);
