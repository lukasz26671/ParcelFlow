using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Common.Paging;
using ParcelFlow.Domain.Common;

namespace ParcelFlow.Application.Features.Audit;

public sealed record GetAuditEntriesQuery(
    string? EntityType = null,
    Guid? EntityId = null,
    int Page = 1,
    int PageSize = 50) : IQuery<PagedResult<AuditEntryDto>>;
