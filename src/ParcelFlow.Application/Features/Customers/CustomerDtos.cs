namespace ParcelFlow.Application.Features.Customers;

public sealed record CustomerListItemDto(
    Guid Id,
    string Code,
    string Name,
    string? Email,
    string? City,
    string? Country,
    bool IsActive,
    DateTimeOffset CreatedAtUtc,
    int OrderCount);

public sealed record CustomerDetailDto(
    Guid Id,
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
    int OrderCount);
