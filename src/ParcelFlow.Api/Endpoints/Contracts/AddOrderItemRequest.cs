using ParcelFlow.Domain.Ids;
using ParcelFlow.Domain.Entities.Orders;

namespace ParcelFlow.Api.Endpoints.Contracts;

public sealed record AddOrderItemRequest(
    ProductId ProductId,
    int Quantity,
    DiscountType? DiscountType = null,
    decimal? DiscountValue = null);