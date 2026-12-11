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
