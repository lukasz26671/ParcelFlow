namespace ParcelFlow.Application.Features.Reports;

public sealed record FulfillmentPerformanceReportDto(
    DateOnly FromDate,
    DateOnly ToDate,
    int OrdersReceived,
    int OrdersCompleted,
    double? AverageOrderToPackageHours,
    IReadOnlyList<DailyThroughputDto> ThroughputByDay);

public sealed record DailyThroughputDto(DateOnly Day, int OrdersReceived, int PackagesPacked);

public sealed record PackingStationAnalyticsReportDto(
    DateOnly FromDate,
    DateOnly ToDate,
    IReadOnlyList<PackingStationStatDto> Stations);

public sealed record PackingStationStatDto(
    Guid StationId,
    string StationName,
    string? OperatorName,
    int PackageCount,
    double? AveragePackMinutes);

public sealed record ConveyorSortingPerformanceReportDto(
    DateOnly FromDate,
    DateOnly ToDate,
    IReadOnlyList<ConveyorLineStatDto> Lines,
    IReadOnlyList<SortingZoneStatDto> Zones,
    int UnassignedShipments,
    int ExceptionLinkedPackages);

public sealed record ConveyorLineStatDto(
    Guid LineId,
    string Code,
    string Name,
    string Status,
    int ZoneCount,
    int ShipmentCount);

public sealed record SortingZoneStatDto(
    Guid ZoneId,
    string Code,
    string Name,
    string LineCode,
    int ShipmentCount);

public sealed record ExceptionSlaOverviewReportDto(
    DateOnly FromDate,
    DateOnly ToDate,
    int OpenCount,
    int InProgressCount,
    int ResolvedCount,
    double? AverageResolutionHours,
    int OverdueOpenCount,
    IReadOnlyList<ExceptionReasonStatDto> ByReason);

public sealed record ExceptionReasonStatDto(string Reason, int Count);
