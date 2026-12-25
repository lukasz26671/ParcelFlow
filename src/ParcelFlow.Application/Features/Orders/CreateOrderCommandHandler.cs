using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Auditing;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Common.Numbering;
using ParcelFlow.Application.Common.Validation;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Entities.Orders;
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

        if (command.SaleType == SaleType.Invoice && string.IsNullOrWhiteSpace(customer.Nip))
        {
            return Error.BusinessRule(
                "Faktura VAT wymaga NIP klienta. Uzupełnij NIP w kartotece albo wybierz inny sposób sprzedaży.",
                ErrorCodes.OrderInvoiceRequiresNip);
        }

        var recipientPhoneValue = NormalizeOptional(command.RecipientPhone) ?? customer.Phone;
        if (!PhoneNumberNormalizer.TryNormalize(
                recipientPhoneValue,
                NormalizeOptional(command.DeliveryCountry) ?? customer.Country,
                out var recipientPhone))
        {
            return Error.Validation(new Dictionary<string, string[]>
            {
                ["recipientPhone"] = ["Numer telefonu odbiorcy jest nieprawidłowy."],
            });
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

        var now = DateTimeOffset.UtcNow;
        var orderItems = new List<OrderItem>(command.Items.Count);
        var order = Order.Create(
            customer.Id,
            orderNumber,
            now,
            string.IsNullOrWhiteSpace(command.Notes) ? null : command.Notes.Trim(),
            priority: command.Priority,
            requestedDeliveryDate: command.RequestedDeliveryDate,
            recipientName: NormalizeOptional(command.RecipientName) ??
                NormalizeOptional(customer.ContactPerson) ?? customer.Name,
            recipientPhone: recipientPhone,
            deliveryAddressLine1: NormalizeOptional(command.DeliveryAddressLine1) ?? customer.AddressLine1,
            deliveryCity: NormalizeOptional(command.DeliveryCity) ?? customer.City,
            deliveryPostalCode: NormalizeOptional(command.DeliveryPostalCode) ?? customer.PostalCode,
            deliveryCountry: NormalizeOptional(command.DeliveryCountry) ?? customer.Country,
            discountType: command.DiscountType,
            discountValue: command.DiscountValue,
            saleType: command.SaleType);
        order.CaptureCustomerSnapshot(customer);

        foreach (var item in command.Items)
        {
            var product = products[item.ProductId];
            orderItems.Add(OrderItem.Create(
                order.Id,
                product,
                item.Quantity,
                discountType: item.DiscountType,
                discountValue: item.DiscountValue));
        }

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

        var subtotal = orderItems.Sum(oi => oi.NetPrice);
        var orderDiscountAmount = order.CalculateDiscountAmount(subtotal);
        var totals = OrderTotalsCalculator.Calculate(
            orderItems.Select(oi => (oi.NetPrice, oi.VatPercent)),
            orderDiscountAmount,
            order.SaleType);
        return new OrderDetailDto(
            order.Id,
            order.OrderNumber,
            customer.Id,
            order.CustomerNameSnapshot,
            order.CustomerCodeSnapshot,
            order.CustomerEmailSnapshot,
            order.CustomerPhoneSnapshot,
            order.CustomerAddressLine1Snapshot,
            order.CustomerCitySnapshot,
            order.CustomerPostalCodeSnapshot,
            order.CustomerCountrySnapshot,
            order.CustomerNipSnapshot,
            order.CustomerContactPersonSnapshot,
            order.OrderedAtUtc,
            order.Status.ToString(),
            order.Notes,
            subtotal - orderDiscountAmount,
            orderItems.Select(oi =>
            {
                return new OrderItemDto(
                    oi.Id,
                    oi.ProductId,
                    oi.ProductSkuSnapshot,
                    oi.ProductNameSnapshot,
                    oi.Quantity,
                    oi.UnitPrice,
                    oi.NetPrice,
                    oi.DiscountType,
                    oi.DiscountValue,
                    oi.DiscountAmount,
                    oi.VatPercent);
            }).ToArray(),
            Array.Empty<OrderRelatedPackageDto>(),
            order.Priority.ToString(),
            order.RequestedDeliveryDate,
            order.DiscountType,
            order.DiscountValue,
            orderDiscountAmount,
            order.RecipientName,
            order.RecipientPhone,
            order.DeliveryAddressLine1,
            order.DeliveryCity,
            order.DeliveryPostalCode,
            order.DeliveryCountry,
            order.SaleType,
            totals.Vat,
            totals.Gross);
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
