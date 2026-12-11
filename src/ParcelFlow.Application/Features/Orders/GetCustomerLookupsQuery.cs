using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;

namespace ParcelFlow.Application.Features.Orders;

public sealed record GetCustomerLookupsQuery : IQuery<IReadOnlyList<CustomerLookupDto>>;
