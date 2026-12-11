using ParcelFlow.Domain.Ids;
namespace ParcelFlow.Application.Features.Orders;

public sealed record OrderDetailDto(
    OrderId Id,
    string OrderNumber,
    CustomerId CustomerId,
    string CustomerName,
    DateTimeOffset OrderedAtUtc,
    string Status,
    string? Notes,
    decimal TotalAmount,
    IReadOnlyList<OrderItemDto> Items,
    IReadOnlyList<OrderRelatedPackageDto> Packages);
