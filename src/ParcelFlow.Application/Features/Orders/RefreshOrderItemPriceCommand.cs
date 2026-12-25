using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Application.Features.Orders;

public sealed record RefreshOrderItemPriceCommand(OrderId OrderId, OrderItemId OrderItemId)
    : ICommand<OrderDetailDto>;
