using ParcelFlow.Domain.Ids;
namespace ParcelFlow.Api.Endpoints.Contracts;

public sealed record CreateProductRequest(
    string Sku,
    string Name,
    ProductCategoryId ProductCategoryId,
    decimal UnitPrice,
    decimal WeightKg,
    bool IsActive = true);
