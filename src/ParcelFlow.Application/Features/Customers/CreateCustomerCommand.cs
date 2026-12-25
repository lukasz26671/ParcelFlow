using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Common.Numbering;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Application.Common.Auditing;

namespace ParcelFlow.Application.Features.Customers;

public sealed record CreateCustomerCommand(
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
