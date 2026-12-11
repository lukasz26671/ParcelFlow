using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;
using ParcelFlow.Api.ErrorHandling;
using ParcelFlow.Domain.Common;

namespace ParcelFlow.Api.Auth;

/// <summary>Maps auth failures to the shared ProblemDetails contract.</summary>
public sealed class ProblemDetailsAuthorizationMiddlewareResultHandler : IAuthorizationMiddlewareResultHandler
{
    private readonly AuthorizationMiddlewareResultHandler _default = new();

    public async Task HandleAsync(
        RequestDelegate next,
        HttpContext context,
        AuthorizationPolicy policy,
        PolicyAuthorizationResult authorizeResult)
    {
        if (authorizeResult.Challenged)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            var problem = ProblemDetailsMapper.CreateProblem(
                context,
                StatusCodes.Status401Unauthorized,
                "Wymagane uwierzytelnienie",
                "Zaloguj się lub wybierz poprawną personę demo (Development).",
                "unauthorized",
                ErrorCodes.AuthUnauthorized);
            await Results.Problem(problem).ExecuteAsync(context);
            return;
        }

        if (authorizeResult.Forbidden)
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            var problem = ProblemDetailsMapper.CreateProblem(
                context,
                StatusCodes.Status403Forbidden,
                "Brak dostępu",
                "Nie masz uprawnień do wykonania tej operacji.",
                "forbidden",
                ErrorCodes.AuthForbidden);
            await Results.Problem(problem).ExecuteAsync(context);
            return;
        }

        await _default.HandleAsync(next, context, policy, authorizeResult);
    }
}
