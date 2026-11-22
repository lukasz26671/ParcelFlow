using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Common.Paging;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;

namespace ParcelFlow.Application.Features.Orders;

public sealed record GetOrdersQuery(
    string? Search = null,
    string? Status = null,
    string? SortBy = null,
    string? SortDir = null,
    int Page = 1,
    int PageSize = 20) : IQuery<PagedResult<OrderListItemDto>>;

public sealed class GetOrdersQueryHandler(IParcelFlowDbContext db)
    : IQueryHandler<GetOrdersQuery, PagedResult<OrderListItemDto>>
{
    private static readonly HashSet<string> AllowedSorts = new(StringComparer.OrdinalIgnoreCase)
    {
        "orderNumber", "orderedAtUtc", "customerName", "status", "totalAmount",
    };

    public async Task<Result<PagedResult<OrderListItemDto>>> HandleAsync(
        GetOrdersQuery query,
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

        var source = db.Orders.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Status) &&
            Enum.TryParse<OrderStatus>(query.Status, ignoreCase: true, out var status))
        {
            source = source.Where(o => o.Status == status);
        }

        var search = paging.NormalizedSearch;
        if (search.Length > 0)
        {
            source = source.Where(o =>
                o.OrderNumber.Contains(search) ||
                o.Customer.Name.Contains(search) ||
                (o.Notes != null && o.Notes.Contains(search)));
        }

        source = (query.SortBy?.ToLowerInvariant()) switch
        {
            "ordernumber" => paging.Descending
                ? source.OrderByDescending(o => o.OrderNumber)
                : source.OrderBy(o => o.OrderNumber),
            "customername" => paging.Descending
                ? source.OrderByDescending(o => o.Customer.Name)
                : source.OrderBy(o => o.Customer.Name),
            "status" => paging.Descending
                ? source.OrderByDescending(o => o.Status)
                : source.OrderBy(o => o.Status),
            "totalamount" => paging.Descending
                ? source.OrderByDescending(o => o.Items.Sum(i => i.UnitPrice * i.Quantity))
                : source.OrderBy(o => o.Items.Sum(i => i.UnitPrice * i.Quantity)),
            _ => paging.Descending
                ? source.OrderByDescending(o => o.OrderedAtUtc)
                : source.OrderBy(o => o.OrderedAtUtc),
        };

        var total = await source.CountAsync(cancellationToken);
        var items = await source
            .Skip((paging.SafePage - 1) * paging.SafePageSize)
            .Take(paging.SafePageSize)
            .Select(o => new OrderListItemDto(
                o.Id,
                o.OrderNumber,
                o.CustomerId,
                o.Customer.Name,
                o.OrderedAtUtc,
                o.Status.ToString(),
                o.Items.Sum(i => i.UnitPrice * i.Quantity),
                o.Items.Count))
            .ToListAsync(cancellationToken);

        return new PagedResult<OrderListItemDto>(items, total, paging.SafePage, paging.SafePageSize);
    }
}
