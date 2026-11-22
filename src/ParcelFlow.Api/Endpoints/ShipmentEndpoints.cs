using ParcelFlow.Api.Auth;
using ParcelFlow.Api.ErrorHandling;
using ParcelFlow.Application.Authorization;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Features.Shipments;

namespace ParcelFlow.Api.Endpoints;

public sealed class ShipmentEndpoints : IEndpointMapper
{
    public void Map(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/shipments").WithTags("Shipments");

        group.MapGet("/", async (
            string? search,
            string? status,
            string? sortBy,
            string? sortDir,
            int? page,
            int? pageSize,
            IMediator mediator,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await mediator.Query(
                    new GetShipmentsQuery(search, status, sortBy, sortDir, page ?? 1, pageSize ?? 20),
                    cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.ShipmentsRead);

        group.MapGet("/{shipmentId:guid}", async (
            Guid shipmentId,
            IMediator mediator,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await mediator.Query(new GetShipmentByIdQuery(shipmentId), cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.ShipmentsRead);

        group.MapPost("/", async (
            CreateShipmentRequest body,
            IMediator mediator,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await mediator.Send(
                    new CreateShipmentCommand(
                        body.TrackingNumber,
                        body.PackageId,
                        body.CarrierId,
                        body.SortingZoneId,
                        body.EmployeeId,
                        body.EventNotes),
                    cancellationToken),
                created => Results.Created($"/api/shipments/{created.Id}", created)))
            .RequireAuthorization(Permissions.ShipmentsCreate);

        var lookups = endpoints.MapGroup("/api/lookups").WithTags("Lookups");

        lookups.MapGet("/carriers", async (
            IMediator mediator,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await mediator.Query(new GetCarrierLookupsQuery(), cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.ShipmentsCreate);

        // Sortownia + wysyłka: sorter needs zones/packages without Shipments.Create.
        lookups.MapGet("/sorting-zones", async (
            IMediator mediator,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await mediator.Query(new GetSortingZoneLookupsQuery(), cancellationToken),
                Results.Ok))
            .RequireAnyPermission(Permissions.SortationRead, Permissions.ShipmentsCreate);

        lookups.MapGet("/packages", async (
            IMediator mediator,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await mediator.Query(new GetPackageLookupsQuery(), cancellationToken),
                Results.Ok))
            .RequireAnyPermission(Permissions.PackagesRead, Permissions.ShipmentsCreate);
    }
}

public sealed record CreateShipmentRequest(
    string? TrackingNumber,
    Guid PackageId,
    Guid CarrierId,
    Guid? SortingZoneId,
    Guid? EmployeeId,
    string? EventNotes);
