using ParcelFlow.Domain.Entities.Catalog;

namespace ParcelFlow.Application.Features.Products;

internal static class ProductDetailMapper
{
    public static IReadOnlyList<ProductCategoryDto> ToCategoryDtos(IEnumerable<ProductCategory> categories) =>
        categories
            .OrderBy(c => c.Name, StringComparer.CurrentCulture)
            .Select(c => new ProductCategoryDto(c.Id, c.Name))
            .ToList();
}
