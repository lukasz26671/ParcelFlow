namespace ParcelFlow.Application.Features.Reports;

public sealed record ExceptionSlaOverviewReportDto(
    DateOnly FromDate,
    DateOnly ToDate,
    int OpenCount,
    int InProgressCount,
    int ResolvedCount,
    double? AverageResolutionHours,
    int OverdueOpenCount,
    IReadOnlyList<ExceptionReasonStatDto> ByReason);
