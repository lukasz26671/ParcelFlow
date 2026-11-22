using ParcelFlow.Api.ErrorHandling;
using ParcelFlow.Application.Authorization;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Features.Conveyors;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;

namespace ParcelFlow.Api.Endpoints;

public sealed class ConveyorEndpoints : IEndpointMapper
{
    public void Map(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/conveyors").WithTags("Conveyors");

        group.MapGet("/", async (IMediator mediator, HttpContext context, CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await mediator.Query(new GetConveyorLinesQuery(), cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.SortationRead);

        group.MapPost("/{conveyorLineId:guid}/status", async (
            Guid conveyorLineId,
            SetConveyorStatusRequest body,
            IMediator mediator,
            HttpContext context,
            CancellationToken cancellationToken) =>
        {
            if (!Enum.TryParse<ConveyorLineStatus>(body.Status, ignoreCase: true, out var status))
            {
                return ProblemDetailsMapper.Map(
                    context,
                    Error.Validation(new Dictionary<string, string[]>
                    {
                        ["status"] = ["Status must be Offline, Idle, Running, or Faulted."],
                    }));
            }

            return ProblemDetailsMapper.Respond(
                context,
                await mediator.Send(
                    new SetConveyorLineStatusCommand(conveyorLineId, status),
                    cancellationToken),
                Results.Ok);
        })
            .RequireAuthorization(Permissions.SortationAssign);

        group.MapPost("/simulate/sort", async (
            AssignPackageSortingRequest body,
            IMediator mediator,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await mediator.Send(
                    new AssignPackageSortingCommand(body.PackageId, body.SortingZoneId),
                    cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.SortationAssign);
    }
}

public sealed record SetConveyorStatusRequest(string Status);

public sealed record AssignPackageSortingRequest(Guid PackageId, Guid SortingZoneId);
