using Microsoft.AspNetCore.Authorization;
using ParcelFlow.Application.Authorization;

namespace ParcelFlow.Api.Auth;

public sealed class AnyPermissionRequirement(params string[] permissions) : IAuthorizationRequirement
{
    public IReadOnlyList<string> Permissions { get; } = permissions;
}
