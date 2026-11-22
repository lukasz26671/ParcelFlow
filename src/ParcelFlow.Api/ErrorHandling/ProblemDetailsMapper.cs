using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ParcelFlow.Domain.Common;

namespace ParcelFlow.Api.ErrorHandling;

public static class ProblemDetailsMapper
{
    public static IResult Respond<TValue>(HttpContext context, Result<TValue> result, Func<TValue, IResult> onSuccess) =>
        result switch
        {
            TValue value => onSuccess(value),
            Error error => Map(context, error),
            _ => throw new UnreachableException("The Result union contained an unknown case.")
        };

    public static IResult Map(HttpContext context, Error error)
    {
        var (status, title, slug) = error.ErrorCode switch
        {
            ErrorCode.Validation => (StatusCodes.Status422UnprocessableEntity, "Request validation failed", "validation-failed"),
            ErrorCode.NotFound => (StatusCodes.Status404NotFound, "Resource not found", "not-found"),
            ErrorCode.Conflict => (StatusCodes.Status409Conflict, "Request conflicts with current state", "conflict"),
            ErrorCode.BusinessRule => (StatusCodes.Status422UnprocessableEntity, "Business rule failed", "business-rule-failed"),
            ErrorCode.Unauthorized => (StatusCodes.Status401Unauthorized, "Authentication required", "unauthorized"),
            ErrorCode.Forbidden => (StatusCodes.Status403Forbidden, "Forbidden", "forbidden"),
            _ => throw new UnreachableException($"Unsupported error kind: {error.ErrorCode}.")
        };

        var problem = CreateProblem(context, status, title, error.Description, slug, error.Code);
        if (error.ValidationErrors is { Count: > 0 })
        {
            problem.Extensions["errors"] = error.ValidationErrors;
        }

        return Results.Problem(problem);
    }

    public static ProblemDetails CreateProblem(HttpContext context, int status, string title, string detail, string slug, string code)
    {
        var traceId = Activity.Current?.TraceId.ToString();
        if (string.IsNullOrWhiteSpace(traceId))
        {
            traceId = context.TraceIdentifier;
        }

        var problem = new ProblemDetails
        {
            Type = $"urn:parcelflow:problem:{slug}",
            Title = title,
            Status = status,
            Detail = detail,
            Instance = context.Request.Path
        };
        problem.Extensions["code"] = code;
        problem.Extensions["traceId"] = traceId;
        return problem;
    }
}
