namespace ParcelFlow.Application.Features.Reports;

public sealed record FulfillmentPerformanceReportDto(
    DateOnly FromDate,
    DateOnly ToDate,
    int OrdersReceived,
    int OrdersCompleted,
    double? AverageOrderToPackageHours,
    IReadOnlyList<DailyThroughputDto> ThroughputByDay);
