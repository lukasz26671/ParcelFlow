using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Entities.Orders;

namespace ParcelFlow.Application.Features.Dashboard;

public sealed class GetDashboardSummaryQueryHandler(IParcelFlowDbContext db)
    : IQueryHandler<GetDashboardSummaryQuery, DashboardSummaryDto>
{
    public async Task<Result<DashboardSummaryDto>> HandleAsync(
        GetDashboardSummaryQuery query,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        // Jeden wiersz, także gdy tabele są puste - od niego liczymy agregaty podzapytaniami.
        var seed =
            (from customer in db.Customers.AsNoTracking() select 1)
            .Concat(from product in db.Products.AsNoTracking() select 1)
            .Concat(from order in db.Orders.AsNoTracking() select 1)
            .Concat(from item in db.OrderItems.AsNoTracking() select 1)
            .Take(1)
            .DefaultIfEmpty();

        var orderSubtotals = db.Orders.AsNoTracking().Select(order => new
        {
            Order = order,
            order.DiscountType,
            order.DiscountValue,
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

        var netOrderTotals = orderSubtotals.Select(order => order.ItemsSubtotal -
            (order.DiscountType == DiscountType.FixedAmount
                ? (order.DiscountValue ?? 0m) < order.ItemsSubtotal
                    ? order.DiscountValue ?? 0m
                    : order.ItemsSubtotal
                : order.DiscountType == DiscountType.Percentage
                    ? Math.Round(order.ItemsSubtotal * (order.DiscountValue ?? 0m) / 100m, 2)
                    : 0m));

        var totals = await (
            from _ in seed
            select new DashboardTotals(
                (from customer in db.Customers select customer).Count(),
                (from customer in db.Customers where customer.IsActive select customer).Count(),
                (from product in db.Products select product).Count(),
                (from product in db.Products where product.IsActive select product).Count(),
                (from order in db.Orders select order).Count(),
                (from order in db.Orders
                 where order.Status == OrderStatus.Received || order.Status == OrderStatus.Packing
                 select order).Count(),
                netOrderTotals.Sum()))
            .SingleAsync(cancellationToken);

        var recentOrders = await (
            from order in orderSubtotals
            orderby order.Order.OrderedAtUtc descending
            select new DashboardRecentOrderDto(
                order.Order.Id,
                order.Order.OrderNumber,
                order.Order.CustomerNameSnapshot,
                order.Order.Status.ToString(),
                order.Order.OrderedAtUtc,
                order.ItemsSubtotal -
                (order.DiscountType == DiscountType.FixedAmount
                    ? (order.DiscountValue ?? 0m) < order.ItemsSubtotal
                        ? order.DiscountValue ?? 0m
                        : order.ItemsSubtotal
                    : order.DiscountType == DiscountType.Percentage
                        ? Math.Round(order.ItemsSubtotal * (order.DiscountValue ?? 0m) / 100m, 2)
                        : 0m)))
            .Take(5)
            .ToListAsync(cancellationToken);

        // orderby musi być przed select do DTO - EF nie tłumaczy sortowania po właściwości rekordu
        var recentCustomers = await (
            from customer in db.Customers.AsNoTracking()
            where customer.Orders.Any()
            orderby customer.Orders.Max(order => order.OrderedAtUtc) descending
            select new DashboardRecentCustomerDto(
                customer.Id,
                customer.Code,
                customer.Name,
                customer.IsActive,
                customer.Orders.Max(order => order.OrderedAtUtc)))
            .Take(5)
            .ToListAsync(cancellationToken);

        return new DashboardSummaryDto(
            totals.CustomerCount,
            totals.ActiveCustomerCount,
            totals.ProductCount,
            totals.ActiveProductCount,
            totals.OrderCount,
            totals.PendingOrderCount,
            totals.OrderValueTotal,
            recentOrders,
            recentCustomers);
    }

    // obiekt pomocniczy
    private sealed record DashboardTotals(
        int CustomerCount,
        int ActiveCustomerCount,
        int ProductCount,
        int ActiveProductCount,
        int OrderCount,
        int PendingOrderCount,
        decimal OrderValueTotal);
}
