using ParcelFlow.Api.ErrorHandling;
using ParcelFlow.Application.Authorization;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Features.Dashboard;

namespace ParcelFlow.Api.Endpoints;

public sealed class DashboardEndpoints : IEndpointMapper
{
    public void Map(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/dashboard/summary", async (
            IMediator mediator,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await mediator.Query(new GetDashboardSummaryQuery(), cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.OrdersRead);
    }
}
