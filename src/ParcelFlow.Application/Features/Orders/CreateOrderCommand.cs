using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Common.Numbering;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;

namespace ParcelFlow.Application.Features.Orders;

public sealed record CreateOrderCommand(
    Guid CustomerId,
    string? OrderNumber,
    string? Notes,
    IReadOnlyList<CreateOrderItemDto> Items) : ICommand<OrderDetailDto>;

public sealed class CreateOrderCommandHandler(
    IParcelFlowDbContext db,
    IDocumentNumberGenerator numbers,
    IAuditWriter audit,
    IOperationsNotifier notifier) : ICommandHandler<CreateOrderCommand, OrderDetailDto>
{
    public async Task<Result<OrderDetailDto>> HandleAsync(
        CreateOrderCommand command,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var customer = await db.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == command.CustomerId, cancellationToken);

        if (customer is null)
        {
            return Error.NotFound(
                $"Customer '{command.CustomerId}' was not found.",
                "customer.not_found");
        }

        if (!customer.IsActive)
        {
            return Error.BusinessRule(
                $"Customer '{customer.Code}' is inactive and cannot place orders.",
                "customer.inactive");
        }

        var orderNumber = string.IsNullOrWhiteSpace(command.OrderNumber)
            ? await numbers.NextOrderNumberAsync(cancellationToken)
            : command.OrderNumber.Trim().ToUpperInvariant();

        var numberTaken = await db.Orders
            .AnyAsync(o => o.OrderNumber == orderNumber, cancellationToken);

        if (numberTaken)
        {
            return Error.Conflict(
                $"Order number '{orderNumber}' is already in use.",
                "order.number_conflict");
        }

        var productIds = command.Items.Select(i => i.ProductId).Distinct().ToArray();
        var products = await db.Products
            .Where(p => productIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, cancellationToken);

        foreach (var item in command.Items)
        {
            if (!products.TryGetValue(item.ProductId, out var product))
            {
                return Error.NotFound(
                    $"Product '{item.ProductId}' was not found.",
                    "product.not_found");
            }

            if (!product.IsActive)
            {
                return Error.BusinessRule(
                    $"Product '{product.Sku}' is inactive and cannot be ordered.",
                    "product.inactive");
            }
        }

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        var orderId = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;
        var orderItems = new List<OrderItem>(command.Items.Count);

        foreach (var item in command.Items)
        {
            var product = products[item.ProductId];
            orderItems.Add(new OrderItem
            {
                Id = Guid.NewGuid(),
                OrderId = orderId,
                ProductId = product.Id,
                Quantity = item.Quantity,
                UnitPrice = product.UnitPrice,
            });
        }

        var order = new Order
        {
            Id = orderId,
            CustomerId = customer.Id,
            OrderNumber = orderNumber,
            OrderedAtUtc = now,
            Status = OrderStatus.Received,
            Notes = string.IsNullOrWhiteSpace(command.Notes) ? null : command.Notes.Trim(),
        };

        db.Orders.Add(order);
        db.OrderItems.AddRange(orderItems);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        await audit.WriteAsync(
            "Order",
            order.Id,
            "Created",
            $"Order {order.OrderNumber} created for {customer.Name}",
            cancellationToken);
        await notifier.NotifyChangedAsync("Order", order.Id, "Created", cancellationToken);

        var total = orderItems.Sum(oi => oi.UnitPrice * oi.Quantity);
        return new OrderDetailDto(
            order.Id,
            order.OrderNumber,
            customer.Id,
            customer.Name,
            order.OrderedAtUtc,
            order.Status.ToString(),
            order.Notes,
            total,
            orderItems.Select(oi =>
            {
                var product = products[oi.ProductId];
                return new OrderItemDto(
                    oi.Id,
                    product.Id,
                    product.Sku,
                    product.Name,
                    oi.Quantity,
                    oi.UnitPrice,
                    oi.UnitPrice * oi.Quantity);
            }).ToArray(),
            Array.Empty<OrderRelatedPackageDto>());
    }
}
