using ParcelFlow.Domain.Ids;
namespace ParcelFlow.Application.Features.Products;

public sealed record ProductDetailDto(
    ProductId Id,
    string Sku,
    string Name,
    IReadOnlyList<ProductCategoryDto> Categories,
    decimal UnitPrice,
    decimal WeightKg,
    bool IsActive);
