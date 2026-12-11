using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Application.Features.Reports;

public sealed record ConveyorLineStatDto(
    ConveyorLineId LineId,
    string Code,
    string Name,
    string Status,
    int ZoneCount,
    int ShipmentCount);
