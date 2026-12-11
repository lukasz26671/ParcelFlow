using ParcelFlow.Domain.Ids;
namespace ParcelFlow.Application.Features.Conveyors;

public sealed record ConveyorLineListItemDto(
    ConveyorLineId Id,
    string Code,
    string Name,
    string Status,
    bool IsActive,
    int ZoneCount);
