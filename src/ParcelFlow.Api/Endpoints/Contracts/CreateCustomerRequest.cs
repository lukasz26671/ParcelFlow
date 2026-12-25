namespace ParcelFlow.Api.Endpoints.Contracts;

public sealed record CreateCustomerRequest(
    string? Code,
    string Name,
    string? Email,
    string? Phone,
    string? AddressLine1,
    string? City,
    string? PostalCode,
    string? Country,
    bool IsActive = true,
    string? Nip = null,
    string? ContactPerson = null);
