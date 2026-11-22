namespace ParcelFlow.Application.Features.Products;

public sealed record ProductListItemDto(
    Guid Id,
    string Sku,
    string Name,
    Guid ProductCategoryId,
    string CategoryName,
    decimal UnitPrice,
    decimal WeightKg,
    bool IsActive);

public sealed record ProductDetailDto(
    Guid Id,
    string Sku,
    string Name,
    Guid ProductCategoryId,
    string CategoryName,
    decimal UnitPrice,
    decimal WeightKg,
    bool IsActive);

public sealed record ProductCategoryLookupDto(Guid Id, string Code, string Name);
