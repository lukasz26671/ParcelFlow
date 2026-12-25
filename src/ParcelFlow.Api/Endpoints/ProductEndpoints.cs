using ParcelFlow.Api.Configuration;
using ParcelFlow.Api.ErrorHandling;
using ParcelFlow.Application.Authorization;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Features.Products;
using ParcelFlow.Domain.Ids;
using ParcelFlow.Application.Common.Paging;
using ParcelFlow.Api.Endpoints.Helpers;
using ParcelFlow.Api.Endpoints.Contracts;

namespace ParcelFlow.Api.Endpoints;

public sealed class ProductEndpoints : IEndpointMapper
{
    public void Map(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/products").WithTags("Products");

        group.MapGet("/", async (
            string? search,
            bool? isActive,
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
                    new GetProductsQuery(search, isActive, sortBy, sortDir, page ?? 1, pageSize ?? ListQueryParams.DefaultPageSize),
                    cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.OrdersRead);

        group.MapPost("/", async (
            CreateProductRequest body,
            ICommandDispatcher commands,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await commands.Send(
                    new CreateProductCommand(
                        body.Sku,
                        body.Name,
                        body.ProductCategoryIds,
                        body.UnitPrice,
                        body.Vat,
                        body.WeightKg,
                        body.IsActive,
                        body.Description,
                        body.Barcode,
                        body.LengthCm,
                        body.WidthCm,
                        body.HeightCm),
                    cancellationToken),
                created => Results.Created(ApiLocations.V1($"products/{created.Id}"), created)))
            .RequireAuthorization(Permissions.OrdersCreate)
            .RequireRateLimiting(RateLimitPolicyNames.Mutations);

        group.MapPut("/{productId:guid}", async (
            ProductId productId,
            UpdateProductRequest body,
            ICommandDispatcher commands,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await commands.Send(
                    new UpdateProductCommand(
                        productId,
                        body.Sku,
                        body.Name,
                        body.ProductCategoryIds,
                        body.UnitPrice,
                        body.Vat,
                        body.WeightKg,
                        body.IsActive,
                        body.Description,
                        body.Barcode,
                        body.LengthCm,
                        body.WidthCm,
                        body.HeightCm),
                    cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.OrdersCreate)
            .RequireRateLimiting(RateLimitPolicyNames.Mutations);

        var categories = endpoints.MapGroup("/product-categories").WithTags("ProductCategories");

        categories.MapPost("/", async (
            CreateProductCategoryRequest body,
            ICommandDispatcher commands,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await commands.Send(
                    new CreateProductCategoryCommand(body.Code, body.Name, body.Description),
                    cancellationToken),
                created => Results.Created(ApiLocations.V1($"product-categories/{created.Id}"), created)))
            .RequireAuthorization(Permissions.OrdersCreate)
            .RequireRateLimiting(RateLimitPolicyNames.Mutations);

        var lookups = endpoints.MapGroup("/lookups").WithTags("Lookups");

        lookups.MapGet("/product-categories", async (
            IQueryDispatcher queries,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await queries.Query(new GetProductCategoryLookupsQuery(), cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.OrdersCreate);
    }
}
