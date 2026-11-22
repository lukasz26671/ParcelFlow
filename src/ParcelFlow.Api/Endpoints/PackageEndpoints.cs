using Microsoft.EntityFrameworkCore;
using ParcelFlow.Api.ErrorHandling;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Authorization;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Features.Packages;
using ParcelFlow.Domain.Common;
using ParcelFlow.Infrastructure.Documents;

namespace ParcelFlow.Api.Endpoints;

public sealed class PackageEndpoints : IEndpointMapper
{
    public void Map(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/packages").WithTags("Packages");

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
                    new GetPackagesQuery(search, status, sortBy, sortDir, page ?? 1, pageSize ?? 20),
                    cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.PackagesRead);

        group.MapGet("/{packageId:guid}", async (
            Guid packageId,
            IMediator mediator,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await mediator.Query(new GetPackageByIdQuery(packageId), cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.PackagesRead);

        group.MapGet("/{packageId:guid}/label.pdf", async (
            Guid packageId,
            IParcelFlowDbContext db,
            PackageLabelPdfGenerator pdf,
            HttpContext context,
            CancellationToken cancellationToken) =>
        {
            var package = await db.Packages
                .AsNoTracking()
                .Include(p => p.Order)
                .ThenInclude(o => o.Customer)
                .FirstOrDefaultAsync(p => p.Id == packageId, cancellationToken);

            if (package is null)
            {
                return ProblemDetailsMapper.Map(
                    context,
                    Error.NotFound($"Package '{packageId}' was not found.", "package.not_found"));
            }

            var bytes = pdf.Generate(package, package.Order.OrderNumber, package.Order.Customer.Name);
            return Results.File(bytes, "application/pdf", $"{package.PackageNumber}-label.pdf");
        })
            .RequireAuthorization(Permissions.PackagesLabelPrint);

        group.MapPost("/", async (
            CreatePackageRequest body,
            IMediator mediator,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await mediator.Send(
                    new CreatePackageCommand(
                        body.PackageNumber,
                        body.OrderId,
                        body.PackageTypeId,
                        body.PackingStationId,
                        body.PackedByEmployeeId,
                        body.WeightKg,
                        body.Items ?? Array.Empty<CreatePackageItemDto>()),
                    cancellationToken),
                created => Results.Created($"/api/packages/{created.Id}", created)))
            .RequireAuthorization(Permissions.PackagesPack);

        var lookups = endpoints.MapGroup("/api/lookups").WithTags("Lookups");

        lookups.MapGet("/package-types", async (
            IMediator mediator,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await mediator.Query(new GetPackageTypeLookupsQuery(), cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.PackagesPack);

        lookups.MapGet("/packing-stations", async (
            IMediator mediator,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await mediator.Query(new GetPackingStationLookupsQuery(), cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.PackagesPack);

        lookups.MapGet("/employees", async (
            IMediator mediator,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await mediator.Query(new GetEmployeeLookupsQuery(), cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.PackagesPack);
    }
}

public sealed record CreatePackageRequest(
    string? PackageNumber,
    Guid OrderId,
    Guid PackageTypeId,
    Guid PackingStationId,
    Guid PackedByEmployeeId,
    decimal? WeightKg,
    IReadOnlyList<CreatePackageItemDto>? Items);
