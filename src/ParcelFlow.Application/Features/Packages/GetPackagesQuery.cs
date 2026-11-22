using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Common.Paging;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;

namespace ParcelFlow.Application.Features.Packages;

public sealed record GetPackagesQuery(
    string? Search = null,
    string? Status = null,
    string? SortBy = null,
    string? SortDir = null,
    int Page = 1,
    int PageSize = 20) : IQuery<PagedResult<PackageListItemDto>>;

public sealed class GetPackagesQueryHandler(IParcelFlowDbContext db)
    : IQueryHandler<GetPackagesQuery, PagedResult<PackageListItemDto>>
{
    private static readonly HashSet<string> AllowedSorts = new(StringComparer.OrdinalIgnoreCase)
    {
        "packageNumber", "orderNumber", "status", "packedAtUtc",
    };

    public async Task<Result<PagedResult<PackageListItemDto>>> HandleAsync(
        GetPackagesQuery query,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var paging = new ListQueryParams(query.Search, query.SortBy, query.SortDir, query.Page, query.PageSize);
        if (!string.IsNullOrWhiteSpace(query.SortBy) && !AllowedSorts.Contains(query.SortBy))
        {
            return Error.Validation(new Dictionary<string, string[]>
            {
                ["sortBy"] = [$"Sort key '{query.SortBy}' is not allowed."],
            });
        }

        var source = db.Packages.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(query.Status) &&
            Enum.TryParse<PackageStatus>(query.Status, ignoreCase: true, out var status))
        {
            source = source.Where(p => p.Status == status);
        }

        var search = paging.NormalizedSearch;
        if (search.Length > 0)
        {
            source = source.Where(p =>
                p.PackageNumber.Contains(search) ||
                p.Order.OrderNumber.Contains(search) ||
                p.PackageType.Name.Contains(search));
        }

        source = (query.SortBy?.ToLowerInvariant()) switch
        {
            "packagenumber" => paging.Descending
                ? source.OrderByDescending(p => p.PackageNumber)
                : source.OrderBy(p => p.PackageNumber),
            "ordernumber" => paging.Descending
                ? source.OrderByDescending(p => p.Order.OrderNumber)
                : source.OrderBy(p => p.Order.OrderNumber),
            "status" => paging.Descending
                ? source.OrderByDescending(p => p.Status)
                : source.OrderBy(p => p.Status),
            _ => paging.Descending
                ? source.OrderByDescending(p => p.PackedAtUtc)
                : source.OrderBy(p => p.PackedAtUtc),
        };

        var total = await source.CountAsync(cancellationToken);
        var items = await source
            .Skip((paging.SafePage - 1) * paging.SafePageSize)
            .Take(paging.SafePageSize)
            .Select(p => new PackageListItemDto(
                p.Id,
                p.PackageNumber,
                p.OrderId,
                p.Order.OrderNumber,
                p.PackageType.Name,
                p.PackingStation.Name,
                p.PackedByEmployee.FirstName + " " + p.PackedByEmployee.LastName,
                p.Status.ToString(),
                p.WeightKg,
                p.PackedAtUtc,
                p.Items.Count))
            .ToListAsync(cancellationToken);

        return new PagedResult<PackageListItemDto>(items, total, paging.SafePage, paging.SafePageSize);
    }
}
