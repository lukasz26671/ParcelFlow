namespace ParcelFlow.Application.Features.Reports;

public sealed record ConveyorSortingPerformanceReportDto(
    DateOnly FromDate,
    DateOnly ToDate,
    IReadOnlyList<ConveyorLineStatDto> Lines,
    IReadOnlyList<SortingZoneStatDto> Zones,
    int UnassignedShipments,
    int ExceptionLinkedPackages);
