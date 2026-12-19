using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Application.Features.Dashboard;

public sealed record DashboardRecentCustomerDto(
    CustomerId Id,
    string Code,
    string Name,
    bool IsActive,
    DateTimeOffset LastOrderAtUtc);
