using ParcelFlow.Api.Auth;
using ParcelFlow.Api.Configuration;
using ParcelFlow.Api.ErrorHandling;
using ParcelFlow.Application.Authorization;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Features.Shipments;
using ParcelFlow.Application.Common.Paging;
using ParcelFlow.Domain.Ids;
using ParcelFlow.Api.Endpoints.Helpers;
using ParcelFlow.Api.Endpoints.Contracts;

namespace ParcelFlow.Api.Endpoints;

public sealed class ShipmentEndpoints : IEndpointMapper
{
    public void Map(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/shipments").WithTags("Shipments");

        group.MapGet("/", async (
            string? search,
            string? status,
            string? sortBy,
            string? sortDir,
            int? page,
            int? pageSize,
            IQueryDispatcher queries,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await queries.Query(
                    new GetShipmentsQuery(search, status, sortBy, sortDir, page ?? 1, pageSize ?? ListQueryParams.DefaultPageSize),
                    cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.ShipmentsRead);

        group.MapGet("/{shipmentId:guid}", async (
            ShipmentId shipmentId,
            IQueryDispatcher queries,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await queries.Query(new GetShipmentByIdQuery(shipmentId), cancellationToken),
                Results.Ok))
            .WithName("GetShipmentById")
            .RequireAuthorization(Permissions.ShipmentsRead);

        group.MapPost("/", async (
            CreateShipmentRequest body,
            ICommandDispatcher commands,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await commands.Send(
                    new CreateShipmentCommand(
                        body.TrackingNumber,
                        body.PackageId,
                        body.CarrierId,
                        body.SortingZoneId,
                        body.EmployeeId,
                        body.EventNotes),
                    cancellationToken),
                created => Results.Created(ApiLocations.V1($"shipments/{created.Id}"), created)))
            .RequireAuthorization(Permissions.ShipmentsCreate)
            .RequireRateLimiting(RateLimitPolicyNames.Mutations);

        var lookups = endpoints.MapGroup("/lookups").WithTags("Lookups");

        lookups.MapGet("/carriers", async (
            IQueryDispatcher queries,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await queries.Query(new GetCarrierLookupsQuery(), cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.ShipmentsCreate);

        lookups.MapGet("/sorting-zones", async (
            IQueryDispatcher queries,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await queries.Query(new GetSortingZoneLookupsQuery(), cancellationToken),
                Results.Ok))
            .RequireAnyPermission(Permissions.SortationRead, Permissions.ShipmentsCreate, Permissions.SortationAssign);

        lookups.MapGet("/packages", async (
            IQueryDispatcher queries,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await queries.Query(new GetPackageLookupsQuery(), cancellationToken),
                Results.Ok))
            .RequireAnyPermission(Permissions.PackagesRead, Permissions.ShipmentsCreate, Permissions.SortationAssign);
    }
}
