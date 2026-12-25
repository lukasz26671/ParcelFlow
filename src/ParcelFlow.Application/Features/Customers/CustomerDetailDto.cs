using ParcelFlow.Domain.Ids;
namespace ParcelFlow.Application.Features.Customers;

public sealed record CustomerDetailDto(
    CustomerId Id,
    string Code,
    string Name,
    string? Email,
    string? Phone,
    string? AddressLine1,
    string? City,
    string? PostalCode,
    string? Country,
    bool IsActive,
    DateTimeOffset CreatedAtUtc,
    int OrderCount,
    string? Nip,
    string? ContactPerson);
