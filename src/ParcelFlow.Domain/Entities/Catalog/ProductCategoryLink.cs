namespace ParcelFlow.Domain.Entities.Catalog;

public sealed class ProductCategoryLink
{
    private ProductCategoryLink()
    {
    }

    public ProductId ProductId { get; private set; }
    public ProductCategoryId ProductCategoryId { get; private set; }

    public Product Product { get; private set; } = null!;
    public ProductCategory ProductCategory { get; private set; } = null!;

    public static ProductCategoryLink Create(ProductId productId, ProductCategoryId productCategoryId) =>
        new()
        {
            ProductId = productId,
            ProductCategoryId = productCategoryId,
        };
}
