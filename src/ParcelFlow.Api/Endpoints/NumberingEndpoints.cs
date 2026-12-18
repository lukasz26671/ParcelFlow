using ParcelFlow.Api.ErrorHandling;
using ParcelFlow.Application.Authorization;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Features.Numbering;

namespace ParcelFlow.Api.Endpoints;

public sealed class NumberingEndpoints : IEndpointMapper
{
    public void Map(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/document-number-series", async (
            IQueryDispatcher queries,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await queries.Query(new GetDocumentNumberSeriesQuery(), cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.SystemRead)
            .WithTags("Numbering");
    }
}
