using ParcelFlow.Api.Auth;
using ParcelFlow.Api.Configuration;
using ParcelFlow.Api.ErrorHandling;
using ParcelFlow.Application.Authorization;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Features.Conveyors;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Ids;
using ParcelFlow.Api.Endpoints.Contracts;
using ParcelFlow.Domain.Entities.Warehouse;

namespace ParcelFlow.Api.Endpoints;

public sealed class ConveyorEndpoints : IEndpointMapper
{
    public void Map(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/conveyors").WithTags("Conveyors");

        group.MapGet("/", async (
            IQueryDispatcher queries,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await queries.Query(new GetConveyorLinesQuery(), cancellationToken),
                Results.Ok))
            .RequireAnyPermission(Permissions.SortationRead, Permissions.SortationAssign);

        group.MapPost("/{conveyorLineId:guid}/status", async (
            ConveyorLineId conveyorLineId,
            SetConveyorStatusRequest body,
            ICommandDispatcher commands,
            HttpContext context,
            CancellationToken cancellationToken) =>
        {
            if (!Enum.TryParse<ConveyorLineStatus>(body.Status, ignoreCase: true, out var status))
            {
                return ProblemDetailsMapper.Map(
                    context,
                    Error.Validation(new Dictionary<string, string[]>
                    {
                        ["status"] = ["Status musi być Offline, Idle, Running lub Faulted."],
                    }));
            }

            return ProblemDetailsMapper.Respond(
                context,
                await commands.Send(
                    new SetConveyorLineStatusCommand(conveyorLineId, status),
                    cancellationToken),
                Results.Ok);
        })
            .RequireAuthorization(Permissions.SortationAssign)
            .RequireRateLimiting(RateLimitPolicyNames.Mutations);

        group.MapPost("/simulate/sort", async (
            AssignPackageSortingRequest body,
            ICommandDispatcher commands,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await commands.Send(
                    new AssignPackageSortingCommand(body.PackageId, body.SortingZoneId),
                    cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.SortationAssign)
            .RequireRateLimiting(RateLimitPolicyNames.Mutations);
    }
}
