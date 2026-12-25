using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Common.Paging;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Entities.Orders;

namespace ParcelFlow.Application.Features.Orders;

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
                ["sortBy"] = [$"Klucz sortowania '{query.SortBy}' nie jest dozwolony."],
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
                o.CustomerNameSnapshot.Contains(search) ||
                (o.Notes != null && o.Notes.Contains(search)));
        }

        var withSubtotals = source.Select(order => new
        {
            Order = order,
            ItemsSubtotal = order.Items.Sum(item =>
                item.UnitPrice * item.Quantity -
                (item.DiscountType == DiscountType.FixedAmount
                    ? (item.DiscountValue ?? 0m) < item.UnitPrice * item.Quantity
                        ? item.DiscountValue ?? 0m
                        : item.UnitPrice * item.Quantity
                    : item.DiscountType == DiscountType.Percentage
                        ? Math.Round(item.UnitPrice * item.Quantity * (item.DiscountValue ?? 0m) / 100m, 2)
                        : 0m)),
        });

        var withTotals = withSubtotals.Select(x => new
        {
            x.Order,
            TotalAmount = x.ItemsSubtotal -
                (x.Order.DiscountType == DiscountType.FixedAmount
                    ? (x.Order.DiscountValue ?? 0m) < x.ItemsSubtotal
                        ? x.Order.DiscountValue ?? 0m
                        : x.ItemsSubtotal
                    : x.Order.DiscountType == DiscountType.Percentage
                        ? Math.Round(x.ItemsSubtotal * (x.Order.DiscountValue ?? 0m) / 100m, 2)
                        : 0m),
            ItemCount = x.Order.Items.Count,
        });

        withTotals = (query.SortBy?.ToLowerInvariant()) switch
        {
            "ordernumber" => paging.Descending
                ? withTotals.OrderByDescending(o => o.Order.OrderNumber)
                : withTotals.OrderBy(o => o.Order.OrderNumber),

            "customername" => paging.Descending
                ? withTotals.OrderByDescending(o => o.Order.CustomerNameSnapshot)
                : withTotals.OrderBy(o => o.Order.CustomerNameSnapshot),

            "status" => paging.Descending
                ? withTotals.OrderByDescending(o => o.Order.Status)
                : withTotals.OrderBy(o => o.Order.Status),

            "totalamount" => paging.Descending
                ? withTotals.OrderByDescending(o => o.TotalAmount)
                : withTotals.OrderBy(o => o.TotalAmount),

            _ => paging.Descending
                ? withTotals.OrderByDescending(o => o.Order.OrderedAtUtc)
                : withTotals.OrderBy(o => o.Order.OrderedAtUtc),
        };

        var total = await source.CountAsync(cancellationToken);
        var items = await withTotals
            .Skip((paging.SafePage - 1) * paging.SafePageSize)
            .Take(paging.SafePageSize)
            .Select(o => new OrderListItemDto(
                o.Order.Id,
                o.Order.OrderNumber,
                o.Order.CustomerId,
                o.Order.CustomerNameSnapshot,
                o.Order.OrderedAtUtc,
                o.Order.Status.ToString(),
                o.TotalAmount,
                o.ItemCount))
            .ToListAsync(cancellationToken);

        return new PagedResult<OrderListItemDto>(items, total, paging.SafePage, paging.SafePageSize);
    }
}
