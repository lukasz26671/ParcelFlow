using ParcelFlow.Domain.Ids;
namespace ParcelFlow.Api.Endpoints.Contracts;

public sealed record CreateProductRequest(
    string Sku,
    string Name,
    IReadOnlyList<ProductCategoryId> ProductCategoryIds,
    decimal UnitPrice,
    decimal WeightKg,
    bool IsActive = true);
