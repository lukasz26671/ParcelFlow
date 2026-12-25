using ParcelFlow.Application.Features.Orders;
using ParcelFlow.Domain.Entities.Orders;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Api.Endpoints.Contracts;

public sealed record CreateOrderRequest(
    CustomerId CustomerId,
    string? OrderNumber,
    string? Notes,
    IReadOnlyList<CreateOrderItemDto>? Items,
    OrderPriority Priority = OrderPriority.Normal,
    DateOnly? RequestedDeliveryDate = null,
    string? RecipientName = null,
    string? RecipientPhone = null,
    string? DeliveryAddressLine1 = null,
    string? DeliveryCity = null,
    string? DeliveryPostalCode = null,
    string? DeliveryCountry = null,
    DiscountType? DiscountType = null,
    decimal? DiscountValue = null,
    SaleType SaleType = SaleType.Receipt);
