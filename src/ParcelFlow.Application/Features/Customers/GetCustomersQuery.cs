using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Common.Paging;
using ParcelFlow.Domain.Common;

namespace ParcelFlow.Application.Features.Customers;

public sealed record GetCustomersQuery(
    string? Search = null,
    bool? IsActive = null,
    string? SortBy = null,
    string? SortDir = null,
    int Page = 1,
    int PageSize = 20) : IQuery<PagedResult<CustomerListItemDto>>;

public sealed class GetCustomersQueryHandler(IParcelFlowDbContext db)
    : IQueryHandler<GetCustomersQuery, PagedResult<CustomerListItemDto>>
{
    private static readonly HashSet<string> AllowedSorts = new(StringComparer.OrdinalIgnoreCase)
    {
        "code", "name", "city", "createdAtUtc", "orderCount",
    };

    public async Task<Result<PagedResult<CustomerListItemDto>>> HandleAsync(
        GetCustomersQuery query,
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

        var source = db.Customers.AsNoTracking().AsQueryable();
        if (query.IsActive is bool active)
        {
            source = source.Where(c => c.IsActive == active);
        }

        var search = paging.NormalizedSearch;
        if (search.Length > 0)
        {
            source = source.Where(c =>
                c.Code.Contains(search) ||
                c.Name.Contains(search) ||
                (c.City != null && c.City.Contains(search)) ||
                (c.Email != null && c.Email.Contains(search)));
        }

        source = (query.SortBy?.ToLowerInvariant()) switch
        {
            "code" => paging.Descending
                ? source.OrderByDescending(c => c.Code)
                : source.OrderBy(c => c.Code),
            "city" => paging.Descending
                ? source.OrderByDescending(c => c.City)
                : source.OrderBy(c => c.City),
            "createdatutc" => paging.Descending
                ? source.OrderByDescending(c => c.CreatedAtUtc)
                : source.OrderBy(c => c.CreatedAtUtc),
            "ordercount" => paging.Descending
                ? source.OrderByDescending(c => c.Orders.Count)
                : source.OrderBy(c => c.Orders.Count),
            _ => paging.Descending
                ? source.OrderByDescending(c => c.Name)
                : source.OrderBy(c => c.Name),
        };

        var total = await source.CountAsync(cancellationToken);
        var items = await source
            .Skip((paging.SafePage - 1) * paging.SafePageSize)
            .Take(paging.SafePageSize)
            .Select(c => new CustomerListItemDto(
                c.Id,
                c.Code,
                c.Name,
                c.Email,
                c.City,
                c.Country,
                c.IsActive,
                c.CreatedAtUtc,
                c.Orders.Count))
            .ToListAsync(cancellationToken);

        return new PagedResult<CustomerListItemDto>(items, total, paging.SafePage, paging.SafePageSize);
    }
}
