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
