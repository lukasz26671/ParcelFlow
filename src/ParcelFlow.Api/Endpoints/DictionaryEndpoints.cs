using ParcelFlow.Api.ErrorHandling;
using ParcelFlow.Application.Authorization;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Features.Dictionaries;

namespace ParcelFlow.Api.Endpoints;

public sealed class DictionaryEndpoints : IEndpointMapper
{
    public void Map(IEndpointRouteBuilder endpoints)
    {
        var lookups = endpoints.MapGroup("/lookups").WithTags("Lookups");

        lookups.MapGet("/dictionary-items", async (
            string? type,
            IQueryDispatcher queries,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await queries.Query(new GetDictionaryItemLookupsQuery(type), cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.SystemRead);
    }
}
