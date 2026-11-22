using System.Globalization;
using System.Text;
using ParcelFlow.Api.ErrorHandling;
using ParcelFlow.Application.Authorization;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Common.Paging;
using ParcelFlow.Application.Features.Orders;
using ParcelFlow.Domain.Common;

namespace ParcelFlow.Api.Endpoints;

public sealed class OrderEndpoints : IEndpointMapper
{
    public void Map(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/orders").WithTags("Orders");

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
                    new GetOrdersQuery(search, status, sortBy, sortDir, page ?? 1, pageSize ?? 20),
                    cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.OrdersRead);

        group.MapGet("/export.csv", async (
            string? search,
            string? status,
            string? sortBy,
            string? sortDir,
            IMediator mediator,
            HttpContext context,
            CancellationToken cancellationToken) =>
        {
            var result = await mediator.Query(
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
            .RequireAuthorization(Permissions.OrdersRead);

        group.MapGet("/{orderId:guid}", async (
            Guid orderId,
            IMediator mediator,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await mediator.Query(new GetOrderByIdQuery(orderId), cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.OrdersRead);

        group.MapPost("/", async (
            CreateOrderRequest body,
            IMediator mediator,
            HttpContext context,
            CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await mediator.Send(
                    new CreateOrderCommand(
                        body.CustomerId,
                        body.OrderNumber,
                        body.Notes,
                        body.Items ?? Array.Empty<CreateOrderItemDto>()),
                    cancellationToken),
                created => Results.Created($"/api/orders/{created.Id}", created)))
            .RequireAuthorization(Permissions.OrdersCreate);

        var lookups = endpoints.MapGroup("/api/lookups").WithTags("Lookups");

        lookups.MapGet("/customers", async (IMediator mediator, HttpContext context, CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await mediator.Query(new GetCustomerLookupsQuery(), cancellationToken),
                Results.Ok))
            .RequireAuthorization(Permissions.OrdersRead);

        lookups.MapGet("/products", async (IMediator mediator, HttpContext context, CancellationToken cancellationToken) =>
            ProblemDetailsMapper.Respond(
                context,
                await mediator.Query(new GetProductLookupsQuery(), cancellationToken),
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

public sealed record CreateOrderRequest(
    Guid CustomerId,
    string? OrderNumber,
    string? Notes,
    IReadOnlyList<CreateOrderItemDto>? Items);
