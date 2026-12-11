using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Api.Endpoints.Contracts;

public sealed record PersonaDto(
    string Key,
    string DisplayName,
    string JobTitle,
    EmployeeId? EmployeeId,
    IReadOnlyList<string> Roles,
    IReadOnlyList<string> AvailableWorkspaces);
