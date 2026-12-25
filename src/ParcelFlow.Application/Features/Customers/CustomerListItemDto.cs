using ParcelFlow.Domain.Ids;
namespace ParcelFlow.Application.Features.Customers;

public sealed record CustomerListItemDto(
    CustomerId Id,
    string Code,
    string Name,
    string? Email,
    string? City,
    string? Country,
    bool IsActive,
    DateTimeOffset CreatedAtUtc,
    int OrderCount,
    string? Nip,
    string? ContactPerson);
