using ParcelFlow.Api.ErrorHandling;
using ParcelFlow.Application.Authorization;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Features.Exceptions;

namespace ParcelFlow.Api.Endpoints;

public sealed class ExceptionCaseEndpoints : IEndpointMapper
{
    public void Map(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/exceptions").WithTags("Exceptions");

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
                    new GetExceptionCasesQuery(search, status, sortBy, sortDir, page ?? 1, pageSize ?? 20),
                    cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.IncidentsRead);

        group.MapGet("/{exceptionCaseId:guid}", async (
            Guid exceptionCaseId,
            IMediator mediator,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await mediator.Query(new GetExceptionCaseByIdQuery(exceptionCaseId), cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.IncidentsRead);

        group.MapPost("/", async (
            CreateExceptionCaseRequest body,
            IMediator mediator,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await mediator.Send(
                    new CreateExceptionCaseCommand(
                        body.CaseNumber,
                        body.PackageId,
                        body.ShipmentId,
                        body.AssignedEmployeeId,
                        body.Reason),
                    cancellationToken),
                created => Results.Created($"/api/exceptions/{created.Id}", created)))
            .RequireAuthorization(Permissions.IncidentsCreate);

        group.MapPost("/{exceptionCaseId:guid}/resolve", async (
            Guid exceptionCaseId,
            IMediator mediator,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await mediator.Send(new ResolveExceptionCaseCommand(exceptionCaseId), cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.IncidentsResolve);

        var lookups = endpoints.MapGroup("/api/lookups").WithTags("Lookups");

        lookups.MapGet("/shipments", async (
            IMediator mediator,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await mediator.Query(new GetShipmentLookupsForExceptionsQuery(), cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.IncidentsCreate);
    }
}

public sealed record CreateExceptionCaseRequest(
    string? CaseNumber,
    Guid? PackageId,
    Guid? ShipmentId,
    Guid? AssignedEmployeeId,
    string Reason);
