namespace ParcelFlow.Application.Features.Conveyors;

public sealed record ConveyorLineListItemDto(
    Guid Id,
    string Code,
    string Name,
    string Status,
    bool IsActive,
    int ZoneCount);

public sealed record SortingZoneListItemDto(
    Guid Id,
    string Code,
    string Name,
    Guid ConveyorLineId,
    string ConveyorLineCode,
    int SortOrder);
