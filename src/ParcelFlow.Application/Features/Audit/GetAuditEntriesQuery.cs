using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Common.Paging;
using ParcelFlow.Domain.Common;

namespace ParcelFlow.Application.Features.Audit;

public sealed record AuditEntryDto(
    Guid Id,
    DateTimeOffset OccurredAtUtc,
    string EntityType,
    Guid? EntityId,
    string Action,
    string Summary);

public sealed record GetAuditEntriesQuery(
    string? EntityType = null,
    Guid? EntityId = null,
    int Page = 1,
    int PageSize = 50) : IQuery<PagedResult<AuditEntryDto>>;

public sealed class GetAuditEntriesQueryHandler(IParcelFlowDbContext db)
    : IQueryHandler<GetAuditEntriesQuery, PagedResult<AuditEntryDto>>
{
    public async Task<Result<PagedResult<AuditEntryDto>>> HandleAsync(
        GetAuditEntriesQuery query,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var paging = new ListQueryParams(null, null, "desc", query.Page, query.PageSize);
        var source = db.AuditEntries.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(query.EntityType))
        {
            var type = query.EntityType.Trim();
            source = source.Where(a => a.EntityType == type);
        }

        if (query.EntityId is Guid entityId)
        {
            source = source.Where(a => a.EntityId == entityId);
        }

        var projected = source
            .OrderByDescending(a => a.OccurredAtUtc)
            .Select(a => new AuditEntryDto(
                a.Id,
                a.OccurredAtUtc,
                a.EntityType,
                a.EntityId,
                a.Action,
                a.Summary));

        var total = await projected.CountAsync(cancellationToken);
        var items = await projected
            .Skip((paging.SafePage - 1) * paging.SafePageSize)
            .Take(paging.SafePageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<AuditEntryDto>(items, total, paging.SafePage, paging.SafePageSize);
    }
}
