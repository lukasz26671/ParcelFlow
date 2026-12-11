using ParcelFlow.Application.Features.Orders;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Api.Endpoints.Contracts;

public sealed record CreateOrderRequest(
    CustomerId CustomerId,
    string? OrderNumber,
    string? Notes,
    IReadOnlyList<CreateOrderItemDto>? Items);
