using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;

namespace ParcelFlow.Application.Features.Reports;

public sealed record GetExceptionSlaOverviewQuery(DateOnly FromDate, DateOnly ToDate, int SlaHours = 24)
    : IQuery<ExceptionSlaOverviewReportDto>;

public sealed class GetExceptionSlaOverviewQueryHandler(IParcelFlowDbContext db)
    : IQueryHandler<GetExceptionSlaOverviewQuery, ExceptionSlaOverviewReportDto>
{
    public async Task<Result<ExceptionSlaOverviewReportDto>> HandleAsync(
        GetExceptionSlaOverviewQuery query,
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
        var sla = TimeSpan.FromHours(query.SlaHours <= 0 ? 24 : query.SlaHours);
        var now = DateTimeOffset.UtcNow;

        var cases = await db.ExceptionCases.AsNoTracking()
            .Where(c => c.OpenedAtUtc >= fromOffset && c.OpenedAtUtc < toOffset)
            .Select(c => new { c.Status, c.Reason, c.OpenedAtUtc, c.ResolvedAtUtc })
            .ToListAsync(cancellationToken);

        var open = cases.Count(c => c.Status == ExceptionCaseStatus.Open);
        var inProgress = cases.Count(c => c.Status == ExceptionCaseStatus.InProgress);
        var resolved = cases.Where(c => c.Status == ExceptionCaseStatus.Resolved && c.ResolvedAtUtc is not null).ToList();
        var avgHours = resolved.Count == 0
            ? (double?)null
            : resolved.Average(c => (c.ResolvedAtUtc!.Value - c.OpenedAtUtc).TotalHours);

        var overdue = cases.Count(c =>
            c.Status is ExceptionCaseStatus.Open or ExceptionCaseStatus.InProgress &&
            now - c.OpenedAtUtc > sla);

        var byReason = cases
            .GroupBy(c => c.Reason.Length > 64 ? c.Reason[..64] : c.Reason)
            .Select(g => new ExceptionReasonStatDto(g.Key, g.Count()))
            .OrderByDescending(r => r.Count)
            .Take(12)
            .ToArray();

        return new ExceptionSlaOverviewReportDto(
            query.FromDate,
            query.ToDate,
            open,
            inProgress,
            resolved.Count,
            avgHours,
            overdue,
            byReason);
    }
}
