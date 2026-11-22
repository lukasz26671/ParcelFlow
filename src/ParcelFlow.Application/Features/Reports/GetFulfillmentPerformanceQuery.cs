using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;

namespace ParcelFlow.Application.Features.Reports;

public sealed record GetFulfillmentPerformanceQuery(DateOnly FromDate, DateOnly ToDate)
    : IQuery<FulfillmentPerformanceReportDto>;

public sealed class GetFulfillmentPerformanceQueryHandler(IParcelFlowDbContext db)
    : IQueryHandler<GetFulfillmentPerformanceQuery, FulfillmentPerformanceReportDto>
{
    public async Task<Result<FulfillmentPerformanceReportDto>> HandleAsync(
        GetFulfillmentPerformanceQuery query,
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

        var from = query.FromDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var toExclusive = query.ToDate.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var fromOffset = new DateTimeOffset(from);
        var toOffset = new DateTimeOffset(toExclusive);

        var orders = await db.Orders.AsNoTracking()
            .Where(o => o.OrderedAtUtc >= fromOffset && o.OrderedAtUtc < toOffset)
            .Select(o => new { o.Id, o.OrderedAtUtc, o.Status })
            .ToListAsync(cancellationToken);

        var packages = await db.Packages.AsNoTracking()
            .Where(p => p.PackedAtUtc != null && p.PackedAtUtc >= fromOffset && p.PackedAtUtc < toOffset)
            .Select(p => new { p.OrderId, p.PackedAtUtc })
            .ToListAsync(cancellationToken);

        var completedStatuses = new[] { OrderStatus.Packed, OrderStatus.Shipped };
        var ordersReceived = orders.Count;
        var ordersCompleted = orders.Count(o => completedStatuses.Contains(o.Status));

        var durations = (
            from o in orders
            join p in packages on o.Id equals p.OrderId
            where p.PackedAtUtc is not null
            select (p.PackedAtUtc!.Value - o.OrderedAtUtc).TotalHours).ToList();

        var avgHours = durations.Count == 0 ? (double?)null : durations.Average();

        var days = Enumerable.Range(0, query.ToDate.DayNumber - query.FromDate.DayNumber + 1)
            .Select(i => query.FromDate.AddDays(i))
            .Select(day =>
            {
                var dayStart = new DateTimeOffset(day.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc));
                var dayEnd = dayStart.AddDays(1);
                return new DailyThroughputDto(
                    day,
                    orders.Count(o => o.OrderedAtUtc >= dayStart && o.OrderedAtUtc < dayEnd),
                    packages.Count(p => p.PackedAtUtc >= dayStart && p.PackedAtUtc < dayEnd));
            })
            .ToArray();

        return new FulfillmentPerformanceReportDto(
            query.FromDate,
            query.ToDate,
            ordersReceived,
            ordersCompleted,
            avgHours,
            days);
    }
}
