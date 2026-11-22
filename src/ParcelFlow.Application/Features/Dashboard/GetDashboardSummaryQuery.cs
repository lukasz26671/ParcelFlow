using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;

namespace ParcelFlow.Application.Features.Dashboard;

public sealed record DashboardSummaryDto(
    int CustomerCount,
    int ActiveCustomerCount,
    int ProductCount,
    int ActiveProductCount,
    int OrderCount,
    int PendingOrderCount,
    decimal OrderValueTotal,
    IReadOnlyList<DashboardRecentOrderDto> RecentOrders,
    IReadOnlyList<DashboardRecentCustomerDto> RecentCustomers);

public sealed record DashboardRecentOrderDto(
    Guid Id,
    string OrderNumber,
    string CustomerName,
    string Status,
    DateTimeOffset OrderedAtUtc,
    decimal TotalAmount);

public sealed record DashboardRecentCustomerDto(
    Guid Id,
    string Code,
    string Name,
    bool IsActive,
    DateTimeOffset CreatedAtUtc);

public sealed record GetDashboardSummaryQuery : IQuery<DashboardSummaryDto>;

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
                c.CreatedAtUtc))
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
