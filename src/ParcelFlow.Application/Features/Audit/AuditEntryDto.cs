using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Common.Paging;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Application.Features.Audit;

public sealed record AuditEntryDto(
    AuditEntryId Id,
    DateTimeOffset OccurredAtUtc,
    string EntityType,
    Guid? EntityId,
    string Action,
    string Summary);
