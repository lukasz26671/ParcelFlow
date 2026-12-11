using Microsoft.AspNetCore.Diagnostics;
using ParcelFlow.Domain.Common;

namespace ParcelFlow.Api.ErrorHandling;

public sealed class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger,
    IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is OperationCanceledException && httpContext.RequestAborted.IsCancellationRequested)
        {
            return true;
        }

        var traceId = System.Diagnostics.Activity.Current?.TraceId.ToString() ?? httpContext.TraceIdentifier;
        logger.LogError(exception, "Unhandled request exception. TraceId: {TraceId}, Method: {Method}, Path: {Path}",
            traceId, httpContext.Request.Method, httpContext.Request.Path);

        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
        var problem = ProblemDetailsMapper.CreateProblem(httpContext,
            StatusCodes.Status500InternalServerError,
            "Wystąpił nieoczekiwany błąd",
            "Serwer nie mógł dokończyć żądania.",
            "unexpected-error",
            ErrorCodes.SystemUnexpected);

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problem
        });
    }
}
