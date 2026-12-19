using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Application.Features.Orders;

public sealed record AddOrderItemCommand(
    OrderId OrderId,
    ProductId ProductId,
    int Quantity) : ICommand<OrderDetailDto>;