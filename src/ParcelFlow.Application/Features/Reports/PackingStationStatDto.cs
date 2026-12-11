using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Application.Features.Reports;

public sealed record PackingStationStatDto(
    PackingStationId StationId,
    string StationName,
    string? OperatorName,
    int PackageCount,
    double? AveragePackMinutes);
