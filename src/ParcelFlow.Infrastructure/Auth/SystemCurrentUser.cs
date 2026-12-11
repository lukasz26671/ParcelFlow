using ParcelFlow.Application.Abstractions;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Infrastructure.Auth;

/// <summary>
/// Fallback actor for seeders, workers, and design-time contexts without HTTP.
/// </summary>
public sealed class SystemCurrentUser : ICurrentUser
{
    public const string UserIdValue = "system";

    public bool IsAuthenticated => false;
    public string? UserId => UserIdValue;
    public string? DisplayName => "System";
    public string? JobTitle => null;
    public string? PersonaKey => null;
    public EmployeeId? EmployeeId => null;
    public bool IsImpersonating => false;
    public string? ImpersonatorUserId => null;
    public string? ImpersonatorDisplayName => null;
    public string? ImpersonatorPersonaKey => null;
    public IReadOnlyList<string> Roles => [];
    public IReadOnlySet<string> Permissions { get; } = new HashSet<string>(StringComparer.Ordinal);

    public bool HasPermission(string permission) => false;
}
