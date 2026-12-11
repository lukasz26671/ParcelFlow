using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Application.Features.Dashboard;

public sealed record DashboardRecentOrderDto(
    OrderId Id,
    string OrderNumber,
    string CustomerName,
    string Status,
    DateTimeOffset OrderedAtUtc,
    decimal TotalAmount);
