using System.Globalization;
using System.Text;
using ParcelFlow.Api.Configuration;
using ParcelFlow.Api.ErrorHandling;
using ParcelFlow.Application.Authorization;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Common.Paging;
using ParcelFlow.Application.Features.Orders;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Ids;
using ParcelFlow.Api.Endpoints.Helpers;
using ParcelFlow.Api.Endpoints.Contracts;

namespace ParcelFlow.Api.Endpoints;

public sealed class OrderEndpoints : IEndpointMapper
{
    public void Map(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/orders").WithTags("Orders");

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
                    new GetOrdersQuery(search, status, sortBy, sortDir, page ?? 1, pageSize ?? ListQueryParams.DefaultPageSize),
                    cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.OrdersRead);

        group.MapGet("/export.csv", async (
            string? search,
            string? status,
            string? sortBy,
            string? sortDir,
            IQueryDispatcher queries,
            HttpContext context,
            CancellationToken cancellationToken) =>
        {
            var result = await queries.Query(
                new GetOrdersQuery(search, status, sortBy, sortDir, 1, ListQueryParams.MaxPageSize),
                cancellationToken);

            return result switch
            {
                PagedResult<OrderListItemDto> pageResult => Results.File(
                    Encoding.UTF8.GetBytes(BuildOrdersCsv(pageResult.Items)),
                    "text/csv",
                    "orders-export.csv"),
                Error error => ProblemDetailsMapper.Map(context, error),
                _ => Results.Problem(statusCode: 500),
            };
        })
            .RequireAuthorization(Permissions.OrdersRead)
            .RequireRateLimiting(RateLimitPolicyNames.Mutations);

        group.MapGet("/{orderId:guid}", async (
            OrderId orderId,
            IQueryDispatcher queries,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await queries.Query(new GetOrderByIdQuery(orderId), cancellationToken),
                Results.Ok))
            .WithName("GetOrderById")
            .RequireAuthorization(Permissions.OrdersRead);

        group.MapPost("/", async (
            CreateOrderRequest body,
            ICommandDispatcher commands,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await commands.Send(
                    new CreateOrderCommand(
                        body.CustomerId,
                        body.OrderNumber,
                        body.Notes,
                        body.Items ?? Array.Empty<CreateOrderItemDto>(),
                        body.Priority,
                        body.RequestedDeliveryDate,
                        body.RecipientName,
                        body.RecipientPhone,
                        body.DeliveryAddressLine1,
                        body.DeliveryCity,
                        body.DeliveryPostalCode,
                        body.DeliveryCountry,
                        body.DiscountType,
                        body.DiscountValue,
                        body.SaleType),
                    cancellationToken),
                created => Results.Created(ApiLocations.V1($"orders/{created.Id}"), created)))
            .RequireAuthorization(Permissions.OrdersCreate)
            .RequireRateLimiting(RateLimitPolicyNames.Mutations);

        group.MapPut("/{orderId:guid}", async (
            OrderId orderId,
            UpdateOrderRequest body,
            ICommandDispatcher commands,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await commands.Send(
                    new UpdateOrderCommand(
                        orderId,
                        body.Notes,
                        body.Priority,
                        body.RequestedDeliveryDate,
                        body.RecipientName,
                        body.RecipientPhone,
                        body.DeliveryAddressLine1,
                        body.DeliveryCity,
                        body.DeliveryPostalCode,
                        body.DeliveryCountry,
                        body.DiscountType,
                        body.DiscountValue,
                        body.SaleType,
                        body.Items),
                    cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.OrdersCreate)
            .RequireRateLimiting(RateLimitPolicyNames.Mutations);

        group.MapPost("/{orderId:guid}/items", async (
            OrderId orderId,
            AddOrderItemRequest body,
            ICommandDispatcher commands,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await commands.Send(
                    new AddOrderItemCommand(
                        orderId,
                        body.ProductId,
                        body.Quantity,
                        body.DiscountType,
                        body.DiscountValue),
                    cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.OrdersCreate)
            .RequireRateLimiting(RateLimitPolicyNames.Mutations);

        group.MapPut("/{orderId:guid}/items/{itemId:guid}", async (
            OrderId orderId,
            OrderItemId itemId,
            UpdateOrderItemRequest body,
            ICommandDispatcher commands,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await commands.Send(
                    new UpdateOrderItemCommand(orderId, itemId, body.Quantity),
                    cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.OrdersCreate)
            .RequireRateLimiting(RateLimitPolicyNames.Mutations);

        group.MapPost("/{orderId:guid}/items/{itemId:guid}/refresh-price", async (
            OrderId orderId,
            OrderItemId itemId,
            ICommandDispatcher commands,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await commands.Send(
                    new RefreshOrderItemPriceCommand(orderId, itemId),
                    cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.OrdersCreate)
            .RequireRateLimiting(RateLimitPolicyNames.Mutations);

        group.MapDelete("/{orderId:guid}/items/{itemId:guid}", async (
            OrderId orderId,
            OrderItemId itemId,
            ICommandDispatcher commands,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await commands.Send(
                    new RemoveOrderItemCommand(orderId, itemId),
                    cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.OrdersCreate)
            .RequireRateLimiting(RateLimitPolicyNames.Mutations);

        var lookups = endpoints.MapGroup("/lookups").WithTags("Lookups");

        lookups.MapGet("/customers", async (
            IQueryDispatcher queries,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await queries.Query(new GetCustomerLookupsQuery(), cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.OrdersRead);

        lookups.MapGet("/products", async (
            IQueryDispatcher queries,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await queries.Query(new GetProductLookupsQuery(), cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.OrdersRead);
    }

    private static string BuildOrdersCsv(IReadOnlyList<OrderListItemDto> items)
    {
        var sb = new StringBuilder();
        sb.AppendLine("orderNumber,customerName,orderedAtUtc,status,totalAmount,itemCount");
        foreach (var o in items)
        {
            sb.Append(CultureInfo.InvariantCulture, $"{Escape(o.OrderNumber)},");
            sb.Append(CultureInfo.InvariantCulture, $"{Escape(o.CustomerName)},");
            sb.Append(CultureInfo.InvariantCulture, $"{o.OrderedAtUtc:O},");
            sb.Append(CultureInfo.InvariantCulture, $"{Escape(o.Status)},");
            sb.Append(CultureInfo.InvariantCulture, $"{o.TotalAmount},");
            sb.AppendLine(CultureInfo.InvariantCulture, $"{o.ItemCount}");
        }

        return sb.ToString();
    }

    private static string Escape(string value) =>
        value.Contains(',') || value.Contains('"')
            ? $"\"{value.Replace("\"", "\"\"")}\""
            : value;
}
