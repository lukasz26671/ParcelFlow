using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Auditing;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Common.Validation;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Entities.Orders;

namespace ParcelFlow.Application.Features.Orders;

public sealed class UpdateOrderCommandHandler(
    IParcelFlowDbContext db,
    IAuditWriter audit,
    IOperationsNotifier notifier) : ICommandHandler<UpdateOrderCommand, OrderDetailDto>
{
    public async Task<Result<OrderDetailDto>> HandleAsync(
        UpdateOrderCommand command,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var order = await db.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == command.OrderId, cancellationToken);
        if (order is null)
        {
            return Error.NotFound("Zamówienie nie zostało znalezione.", ErrorCodes.OrderNotFound);
        }

        var hasPackages = await db.Packages.AnyAsync(p => p.OrderId == order.Id, cancellationToken);
        if (hasPackages || order.Status is OrderStatus.Packed or OrderStatus.Shipped)
        {
            return Error.BusinessRule(
                "Zamówienie można edytować tylko przed jego spakowaniem.",
                ErrorCodes.OrderNotEditable);
        }

        if (command.SaleType == SaleType.Invoice && string.IsNullOrWhiteSpace(order.CustomerNipSnapshot))
        {
            return Error.BusinessRule(
                "Faktura VAT wymaga NIP klienta. Uzupełnij NIP w kartotece albo wybierz inny sposób sprzedaży.",
                ErrorCodes.OrderInvoiceRequiresNip);
        }

        var country = NormalizeOptional(command.DeliveryCountry) ?? order.CustomerCountrySnapshot;
        var phoneValue = NormalizeOptional(command.RecipientPhone) ?? order.CustomerPhoneSnapshot;
        if (!PhoneNumberNormalizer.TryNormalize(phoneValue, country, out var phone))
        {
            return Error.Validation(new Dictionary<string, string[]>
            {
                ["recipientPhone"] = ["Numer telefonu odbiorcy jest nieprawidłowy."],
            });
        }

        if (command.Items is { } requested)
        {
            var existing = order.Items.ToDictionary(i => i.ProductId);
            var itemsChanged = requested.Count != existing.Count || requested.Any(line =>
                !existing.TryGetValue(line.ProductId, out var item) ||
                item.Quantity != line.Quantity ||
                item.DiscountType != line.DiscountType ||
                item.DiscountValue != line.DiscountValue);

            if (itemsChanged && order.Status != OrderStatus.Received)
            {
                return Error.BusinessRule(
                    "Pozycje można zmieniać tylko w zamówieniu przyjętym, przed rozpoczęciem pakowania.",
                    ErrorCodes.OrderNotEditable);
            }

            var newProductIds = requested
                .Select(line => line.ProductId)
                .Where(id => !existing.ContainsKey(id))
                .ToArray();
            var products = await db.Products
                .Where(p => newProductIds.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id, cancellationToken);

            foreach (var line in requested)
            {
                // Lines that stay keep the price and VAT captured when they were added.
                if (existing.TryGetValue(line.ProductId, out var item))
                {
                    item.ChangeQuantity(line.Quantity);
                    item.SetDiscount(line.DiscountType, line.DiscountValue);
                    continue;
                }

                if (!products.TryGetValue(line.ProductId, out var product))
                {
                    return Error.NotFound("Nie znaleziono produktu.", ErrorCodes.ProductNotFound);
                }

                if (!product.IsActive)
                {
                    return Error.BusinessRule(
                        $"Produkt '{product.Sku}' jest nieaktywny i nie może być zamawiany.",
                        ErrorCodes.ProductInactive);
                }

                db.OrderItems.Add(OrderItem.Create(
                    order.Id,
                    product,
                    line.Quantity,
                    discountType: line.DiscountType,
                    discountValue: line.DiscountValue));
            }

            var keptProductIds = requested.Select(line => line.ProductId).ToHashSet();
            db.OrderItems.RemoveRange(existing.Values.Where(i => !keptProductIds.Contains(i.ProductId)));
        }

        order.SetSaleType(command.SaleType);
        order.SetDeliveryPlan(
            command.Priority,
            command.RequestedDeliveryDate,
            NormalizeOptional(command.RecipientName) ?? NormalizeOptional(order.CustomerContactPersonSnapshot) ?? order.CustomerNameSnapshot,
            phone,
            NormalizeOptional(command.DeliveryAddressLine1) ?? order.CustomerAddressLine1Snapshot,
            NormalizeOptional(command.DeliveryCity) ?? order.CustomerCitySnapshot,
            NormalizeOptional(command.DeliveryPostalCode) ?? order.CustomerPostalCodeSnapshot,
            country);
        order.SetDiscount(command.DiscountType, command.DiscountValue);
        order.UpdateNotes(NormalizeOptional(command.Notes));

        await db.SaveChangesAsync(cancellationToken);
        await audit.WriteAsync(nameof(Order), order.Id.Value, nameof(AuditAction.Updated), $"Order {order.OrderNumber} updated", cancellationToken);
        await notifier.NotifyChangedAsync(nameof(Order), order.Id.Value, nameof(AuditAction.Updated), cancellationToken);
        return await new GetOrderByIdQueryHandler(db).HandleAsync(new GetOrderByIdQuery(order.Id), cancellationToken);
    }

    private static string? NormalizeOptional(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
