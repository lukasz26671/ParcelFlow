using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Api.Endpoints.Contracts;

public sealed record SessionDto(
    bool IsAuthenticated,
    string? UserId,
    string? DisplayName,
    string? JobTitle,
    string? PersonaKey,
    EmployeeId? EmployeeId,
    IReadOnlyList<string> Roles,
    IReadOnlyList<string> Permissions,
    IReadOnlyList<string> AvailableWorkspaces,
    string? AuthMode,
    bool IsImpersonating,
    string? ImpersonatorUserId,
    string? ImpersonatorDisplayName,
    string? ImpersonatorPersonaKey);
