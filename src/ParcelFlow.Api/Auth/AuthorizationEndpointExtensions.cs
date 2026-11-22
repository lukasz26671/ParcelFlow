using Microsoft.AspNetCore.Builder;

namespace ParcelFlow.Api.Auth;

public static class AuthorizationEndpointExtensions
{
    /** Authorize when the caller has any of the given permission policies. */
    public static RouteHandlerBuilder RequireAnyPermission(
        this RouteHandlerBuilder builder,
        params string[] permissions)
    {
        ArgumentNullException.ThrowIfNull(builder);
        if (permissions.Length == 0)
        {
            throw new ArgumentException("At least one permission is required.", nameof(permissions));
        }

        return builder.RequireAuthorization(policy =>
        {
            policy.AuthenticationSchemes.Add(DemoAuthenticationDefaults.Scheme);
            policy.AddRequirements(new AnyPermissionRequirement(permissions));
        });
    }
}
