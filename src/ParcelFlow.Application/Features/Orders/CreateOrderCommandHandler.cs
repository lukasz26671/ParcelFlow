using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Auditing;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Common.Numbering;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Application.Features.Orders;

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
                $"Nie znaleziono klienta",
                ErrorCodes.CustomerNotFound);
        }

        if (!customer.IsActive)
        {
            return Error.BusinessRule(
                $"Klient jest nieaktywny i nie może składać zamówień.",
                ErrorCodes.CustomerInactive);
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
                    $"Nie znaleziono produktu",
                    ErrorCodes.ProductNotFound);
            }

            if (!product.IsActive)
            {
                return Error.BusinessRule(
                    $"Produkt '{product.Sku}' jest nieaktywny i nie może być zamawiany.",
                    ErrorCodes.ProductInactive);
            }
        }

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        var orderNumber = string.IsNullOrWhiteSpace(command.OrderNumber)
            ? await numbers.NextOrderNumberAsync(cancellationToken)
            : command.OrderNumber.Trim().ToUpperInvariant();

        if (await db.Orders.AnyAsync(o => o.OrderNumber == orderNumber, cancellationToken))
        {
            await transaction.RollbackAsync(cancellationToken);
            return Error.Conflict(
                $"Numer zamówienia '{orderNumber}' jest już używany.",
                ErrorCodes.OrderNumberConflict);
        }

        var orderId = OrderId.New();
        var now = DateTimeOffset.UtcNow;
        var orderItems = new List<OrderItem>(command.Items.Count);

        foreach (var item in command.Items)
        {
            var product = products[item.ProductId];
            orderItems.Add(new OrderItem
            {
                Id = OrderItemId.New(),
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
            nameof(Order),
            order.Id.Value,
            nameof(AuditAction.Created),
            $"Order {order.OrderNumber} created for {customer.Name}",
            cancellationToken);

        await notifier.NotifyChangedAsync(nameof(Order), order.Id.Value, nameof(AuditAction.Created), cancellationToken);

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
