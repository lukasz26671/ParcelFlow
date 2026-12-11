using Microsoft.AspNetCore.Authorization;
using ParcelFlow.Application.Authorization;

namespace ParcelFlow.Api.Auth;

public sealed class AnyPermissionAuthorizationHandler : AuthorizationHandler<AnyPermissionRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        AnyPermissionRequirement requirement)
    {
        if (requirement.Permissions.Any(permission => context.User.HasClaim(AuthClaimTypes.Permission, permission)))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
