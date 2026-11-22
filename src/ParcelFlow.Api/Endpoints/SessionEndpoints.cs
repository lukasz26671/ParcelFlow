using ParcelFlow.Api.Auth;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Authorization;

namespace ParcelFlow.Api.Endpoints;

public sealed class SessionEndpoints : IEndpointMapper
{
    public void Map(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/session", (ICurrentUser user) =>
            {
                if (!user.IsAuthenticated)
                {
                    return Results.Json(EmptySession());
                }

                var permissions = user.Permissions.OrderBy(p => p, StringComparer.Ordinal).ToArray();
                return Results.Ok(new SessionDto(
                    IsAuthenticated: true,
                    UserId: user.UserId,
                    DisplayName: user.DisplayName,
                    JobTitle: user.JobTitle,
                    PersonaKey: user.PersonaKey,
                    EmployeeId: user.EmployeeId,
                    Roles: user.Roles,
                    Permissions: permissions,
                    AvailableWorkspaces: Workspaces.ResolveAvailable(user.Permissions),
                    AuthMode: "development-demo",
                    IsImpersonating: user.IsImpersonating,
                    ImpersonatorUserId: user.ImpersonatorUserId,
                    ImpersonatorDisplayName: user.ImpersonatorDisplayName,
                    ImpersonatorPersonaKey: user.ImpersonatorPersonaKey));
            })
            .WithTags("Session")
            .RequireAuthorization();

        // Demo soft-login catalogue: any authenticated demo user (not just admin).
        // Impersonation stays gated by Users.Manage in DemoAuthenticationHandler.
        endpoints.MapGet("/api/session/demo-personas", (IHostEnvironment env) =>
            {
                if (!env.IsDevelopment())
                {
                    return Results.NotFound();
                }

                return Results.Ok(DemoPersonas.All.Select(p => new DemoPersonaDto(
                    p.Key,
                    p.DisplayName,
                    p.JobTitle,
                    p.EmployeeId,
                    p.Roles,
                    Workspaces.ResolveAvailable(RolePermissionMap.ForRoles(p.Roles)))));
            })
            .WithTags("Session")
            .RequireAuthorization();
    }

    private static SessionDto EmptySession() => new(
        IsAuthenticated: false,
        UserId: null,
        DisplayName: null,
        JobTitle: null,
        PersonaKey: null,
        EmployeeId: null,
        Roles: [],
        Permissions: [],
        AvailableWorkspaces: [],
        AuthMode: null,
        IsImpersonating: false,
        ImpersonatorUserId: null,
        ImpersonatorDisplayName: null,
        ImpersonatorPersonaKey: null);
}

public sealed record SessionDto(
    bool IsAuthenticated,
    string? UserId,
    string? DisplayName,
    string? JobTitle,
    string? PersonaKey,
    Guid? EmployeeId,
    IReadOnlyList<string> Roles,
    IReadOnlyList<string> Permissions,
    IReadOnlyList<string> AvailableWorkspaces,
    string? AuthMode,
    bool IsImpersonating,
    string? ImpersonatorUserId,
    string? ImpersonatorDisplayName,
    string? ImpersonatorPersonaKey);

public sealed record DemoPersonaDto(
    string Key,
    string DisplayName,
    string JobTitle,
    Guid? EmployeeId,
    IReadOnlyList<string> Roles,
    IReadOnlyList<string> AvailableWorkspaces);
