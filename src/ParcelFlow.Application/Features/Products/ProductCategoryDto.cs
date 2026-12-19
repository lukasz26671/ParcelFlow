using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Application.Features.Products;

public sealed record ProductCategoryDto(ProductCategoryId Id, string Name);
