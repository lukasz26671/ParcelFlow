using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;

namespace ParcelFlow.Application.Features.Reports;

public sealed record GetConveyorSortingPerformanceQuery(DateOnly FromDate, DateOnly ToDate)
    : IQuery<ConveyorSortingPerformanceReportDto>;

public sealed class GetConveyorSortingPerformanceQueryHandler(IParcelFlowDbContext db)
    : IQueryHandler<GetConveyorSortingPerformanceQuery, ConveyorSortingPerformanceReportDto>
{
    public async Task<Result<ConveyorSortingPerformanceReportDto>> HandleAsync(
        GetConveyorSortingPerformanceQuery query,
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

        var lines = await db.ConveyorLines.AsNoTracking()
            .OrderBy(l => l.Code)
            .Select(l => new ConveyorLineStatDto(
                l.Id,
                l.Code,
                l.Name,
                l.Status.ToString(),
                l.SortingZones.Count,
                l.SortingZones.SelectMany(z => z.Shipments)
                    .Count(s => s.Events.Any(e => e.OccurredAtUtc >= fromOffset && e.OccurredAtUtc < toOffset))))
            .ToListAsync(cancellationToken);

        var zones = await db.SortingZones.AsNoTracking()
            .OrderBy(z => z.Code)
            .Select(z => new SortingZoneStatDto(
                z.Id,
                z.Code,
                z.Name,
                z.ConveyorLine.Code,
                z.Shipments.Count(s =>
                    s.Events.Any(e => e.OccurredAtUtc >= fromOffset && e.OccurredAtUtc < toOffset))))
            .ToListAsync(cancellationToken);

        var unassigned = await db.Shipments.AsNoTracking()
            .CountAsync(s => s.SortingZoneId == null, cancellationToken);

        var exceptionLinked = await db.ExceptionCases.AsNoTracking()
            .Where(c => c.OpenedAtUtc >= fromOffset && c.OpenedAtUtc < toOffset && c.PackageId != null)
            .Select(c => c.PackageId)
            .Distinct()
            .CountAsync(cancellationToken);

        return new ConveyorSortingPerformanceReportDto(
            query.FromDate,
            query.ToDate,
            lines,
            zones,
            unassigned,
            exceptionLinked);
    }
}
