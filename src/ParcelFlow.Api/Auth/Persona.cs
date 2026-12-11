using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Api.Auth;

public sealed record Persona(
    string Key,
    string Id,
    string DisplayName,
    string JobTitle,
    EmployeeId? EmployeeId,
    IReadOnlyList<string> Roles);
