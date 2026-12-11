using ParcelFlow.Api.Auth;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Authorization;
using ParcelFlow.Api.Endpoints.Contracts;

namespace ParcelFlow.Api.Endpoints;

public sealed class SessionEndpoints : IEndpointMapper
{
    public void Map(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/session", (ICurrentUser user) =>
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

        endpoints.MapGet("/session/personas", (IHostEnvironment env) =>
            {
                if (!env.IsDevelopment())
                {
                    return Results.NotFound();
                }

                return Results.Ok(Personas.All.Select(p => new PersonaDto(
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
