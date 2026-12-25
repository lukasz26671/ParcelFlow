using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Application.Features.Customers;

public sealed record UpdateCustomerCommand(
    CustomerId CustomerId,
    string? Code,
    string Name,
    string? Email,
    string? Phone,
    string? AddressLine1,
    string? City,
    string? PostalCode,
    string? Country,
    bool IsActive,
    string? Nip = null,
    string? ContactPerson = null) : ICommand<CustomerDetailDto>;