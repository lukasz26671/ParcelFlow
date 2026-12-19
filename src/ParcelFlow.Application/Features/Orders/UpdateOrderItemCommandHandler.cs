using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Auditing;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Entities.Orders;

namespace ParcelFlow.Application.Features.Orders;

public sealed class UpdateOrderItemCommandHandler(
    IParcelFlowDbContext db,
    IAuditWriter audit,
    IOperationsNotifier notifier)
    : ICommandHandler<UpdateOrderItemCommand, OrderDetailDto>
{
    public async Task<Result<OrderDetailDto>> HandleAsync(
        UpdateOrderItemCommand command,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var (order, guardError) = await OrderEditGuard.LoadEditableOrderAsync(db, command.OrderId, cancellationToken);
        if (guardError is not null || order is null)
        {
            return guardError!;
        }

        var item = order.Items.FirstOrDefault(i => i.Id == command.OrderItemId);
        if (item is null)
        {
            return Error.NotFound("Pozycja zamówienia nie została znaleziona.", ErrorCodes.OrderItemNotFound);
        }

        item.ChangeQuantity(command.Quantity);
        await db.SaveChangesAsync(cancellationToken);

        await audit.WriteAsync(
            nameof(Order),
            order.Id.Value,
            nameof(AuditAction.Updated),
            $"Order {order.OrderNumber}: item quantity set to {command.Quantity}",
            cancellationToken);
        await notifier.NotifyChangedAsync(nameof(Order), order.Id.Value, nameof(AuditAction.Updated), cancellationToken);

        return await new GetOrderByIdQueryHandler(db)
            .HandleAsync(new GetOrderByIdQuery(order.Id), cancellationToken);
    }
}