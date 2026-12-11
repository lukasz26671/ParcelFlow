using System.Security.Claims;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Authorization;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Api.Auth;

public sealed class HttpCurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    private ClaimsPrincipal? Principal => accessor.HttpContext?.User;

    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated == true;

    public string? UserId => Principal?.FindFirstValue(ClaimTypes.NameIdentifier);

    public string? DisplayName => Principal?.FindFirstValue(ClaimTypes.Name);

    public string? JobTitle => Principal?.FindFirstValue("job_title");

    public string? PersonaKey => Principal?.FindFirstValue("persona_key");

    public EmployeeId? EmployeeId
    {
        get
        {
            var raw = Principal?.FindFirstValue("employee_id");
            return Guid.TryParse(raw, out var id) ? new EmployeeId(id) : null;
        }
    }

    public bool IsImpersonating =>
        string.Equals(Principal?.FindFirstValue("is_impersonating"), "true", StringComparison.OrdinalIgnoreCase);

    public string? ImpersonatorUserId => Principal?.FindFirstValue("impersonator_id");

    public string? ImpersonatorDisplayName => Principal?.FindFirstValue("impersonator_name");

    public string? ImpersonatorPersonaKey => Principal?.FindFirstValue("impersonator_persona_key");

    public IReadOnlyList<string> Roles =>
        Principal?.FindAll(ClaimTypes.Role).Select(c => c.Value).Distinct(StringComparer.Ordinal).ToArray()
        ?? [];

    public IReadOnlySet<string> Permissions =>
        Principal?.FindAll(AuthClaimTypes.Permission).Select(c => c.Value).ToHashSet(StringComparer.Ordinal)
        ?? new HashSet<string>(StringComparer.Ordinal);

    public bool HasPermission(string permission) =>
        !string.IsNullOrWhiteSpace(permission) && Permissions.Contains(permission);
}
