using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Auditing;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Entities.Orders;

namespace ParcelFlow.Application.Features.Orders;

public sealed class AddOrderItemCommandHandler(
    IParcelFlowDbContext db,
    IAuditWriter audit,
    IOperationsNotifier notifier)
    : ICommandHandler<AddOrderItemCommand, OrderDetailDto>
{
    public async Task<Result<OrderDetailDto>> HandleAsync(
        AddOrderItemCommand command,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var (order, guardError) = await OrderEditGuard.LoadEditableOrderAsync(db, command.OrderId, cancellationToken);
        if (guardError is not null || order is null)
        {
            return guardError!;
        }

        var product = await db.Products.FirstOrDefaultAsync(p => p.Id == command.ProductId, cancellationToken);
        if (product is null)
        {
            return Error.NotFound("Produkt nie został znaleziony.", ErrorCodes.ProductNotFound);
        }

        if (!product.IsActive)
        {
            return Error.BusinessRule(
                $"Produkt '{product.Sku}' jest nieaktywny i nie może być zamawiany.",
                ErrorCodes.ProductInactive);
        }

        if (order.Items.Any(i => i.ProductId == product.Id))
        {
            return Error.Conflict(
                $"Produkt '{product.Sku}' jest już w zamówieniu - zmień jego ilość.",
                ErrorCodes.OrderItemDuplicate);
        }

        db.OrderItems.Add(OrderItem.Create(
            order.Id,
            product,
            command.Quantity,
            discountType: command.DiscountType,
            discountValue: command.DiscountValue));
        await db.SaveChangesAsync(cancellationToken);

        await audit.WriteAsync(
            nameof(Order),
            order.Id.Value,
            nameof(AuditAction.Updated),
            $"Order {order.OrderNumber}: added {product.Sku} x{command.Quantity}",
            cancellationToken);
        await notifier.NotifyChangedAsync(nameof(Order), order.Id.Value, nameof(AuditAction.Updated), cancellationToken);

        return await new GetOrderByIdQueryHandler(db)
            .HandleAsync(new GetOrderByIdQuery(order.Id), cancellationToken);
    }
}