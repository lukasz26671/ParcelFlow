using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Application.Features.Products;

public sealed record UpdateProductCommand(
    ProductId ProductId,
    string Sku,
    string Name,
    IReadOnlyList<ProductCategoryId> ProductCategoryIds,
    decimal UnitPrice,
    decimal WeightKg,
    bool IsActive) : ICommand<ProductDetailDto>;