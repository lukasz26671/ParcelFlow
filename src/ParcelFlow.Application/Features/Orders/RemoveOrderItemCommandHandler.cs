using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Auditing;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Entities.Orders;

namespace ParcelFlow.Application.Features.Orders;

public sealed class RemoveOrderItemCommandHandler(
    IParcelFlowDbContext db,
    IAuditWriter audit,
    IOperationsNotifier notifier)
    : ICommandHandler<RemoveOrderItemCommand, OrderDetailDto>
{
    public async Task<Result<OrderDetailDto>> HandleAsync(
        RemoveOrderItemCommand command,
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

        if (order.Items.Count == 1)
        {
            return Error.BusinessRule(
                "Zamówienie musi zawierać co najmniej jedną pozycję.",
                ErrorCodes.OrderNotEditable);
        }

        db.OrderItems.Remove(item);
        await db.SaveChangesAsync(cancellationToken);

        await audit.WriteAsync(
            nameof(Order),
            order.Id.Value,
            nameof(AuditAction.Updated),
            $"Order {order.OrderNumber}: item removed",
            cancellationToken);
        await notifier.NotifyChangedAsync(nameof(Order), order.Id.Value, nameof(AuditAction.Updated), cancellationToken);

        return await new GetOrderByIdQueryHandler(db)
            .HandleAsync(new GetOrderByIdQuery(order.Id), cancellationToken);
    }
}