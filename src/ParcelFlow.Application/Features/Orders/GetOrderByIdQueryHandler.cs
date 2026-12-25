using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Entities.Orders;
using ParcelFlow.Domain.Entities.Exceptions;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Application.Features.Orders;

public sealed class GetOrderByIdQueryHandler(IParcelFlowDbContext db)
    : IQueryHandler<GetOrderByIdQuery, OrderDetailDto>
{
    public async Task<Result<OrderDetailDto>> HandleAsync(
        GetOrderByIdQuery query,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var order = await db.Orders
            .AsNoTracking()
            .Include(o => o.Items)
            .Include(o => o.Packages)
                .ThenInclude(p => p.Shipments)
            .Include(o => o.Packages)
                .ThenInclude(p => p.ExceptionCases)
            .FirstOrDefaultAsync(o => o.Id == query.OrderId, cancellationToken);

        if (order is null)
        {
            return Error.NotFound(
                $"Zamówienie '{query.OrderId}' nie zostało znalezione.",
                ErrorCodes.OrderNotFound);
        }

        var subtotal = order.Items.Sum(item => item.NetPrice);
        var orderDiscountAmount = order.CalculateDiscountAmount(subtotal);
        var totals = OrderTotalsCalculator.Calculate(
            order.Items.Select(item => (item.NetPrice, item.VatPercent)),
            orderDiscountAmount,
            order.SaleType);
        var result = new OrderDetailDto(
                order.Id,
                order.OrderNumber,
                order.CustomerId,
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
                order.Items
                    .OrderBy(item => item.ProductSkuSnapshot)
                    .Select(item => new OrderItemDto(
                        item.Id,
                        item.ProductId,
                        item.ProductSkuSnapshot,
                        item.ProductNameSnapshot,
                        item.Quantity,
                        item.UnitPrice,
                        item.NetPrice,
                        item.DiscountType,
                        item.DiscountValue,
                        item.DiscountAmount,
                        item.VatPercent))
                    .ToList(),
                order.Packages
                    .OrderBy(package => package.PackageNumber)
                    .Select(package => new OrderRelatedPackageDto(
                        package.Id,
                        package.PackageNumber,
                        package.Status.ToString(),
                        package.Shipments
                            .OrderByDescending(shipment => shipment.ShippedAtUtc)
                            .Select(shipment => (ShipmentId?)shipment.Id)
                            .FirstOrDefault(),
                        package.Shipments
                            .OrderByDescending(shipment => shipment.ShippedAtUtc)
                            .Select(shipment => shipment.TrackingNumber)
                            .FirstOrDefault(),
                        package.ExceptionCases
                            .Where(exceptionCase =>
                                exceptionCase.Status != ExceptionCaseStatus.Resolved &&
                                exceptionCase.Status != ExceptionCaseStatus.Cancelled)
                            .OrderByDescending(exceptionCase => exceptionCase.OpenedAtUtc)
                            .Select(exceptionCase => (ExceptionCaseId?)exceptionCase.Id)
                            .FirstOrDefault(),
                        package.ExceptionCases
                            .Where(exceptionCase =>
                                exceptionCase.Status != ExceptionCaseStatus.Resolved &&
                                exceptionCase.Status != ExceptionCaseStatus.Cancelled)
                            .OrderByDescending(exceptionCase => exceptionCase.OpenedAtUtc)
                            .Select(exceptionCase => exceptionCase.CaseNumber)
                            .FirstOrDefault()))
                    .ToList(),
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
        return result;
    }
}
