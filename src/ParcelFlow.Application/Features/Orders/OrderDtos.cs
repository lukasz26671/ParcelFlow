namespace ParcelFlow.Application.Features.Orders;

public sealed record OrderListItemDto(
    Guid Id,
    string OrderNumber,
    Guid CustomerId,
    string CustomerName,
    DateTimeOffset OrderedAtUtc,
    string Status,
    decimal TotalAmount,
    int ItemCount);

public sealed record OrderRelatedPackageDto(
    Guid Id,
    string PackageNumber,
    string Status,
    Guid? ShipmentId,
    string? TrackingNumber,
    Guid? OpenExceptionId,
    string? OpenExceptionNumber);

public sealed record OrderDetailDto(
    Guid Id,
    string OrderNumber,
    Guid CustomerId,
    string CustomerName,
    DateTimeOffset OrderedAtUtc,
    string Status,
    string? Notes,
    decimal TotalAmount,
    IReadOnlyList<OrderItemDto> Items,
    IReadOnlyList<OrderRelatedPackageDto> Packages);

public sealed record OrderItemDto(
    Guid Id,
    Guid ProductId,
    string ProductSku,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    decimal LineTotal);

public sealed record CreateOrderItemDto(Guid ProductId, int Quantity);

public sealed record CustomerLookupDto(Guid Id, string Code, string Name, string? Email);

public sealed record ProductLookupDto(Guid Id, string Sku, string Name, decimal UnitPrice, bool IsActive);
