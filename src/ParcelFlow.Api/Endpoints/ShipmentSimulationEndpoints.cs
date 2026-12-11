using ParcelFlow.Api.Configuration;
using ParcelFlow.Api.Endpoints.Contracts;
using ParcelFlow.Api.ErrorHandling;
using ParcelFlow.Application.Authorization;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Features.Shipments;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Entities.Shipments.Simulation;

namespace ParcelFlow.Api.Endpoints;

public sealed class ShipmentSimulationEndpoints : IEndpointMapper
{
    public void Map(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/shipment-simulation").WithTags("ShipmentSimulation");

        group.MapGet("/status", async (
            IQueryDispatcher queries,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await queries.Query(new GetShipmentSimulationStatusQuery(), cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.ShipmentsSimulate);

        group.MapPost("/start", async (
            StartShipmentSimulationRequest body,
            ICommandDispatcher commands,
            HttpContext context,
            CancellationToken cancellationToken) =>
        {
            if (!Enum.TryParse<ShipmentSimulationMode>(body.Mode, ignoreCase: true, out var mode))
            {
                return Results.ValidationProblem(
                    new Dictionary<string, string[]>
                    {
                        ["mode"] = ["Tryb musi być Live albo Historical."],
                    },
                    title: "Walidacja nie powiodła się.",
                    type: "urn:parcelflow:problem:validation",
                    extensions: new Dictionary<string, object?>
                    {
                        ["code"] = "validation.failed",
                    });
            }

            return ProblemDetailsMapper.Respond(
                context,
                await commands.Send(
                    new StartShipmentSimulationCommand(
                        mode,
                        body.RangeFromUtc,
                        body.RangeToUtc,
                        body.Seed,
                        body.SpeedMultiplier ?? 1d,
                        body.MaxShipmentsPerTick ?? 25),
                    cancellationToken),
                Results.Ok);
        })
            .RequireAuthorization(Permissions.ShipmentsSimulate)
            .RequireRateLimiting(RateLimitPolicyNames.Mutations);

        group.MapPost("/pause", async (
            ICommandDispatcher commands,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await commands.Send(new PauseShipmentSimulationCommand(), cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.ShipmentsSimulate)
            .RequireRateLimiting(RateLimitPolicyNames.Mutations);

        group.MapPost("/resume", async (
            ICommandDispatcher commands,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await commands.Send(new ResumeShipmentSimulationCommand(), cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.ShipmentsSimulate)
            .RequireRateLimiting(RateLimitPolicyNames.Mutations);

        group.MapPost("/stop", async (
            ICommandDispatcher commands,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await commands.Send(new StopShipmentSimulationCommand(), cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.ShipmentsSimulate)
            .RequireRateLimiting(RateLimitPolicyNames.Mutations);

        group.MapPost("/tick", async (
            ICommandDispatcher commands,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await commands.Send(new TickShipmentSimulationCommand(), cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.ShipmentsSimulate)
            .RequireRateLimiting(RateLimitPolicyNames.Mutations);
    }
}
