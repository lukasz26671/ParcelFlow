using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Entities.Orders;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Application.Features.Orders;

public sealed record AddOrderItemCommand(
    OrderId OrderId,
    ProductId ProductId,
    int Quantity,
    DiscountType? DiscountType = null,
    decimal? DiscountValue = null) : ICommand<OrderDetailDto>;