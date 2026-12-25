using ParcelFlow.Domain.Entities.Orders;
using ParcelFlow.Domain.Ids;
using ParcelFlow.Application.Common.Cqrs;

namespace ParcelFlow.Application.Features.Orders;

public sealed record UpdateOrderCommand(
    OrderId OrderId,
    string? Notes,
    OrderPriority Priority,
    DateOnly? RequestedDeliveryDate,
    string? RecipientName,
    string? RecipientPhone,
    string? DeliveryAddressLine1,
    string? DeliveryCity,
    string? DeliveryPostalCode,
    string? DeliveryCountry,
    DiscountType? DiscountType,
    decimal? DiscountValue,
    SaleType SaleType,
    IReadOnlyList<CreateOrderItemDto>? Items = null) : ICommand<OrderDetailDto>;
