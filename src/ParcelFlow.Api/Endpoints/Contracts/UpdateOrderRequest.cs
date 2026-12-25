using ParcelFlow.Application.Features.Orders;
using ParcelFlow.Domain.Entities.Orders;

namespace ParcelFlow.Api.Endpoints.Contracts;

public sealed record UpdateOrderRequest(
    string? Notes,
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
    SaleType SaleType = SaleType.Receipt,
    IReadOnlyList<CreateOrderItemDto>? Items = null);
