using ParcelFlow.Api.Configuration;
using ParcelFlow.Api.ErrorHandling;
using ParcelFlow.Application.Authorization;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Features.Exceptions;
using ParcelFlow.Application.Common.Paging;
using ParcelFlow.Domain.Ids;
using ParcelFlow.Api.Endpoints.Helpers;
using ParcelFlow.Api.Endpoints.Contracts;

namespace ParcelFlow.Api.Endpoints;

public sealed class ExceptionCaseEndpoints : IEndpointMapper
{
    public void Map(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/exceptions").WithTags("Exceptions");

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
                    new GetExceptionCasesQuery(search, status, sortBy, sortDir, page ?? 1, pageSize ?? ListQueryParams.DefaultPageSize),
                    cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.IncidentsRead);

        group.MapGet("/{exceptionCaseId:guid}", async (
            ExceptionCaseId exceptionCaseId,
            IQueryDispatcher queries,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await queries.Query(new GetExceptionCaseByIdQuery(exceptionCaseId), cancellationToken),
                Results.Ok))
            .WithName("GetExceptionCaseById")
            .RequireAuthorization(Permissions.IncidentsRead);

        group.MapPost("/", async (
            CreateExceptionCaseRequest body,
            ICommandDispatcher commands,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await commands.Send(
                    new CreateExceptionCaseCommand(
                        body.CaseNumber,
                        body.PackageId,
                        body.ShipmentId,
                        body.AssignedEmployeeId,
                        body.ExceptionReasonCodeId,
                        body.Notes),
                    cancellationToken),
                created => Results.Created(ApiLocations.V1($"exceptions/{created.Id}"), created)))
            .RequireAuthorization(Permissions.IncidentsCreate)
            .RequireRateLimiting(RateLimitPolicyNames.Mutations);

        group.MapPost("/{exceptionCaseId:guid}/resolve", async (
            ExceptionCaseId exceptionCaseId,
            ICommandDispatcher commands,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await commands.Send(new ResolveExceptionCaseCommand(exceptionCaseId), cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.IncidentsResolve)
            .RequireRateLimiting(RateLimitPolicyNames.Mutations);

        var lookups = endpoints.MapGroup("/lookups").WithTags("Lookups");

        lookups.MapGet("/shipments", async (
            IQueryDispatcher queries,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await queries.Query(new GetShipmentLookupsForExceptionsQuery(), cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.IncidentsCreate);

        lookups.MapGet("/exception-reasons", async (
            IQueryDispatcher queries,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await queries.Query(new GetExceptionReasonLookupsQuery(), cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.IncidentsCreate);
    }
}
