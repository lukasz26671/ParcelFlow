using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Entities.Orders;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Application.Features.Products;

public sealed record UpdateProductCommand(
    ProductId ProductId,
    string Sku,
    string Name,
    IReadOnlyList<ProductCategoryId> ProductCategoryIds,
    decimal UnitPrice,
    Vat Vat,
    decimal WeightKg,
    bool IsActive,
    string? Description = null,
    string? Barcode = null,
    decimal? LengthCm = null,
    decimal? WidthCm = null,
    decimal? HeightCm = null) : ICommand<ProductDetailDto>;
