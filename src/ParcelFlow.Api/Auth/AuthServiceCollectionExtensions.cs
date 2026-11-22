using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Authorization;

namespace ParcelFlow.Api.Auth;

public static class AuthServiceCollectionExtensions
{
    public static IServiceCollection AddParcelFlowAuth(this IServiceCollection services, IHostEnvironment environment)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, HttpCurrentUser>();
        services.AddSingleton<IAuthorizationHandler, PermissionAuthorizationHandler>();
        services.AddSingleton<IAuthorizationHandler, AnyPermissionAuthorizationHandler>();
        services.AddSingleton<IAuthorizationMiddlewareResultHandler, ProblemDetailsAuthorizationMiddlewareResultHandler>();

        services
            .AddAuthentication(DemoAuthenticationDefaults.Scheme)
            .AddScheme<AuthenticationSchemeOptions, DemoAuthenticationHandler>(
                DemoAuthenticationDefaults.Scheme,
                _ => { });

        services.AddAuthorization(options =>
        {
            foreach (var permission in Permissions.All)
            {
                options.AddPolicy(
                    permission,
                    policy =>
                    {
                        policy.AuthenticationSchemes.Add(DemoAuthenticationDefaults.Scheme);
                        policy.AddRequirements(new PermissionRequirement(permission));
                    });
            }
        });

        // Note: no FallbackPolicy — health/smoke stay anonymous; every business route sets RequireAuthorization(permission).
        _ = environment;

        return services;
    }
}
