using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace ParcelFlow.Api.Auth;

/// <summary>
/// Development-only demo authentication. Not for production.
/// <list type="bullet">
/// <item><c>X-ParcelFlow-Demo-Persona</c> — real actor (default admin).</item>
/// <item><c>X-ParcelFlow-Impersonate</c> — optional target; honored only if actor has <c>Users.Manage</c>.</item>
/// </list>
/// </summary>
public sealed class DemoAuthenticationHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder,
    IHostEnvironment environment)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!environment.IsDevelopment())
        {
            return Task.FromResult(AuthenticateResult.Fail("Demo authentication is Development-only."));
        }

        // Headers work for REST/negotiate; browsers cannot set headers on WebSockets — SignalR
        // sends access_token query (persona or persona|impersonate) via accessTokenFactory.
        var accessToken = Request.Query[DemoAuthenticationDefaults.SignalRAccessTokenQuery].FirstOrDefault();
        string? personaKey = Request.Headers[DemoAuthenticationDefaults.PersonaHeader].FirstOrDefault();
        string? impersonateKey = Request.Headers[DemoAuthenticationDefaults.ImpersonateHeader].FirstOrDefault();
        if (!string.IsNullOrWhiteSpace(accessToken))
        {
            var parts = accessToken.Split('|', 2, StringSplitOptions.TrimEntries);
            personaKey ??= parts[0];
            if (parts.Length > 1 && string.IsNullOrWhiteSpace(impersonateKey))
            {
                impersonateKey = parts[1];
            }
        }

        if (string.Equals(personaKey, DemoAuthenticationDefaults.AnonymousPersona, StringComparison.OrdinalIgnoreCase))
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        if (!DemoPersonas.TryResolve(personaKey, out var actor))
        {
            return Task.FromResult(AuthenticateResult.Fail($"Unknown demo persona '{personaKey}'."));
        }

        if (string.IsNullOrWhiteSpace(impersonateKey))
        {
            var ticket = new AuthenticationTicket(DemoPersonas.CreatePrincipal(actor), Scheme.Name);
            return Task.FromResult(AuthenticateResult.Success(ticket));
        }

        if (!DemoPersonas.ActorCanImpersonate(actor))
        {
            // Non-admins cannot escalate via impersonation header — ignore and stay as actor.
            Logger.LogWarning(
                "Ignoring impersonation header from persona {Persona} without Users.Manage.",
                actor.Key);
            var ignored = new AuthenticationTicket(DemoPersonas.CreatePrincipal(actor), Scheme.Name);
            return Task.FromResult(AuthenticateResult.Success(ignored));
        }

        if (!DemoPersonas.TryResolve(impersonateKey, out var target))
        {
            return Task.FromResult(AuthenticateResult.Fail($"Unknown impersonation target '{impersonateKey}'."));
        }

        if (string.Equals(target.Key, actor.Key, StringComparison.OrdinalIgnoreCase))
        {
            var self = new AuthenticationTicket(DemoPersonas.CreatePrincipal(actor), Scheme.Name);
            return Task.FromResult(AuthenticateResult.Success(self));
        }

        var impersonating = new AuthenticationTicket(
            DemoPersonas.CreatePrincipal(target, impersonator: actor),
            Scheme.Name);
        return Task.FromResult(AuthenticateResult.Success(impersonating));
    }
}
