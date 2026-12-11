using ParcelFlow.Domain.Ids;
namespace ParcelFlow.Application.Features.Packages;

public sealed record PackageItemDto(
    PackageItemId Id,
    OrderItemId OrderItemId,
    string ProductSku,
    string ProductName,
    int Quantity);
