using ParcelFlow.Api.ErrorHandling;
using ParcelFlow.Application.Authorization;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Features.Dashboard;

namespace ParcelFlow.Api.Endpoints;

public sealed class DashboardEndpoints : IEndpointMapper
{
    public void Map(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/dashboard/summary", async (
            IQueryDispatcher queries,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await queries.Query(new GetDashboardSummaryQuery(), cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.OrdersRead)
            .WithTags("Dashboard");
    }
}
