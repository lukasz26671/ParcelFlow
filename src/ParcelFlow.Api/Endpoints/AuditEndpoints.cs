using ParcelFlow.Api.ErrorHandling;
using ParcelFlow.Application.Authorization;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Features.Audit;

namespace ParcelFlow.Api.Endpoints;

public sealed class AuditEndpoints : IEndpointMapper
{
    public void Map(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/audit", async (
            string? entityType,
            Guid? entityId,
            int? page,
            int? pageSize,
            IMediator mediator,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await mediator.Query(
                    new GetAuditEntriesQuery(entityType, entityId, page ?? 1, pageSize ?? 50),
                    cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.SystemRead)
            .WithTags("Audit");
    }
}
