using ParcelFlow.Domain.Entities.Orders;
using ParcelFlow.Domain.Ids;
namespace ParcelFlow.Application.Features.Products;

public sealed record ProductDetailDto(
    ProductId Id,
    string Sku,
    string Name,
    IReadOnlyList<ProductCategoryDto> Categories,
    decimal UnitPrice,
    Vat Vat,
    decimal WeightKg,
    bool IsActive,
    string? Description,
    string? Barcode,
    decimal? LengthCm,
    decimal? WidthCm,
    decimal? HeightCm);
