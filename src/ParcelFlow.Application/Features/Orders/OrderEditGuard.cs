using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities.Orders;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Application.Features.Orders;

/// <summary>Wspólna reguła: pozycje zamówienia można zmieniać tylko przed rozpoczęciem pakowania.</summary>
internal static class OrderEditGuard
{
    public static async Task<(Order? Order, Error? Error)> LoadEditableOrderAsync(
        IParcelFlowDbContext db,
        OrderId orderId,
        CancellationToken cancellationToken)
    {
        var order = await db.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == orderId, cancellationToken);

        if (order is null)
        {
            return (null, Error.NotFound(
                "Zamówienie nie zostało znalezione.",
                ErrorCodes.OrderNotFound));
        }

        var hasPackages = await db.Packages.AnyAsync(p => p.OrderId == orderId, cancellationToken);
        if (order.Status != OrderStatus.Received || hasPackages)
        {
            return (null, Error.BusinessRule(
                "Pozycje można zmieniać tylko w zamówieniu przyjętym, przed rozpoczęciem pakowania.",
                ErrorCodes.OrderNotEditable));
        }

        return (order, null);
    }
}