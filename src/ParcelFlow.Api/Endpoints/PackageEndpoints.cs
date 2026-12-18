using ParcelFlow.Api.Auth;
using ParcelFlow.Api.Configuration;
using ParcelFlow.Api.ErrorHandling;
using ParcelFlow.Application.Authorization;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Features.Packages;
using ParcelFlow.Application.Common.Paging;
using ParcelFlow.Domain.Ids;
using ParcelFlow.Api.Endpoints.Helpers;
using ParcelFlow.Api.Endpoints.Contracts;

namespace ParcelFlow.Api.Endpoints;

public sealed class PackageEndpoints : IEndpointMapper
{
    public void Map(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/packages").WithTags("Packages");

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
                    new GetPackagesQuery(search, status, sortBy, sortDir, page ?? 1, pageSize ?? ListQueryParams.DefaultPageSize),
                    cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.PackagesRead);

        group.MapGet("/{packageId:guid}", async (
            PackageId packageId,
            IQueryDispatcher queries,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await queries.Query(new GetPackageByIdQuery(packageId), cancellationToken),
                Results.Ok))
            .WithName("GetPackageById")
            .RequireAuthorization(Permissions.PackagesRead);

        group.MapGet("/{packageId:guid}/label.pdf", async (
            PackageId packageId,
            IQueryDispatcher queries,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await queries.Query(new GetPackageLabelQuery(packageId), cancellationToken),
                label => Results.File(label.Content, label.ContentType, label.FileName)))
            .RequireAuthorization(Permissions.PackagesLabelPrint);

        group.MapPost("/", async (
            CreatePackageRequest body,
            ICommandDispatcher commands,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await commands.Send(
                    new CreatePackageCommand(
                        body.PackageNumber,
                        body.OrderId,
                        body.PackageTypeId,
                        body.PackingStationId,
                        body.PackedByEmployeeId,
                        body.WeightKg,
                        body.Items ?? Array.Empty<CreatePackageItemDto>()),
                    cancellationToken),
                created => Results.Created(ApiLocations.V1($"packages/{created.Id}"), created)))
            .RequireAuthorization(Permissions.PackagesPack)
            .RequireRateLimiting(RateLimitPolicyNames.Mutations);

        var lookups = endpoints.MapGroup("/lookups").WithTags("Lookups");

        lookups.MapGet("/package-types", async (
            IQueryDispatcher queries,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await queries.Query(new GetPackageTypeLookupsQuery(), cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.PackagesPack);

        lookups.MapGet("/packing-stations", async (
            IQueryDispatcher queries,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await queries.Query(new GetPackingStationLookupsQuery(), cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.PackagesPack);

        lookups.MapGet("/employees", async (
            IQueryDispatcher queries,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await queries.Query(new GetEmployeeLookupsQuery(), cancellationToken),
                Results.Ok))
            .RequireAnyPermission(Permissions.PackagesPack, Permissions.ShipmentsCreate);
    }
}
