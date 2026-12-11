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
            ErrorCode.Validation => (StatusCodes.Status422UnprocessableEntity, "Walidacja żądania nie powiodła się", "validation-failed"),
            ErrorCode.NotFound => (StatusCodes.Status404NotFound, "Nie znaleziono zasobu", "not-found"),
            ErrorCode.Conflict => (StatusCodes.Status409Conflict, "Konflikt z bieżącym stanem", "conflict"),
            ErrorCode.BusinessRule => (StatusCodes.Status422UnprocessableEntity, "Naruszenie reguły biznesowej", "business-rule-failed"),
            ErrorCode.Unauthorized => (StatusCodes.Status401Unauthorized, "Wymagane uwierzytelnienie", "unauthorized"),
            ErrorCode.Forbidden => (StatusCodes.Status403Forbidden, "Brak dostępu", "forbidden"),
            _ => (StatusCodes.Status500InternalServerError, "Wystąpił błąd", "error"),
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
