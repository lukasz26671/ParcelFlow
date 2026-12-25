using ParcelFlow.Domain.Entities.Orders;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Application.Features.Orders;

public sealed record OrderItemDto(
    OrderItemId Id,
    ProductId ProductId,
    string ProductSku,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    decimal LineTotal,
    DiscountType? DiscountType,
    decimal? DiscountValue,
    decimal DiscountAmount,
    int VatPercent);
