using ParcelFlow.Domain.Ids;
namespace ParcelFlow.Application.Features.Products;

public sealed record ProductListItemDto(
    ProductId Id,
    string Sku,
    string Name,
    ProductCategoryId ProductCategoryId,
    string CategoryName,
    decimal UnitPrice,
    decimal WeightKg,
    bool IsActive);
