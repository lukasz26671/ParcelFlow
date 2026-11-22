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
                "Authentication required",
                "Sign in or provide a valid Development demo persona.",
                "unauthorized",
                "auth.unauthorized");
            await Results.Problem(problem).ExecuteAsync(context);
            return;
        }

        if (authorizeResult.Forbidden)
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            var problem = ProblemDetailsMapper.CreateProblem(
                context,
                StatusCodes.Status403Forbidden,
                "Forbidden",
                "You do not have permission to perform this operation.",
                "forbidden",
                "auth.forbidden");
            await Results.Problem(problem).ExecuteAsync(context);
            return;
        }

        await _default.HandleAsync(next, context, policy, authorizeResult);
    }
}
