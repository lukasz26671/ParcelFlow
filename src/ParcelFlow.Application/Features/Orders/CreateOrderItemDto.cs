using ParcelFlow.Domain.Entities.Orders;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Application.Features.Orders;

public sealed record CreateOrderItemDto(
    ProductId ProductId,
    int Quantity,
    DiscountType? DiscountType = null,
    decimal? DiscountValue = null);
