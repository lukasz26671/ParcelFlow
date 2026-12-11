namespace ParcelFlow.Application.Features.Reports;

public sealed record PackingStationAnalyticsReportDto(
    DateOnly FromDate,
    DateOnly ToDate,
    IReadOnlyList<PackingStationStatDto> Stations);
