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

        var customerCount = await db.Customers.CountAsync(cancellationToken);
        var activeCustomerCount = await db.Customers.CountAsync(c => c.IsActive, cancellationToken);
        var productCount = await db.Products.CountAsync(cancellationToken);
        var activeProductCount = await db.Products.CountAsync(p => p.IsActive, cancellationToken);
        var orderCount = await db.Orders.CountAsync(cancellationToken);
        var pendingOrderCount = await db.Orders.CountAsync(
            o => o.Status == OrderStatus.Received || o.Status == OrderStatus.Packing,
            cancellationToken);

        var orderValueTotal = await db.OrderItems
            .AsNoTracking()
            .SumAsync(i => i.UnitPrice * i.Quantity, cancellationToken);

        var recentOrders = await db.Orders
            .AsNoTracking()
            .OrderByDescending(o => o.OrderedAtUtc)
            .Take(5)
            .Select(o => new DashboardRecentOrderDto(
                o.Id,
                o.OrderNumber,
                o.Customer.Name,
                o.Status.ToString(),
                o.OrderedAtUtc,
                o.Items.Sum(i => i.UnitPrice * i.Quantity)))
            .ToListAsync(cancellationToken);

        var recentCustomers = await db.Customers
            .AsNoTracking()
            .OrderByDescending(c => c.CreatedAtUtc)
            .Take(5)
            .Select(c => new DashboardRecentCustomerDto(
                c.Id,
                c.Code,
                c.Name,
                c.IsActive,
                c.CreatedAtUtc!.Value))
            .ToListAsync(cancellationToken);

        return new DashboardSummaryDto(
            customerCount,
            activeCustomerCount,
            productCount,
            activeProductCount,
            orderCount,
            pendingOrderCount,
            orderValueTotal,
            recentOrders,
            recentCustomers);
    }
}
