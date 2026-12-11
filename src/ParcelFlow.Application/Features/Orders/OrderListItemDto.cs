using ParcelFlow.Domain.Ids;
namespace ParcelFlow.Application.Features.Orders;

public sealed record OrderListItemDto(
    OrderId Id,
    string OrderNumber,
    CustomerId CustomerId,
    string CustomerName,
    DateTimeOffset OrderedAtUtc,
    string Status,
    decimal TotalAmount,
    int ItemCount);
