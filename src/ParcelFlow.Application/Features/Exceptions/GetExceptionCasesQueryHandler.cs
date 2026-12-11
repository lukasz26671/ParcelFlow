using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Common.Paging;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Entities.Exceptions;

namespace ParcelFlow.Application.Features.Exceptions;

public sealed class GetExceptionCasesQueryHandler(IParcelFlowDbContext db)
    : IQueryHandler<GetExceptionCasesQuery, PagedResult<ExceptionCaseListItemDto>>
{
    private static readonly HashSet<string> AllowedSorts = new(StringComparer.OrdinalIgnoreCase)
    {
        "caseNumber", "status", "openedAtUtc",
    };

    public async Task<Result<PagedResult<ExceptionCaseListItemDto>>> HandleAsync(
        GetExceptionCasesQuery query,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var paging = new ListQueryParams(query.Search, query.SortBy, query.SortDir, query.Page, query.PageSize);
        if (!string.IsNullOrWhiteSpace(query.SortBy) && !AllowedSorts.Contains(query.SortBy))
        {
            return Error.Validation(new Dictionary<string, string[]>
            {
                ["sortBy"] = [$"Klucz sortowania '{query.SortBy}' nie jest dozwolony."],
            });
        }

        var source = db.ExceptionCases.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(query.Status) &&
            Enum.TryParse<ExceptionCaseStatus>(query.Status, ignoreCase: true, out var status))
        {
            source = source.Where(c => c.Status == status);
        }

        var search = paging.NormalizedSearch;
        if (search.Length > 0)
        {
            source = source.Where(c =>
                c.CaseNumber.Contains(search) ||
                c.Reason.Contains(search) ||
                (c.Notes != null && c.Notes.Contains(search)) ||
                (c.ExceptionReasonCode != null && c.ExceptionReasonCode.Code.Contains(search)) ||
                (c.Package != null && c.Package.PackageNumber.Contains(search)) ||
                (c.Shipment != null && c.Shipment.TrackingNumber.Contains(search)));
        }

        source = (query.SortBy?.ToLowerInvariant()) switch
        {
            "casenumber" => paging.Descending
                ? source.OrderByDescending(c => c.CaseNumber)
                : source.OrderBy(c => c.CaseNumber),
            "status" => paging.Descending
                ? source.OrderByDescending(c => c.Status)
                : source.OrderBy(c => c.Status),
            _ => paging.Descending
                ? source.OrderByDescending(c => c.OpenedAtUtc)
                : source.OrderBy(c => c.OpenedAtUtc),
        };

        var total = await source.CountAsync(cancellationToken);
        var items = await source
            .Skip((paging.SafePage - 1) * paging.SafePageSize)
            .Take(paging.SafePageSize)
            .Select(c => new ExceptionCaseListItemDto(
                c.Id,
                c.CaseNumber,
                c.PackageId,
                c.Package != null ? c.Package.PackageNumber : null,
                c.ShipmentId,
                c.Shipment != null ? c.Shipment.TrackingNumber : null,
                c.AssignedEmployeeId,
                c.AssignedEmployee != null
                    ? c.AssignedEmployee.FirstName + " " + c.AssignedEmployee.LastName
                    : null,
                c.Status.ToString(),
                c.ExceptionReasonCodeId,
                c.ExceptionReasonCode != null ? c.ExceptionReasonCode.Code : string.Empty,
                c.Reason,
                c.Notes,
                c.OpenedAtUtc,
                c.ResolvedAtUtc))
            .ToListAsync(cancellationToken);

        return new PagedResult<ExceptionCaseListItemDto>(items, total, paging.SafePage, paging.SafePageSize);
    }
}
