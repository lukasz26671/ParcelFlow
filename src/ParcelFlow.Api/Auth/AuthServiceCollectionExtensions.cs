using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection.Extensions;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Authorization;

namespace ParcelFlow.Api.Auth;

public static class AuthServiceCollectionExtensions
{
    public static IServiceCollection AddParcelFlowAuth(this IServiceCollection services, IHostEnvironment environment)
    {
        services.AddHttpContextAccessor();
        services.RemoveAll<ICurrentUser>();
        services.AddScoped<ICurrentUser, HttpCurrentUser>();
        services.AddSingleton<IAuthorizationHandler, PermissionAuthorizationHandler>();
        services.AddSingleton<IAuthorizationHandler, AnyPermissionAuthorizationHandler>();
        services.AddSingleton<IAuthorizationMiddlewareResultHandler, ProblemDetailsAuthorizationMiddlewareResultHandler>();

        services
            .AddAuthentication(AuthenticationDefaults.Scheme)
            .AddScheme<AuthenticationSchemeOptions, AuthenticationHandler>(
                AuthenticationDefaults.Scheme,
                _ => { });

        services.AddAuthorization(options =>
        {
            foreach (var permission in Permissions.All)
            {
                options.AddPolicy(
                    permission,
                    policy =>
                    {
                        policy.AuthenticationSchemes.Add(AuthenticationDefaults.Scheme);
                        policy.AddRequirements(new PermissionRequirement(permission));
                    });
            }
        });

        // no fallback - every route sets require authorization
        _ = environment;

        return services;
    }
}
