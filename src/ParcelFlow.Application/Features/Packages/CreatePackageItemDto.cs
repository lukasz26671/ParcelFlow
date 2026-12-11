using ParcelFlow.Domain.Ids;
namespace ParcelFlow.Application.Features.Packages;

public sealed record CreatePackageItemDto(OrderItemId OrderItemId, int Quantity);
