using ParcelFlow.Domain.Ids;
namespace ParcelFlow.Application.Features.Products;

public sealed record ProductCategoryLookupDto(ProductCategoryId Id, string Code, string Name);
