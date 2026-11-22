using ParcelFlow.Api.ErrorHandling;
using ParcelFlow.Application.Authorization;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Features.Products;

namespace ParcelFlow.Api.Endpoints;

public sealed class ProductEndpoints : IEndpointMapper
{
    public void Map(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/products").WithTags("Products");

        group.MapGet("/", async (
            string? search,
            bool? isActive,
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
                    new GetProductsQuery(search, isActive, sortBy, sortDir, page ?? 1, pageSize ?? 20),
                    cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.OrdersRead);

        group.MapPost("/", async (
            CreateProductRequest body,
            IMediator mediator,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await mediator.Send(
                    new CreateProductCommand(
                        body.Sku,
                        body.Name,
                        body.ProductCategoryId,
                        body.UnitPrice,
                        body.WeightKg,
                        body.IsActive),
                    cancellationToken),
                created => Results.Created($"/api/products/{created.Id}", created)))
            .RequireAuthorization(Permissions.OrdersCreate);

        var categories = endpoints.MapGroup("/api/product-categories").WithTags("ProductCategories");

        categories.MapPost("/", async (
            CreateProductCategoryRequest body,
            IMediator mediator,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await mediator.Send(
                    new CreateProductCategoryCommand(body.Code, body.Name, body.Description),
                    cancellationToken),
                created => Results.Created($"/api/product-categories/{created.Id}", created)))
            .RequireAuthorization(Permissions.OrdersCreate);

        var lookups = endpoints.MapGroup("/api/lookups").WithTags("Lookups");

        lookups.MapGet("/product-categories", async (
            IMediator mediator,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await mediator.Query(new GetProductCategoryLookupsQuery(), cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.OrdersCreate);
    }
}

public sealed record CreateProductRequest(
    string Sku,
    string Name,
    Guid ProductCategoryId,
    decimal UnitPrice,
    decimal WeightKg,
    bool IsActive = true);

public sealed record CreateProductCategoryRequest(
    string Code,
    string Name,
    string? Description = null);
