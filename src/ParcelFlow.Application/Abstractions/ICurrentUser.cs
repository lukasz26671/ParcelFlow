namespace ParcelFlow.Application.Abstractions;

public interface ICurrentUser
{
    bool IsAuthenticated { get; }
    string? UserId { get; }
    string? DisplayName { get; }
    string? JobTitle { get; }
    string? PersonaKey { get; }
    Guid? EmployeeId { get; }
    bool IsImpersonating { get; }
    string? ImpersonatorUserId { get; }
    string? ImpersonatorDisplayName { get; }
    string? ImpersonatorPersonaKey { get; }
    IReadOnlyList<string> Roles { get; }
    IReadOnlySet<string> Permissions { get; }
    bool HasPermission(string permission);
}
