using ParcelFlow.Api.ErrorHandling;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Features.Smoke;
using ParcelFlow.Domain.Common;

namespace ParcelFlow.Api.Endpoints;

public sealed class DiagnosticsEndpoints : IEndpointMapper
{
    public void Map(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/smoke/{name}", async (
            string name,
            IQueryDispatcher queries,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await queries.Query(new GetPingQuery(name), cancellationToken),
                Results.Ok))
            .AllowAnonymous()
            .DisableRateLimiting()
            .WithTags("Diagnostics");

        endpoints.MapGet("/diagnostics/problems/{kind}", (string kind, HttpContext context, IHostEnvironment env) =>
            {
                if (!env.IsDevelopment())
                {
                    return Results.NotFound();
                }

                return kind switch
                {
                    "not-found" => ProblemDetailsMapper.Map(
                        context,
                        Error.NotFound("Nie znaleziono żądanego zasobu.")),
                    "conflict" => ProblemDetailsMapper.Map(
                        context,
                        Error.Conflict("Żądanie konfliktuje z bieżącym stanem.")),
                    "validation" => ProblemDetailsMapper.Map(
                        context,
                        Error.Validation(new Dictionary<string, string[]>
                        {
                            ["name"] = ["Nazwa jest wymagana."],
                        })),
                    "exception" => throw new InvalidOperationException(
                        "Do not expose this internal diagnostic message."),
                    _ => Results.NotFound(),
                };
            })
            .AllowAnonymous()
            .DisableRateLimiting()
            .WithTags("Diagnostics");
    }
}
