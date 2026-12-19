using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Application.Features.Orders;

public sealed record UpdateOrderItemCommand(
    OrderId OrderId,
    OrderItemId OrderItemId,
    int Quantity) : ICommand<OrderDetailDto>;