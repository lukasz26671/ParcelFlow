using Microsoft.AspNetCore.Authorization;
using ParcelFlow.Application.Authorization;

namespace ParcelFlow.Api.Auth;

public sealed class PermissionRequirement(string permission) : IAuthorizationRequirement
{
    public string Permission { get; } = permission;
}
