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
                (from item in db.OrderItems select item.UnitPrice * item.Quantity).Sum()))
            .SingleAsync(cancellationToken);

        var recentOrders = await (
            from order in db.Orders.AsNoTracking()
            orderby order.OrderedAtUtc descending
            select new DashboardRecentOrderDto(
                order.Id,
                order.OrderNumber,
                order.Customer.Name,
                order.Status.ToString(),
                order.OrderedAtUtc,
                (from item in order.Items select item.UnitPrice * item.Quantity).Sum()))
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
