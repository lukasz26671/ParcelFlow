using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Application.Features.Customers;

public sealed record GetCustomerByIdQuery(CustomerId CustomerId) : IQuery<CustomerDetailDto>;