using ParcelFlow.Domain.Ids;
namespace ParcelFlow.Application.Features.Conveyors;

public sealed record SortingZoneListItemDto(
    SortingZoneId Id,
    string Code,
    string Name,
    ConveyorLineId ConveyorLineId,
    string ConveyorLineCode,
    int SortOrder);
