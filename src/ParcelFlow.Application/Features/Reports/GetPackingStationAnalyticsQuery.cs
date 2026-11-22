using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;

namespace ParcelFlow.Application.Features.Reports;

public sealed record GetPackingStationAnalyticsQuery(DateOnly FromDate, DateOnly ToDate)
    : IQuery<PackingStationAnalyticsReportDto>;

public sealed class GetPackingStationAnalyticsQueryHandler(IParcelFlowDbContext db)
    : IQueryHandler<GetPackingStationAnalyticsQuery, PackingStationAnalyticsReportDto>
{
    public async Task<Result<PackingStationAnalyticsReportDto>> HandleAsync(
        GetPackingStationAnalyticsQuery query,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (query.ToDate < query.FromDate)
        {
            return Error.Validation(new Dictionary<string, string[]>
            {
                ["toDate"] = ["ToDate must be on or after FromDate."],
            });
        }

        var fromOffset = new DateTimeOffset(query.FromDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc));
        var toOffset = new DateTimeOffset(query.ToDate.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc));

        var packages = await db.Packages.AsNoTracking()
            .Where(p => p.PackedAtUtc != null && p.PackedAtUtc >= fromOffset && p.PackedAtUtc < toOffset)
            .Select(p => new
            {
                p.PackingStationId,
                StationName = p.PackingStation.Name,
                OperatorName = p.PackedByEmployee.FirstName + " " + p.PackedByEmployee.LastName,
                p.PackedAtUtc,
                OrderOrderedAt = p.Order.OrderedAtUtc,
            })
            .ToListAsync(cancellationToken);

        var stations = packages
            .GroupBy(p => new { p.PackingStationId, p.StationName, p.OperatorName })
            .Select(g =>
            {
                var minutes = g
                    .Where(x => x.PackedAtUtc is not null)
                    .Select(x => (x.PackedAtUtc!.Value - x.OrderOrderedAt).TotalMinutes)
                    .Where(m => m >= 0)
                    .ToList();
                return new PackingStationStatDto(
                    g.Key.PackingStationId,
                    g.Key.StationName,
                    g.Key.OperatorName,
                    g.Count(),
                    minutes.Count == 0 ? null : minutes.Average());
            })
            .OrderByDescending(s => s.PackageCount)
            .ToArray();

        return new PackingStationAnalyticsReportDto(query.FromDate, query.ToDate, stations);
    }
}
