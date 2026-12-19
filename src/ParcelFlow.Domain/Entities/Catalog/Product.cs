using ParcelFlow.Domain.Entities.Auditing;
using ParcelFlow.Domain.Entities.Orders;

namespace ParcelFlow.Domain.Entities.Catalog;

public sealed class Product : AuditableEntity
{
    private Product()
    {
    }

    public ProductId Id { get; private set; }
    public string Sku { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public decimal UnitPrice { get; private set; }
    public decimal WeightKg { get; private set; }
    public bool IsActive { get; private set; } = true;

    public ICollection<ProductCategoryLink> CategoryLinks { get; private set; } = new List<ProductCategoryLink>();
    public ICollection<OrderItem> OrderItems { get; private set; } = new List<OrderItem>();

    public static Product Create(
        string sku,
        string name,
        IEnumerable<ProductCategoryId> productCategoryIds,
        decimal unitPrice,
        decimal weightKg,
        bool isActive = true,
        ProductId? id = null) =>
        CreateCore(sku, name, productCategoryIds, unitPrice, weightKg, isActive, id ?? ProductId.New());

    private static Product CreateCore(
        string sku,
        string name,
        IEnumerable<ProductCategoryId> productCategoryIds,
        decimal unitPrice,
        decimal weightKg,
        bool isActive,
        ProductId id)
    {
        var product = new Product
        {
            Id = id,
            Sku = sku,
            Name = name,
            UnitPrice = unitPrice,
            WeightKg = weightKg,
            IsActive = isActive,
        };
        product.SetCategories(productCategoryIds);
        return product;
    }

    public void UpdateDetails(string sku, string name, decimal unitPrice, decimal weightKg)
    {
        Sku = sku;
        Name = name;
        UnitPrice = unitPrice;
        WeightKg = weightKg;
    }

    public void SetCategories(IEnumerable<ProductCategoryId> productCategoryIds)
    {
        ArgumentNullException.ThrowIfNull(productCategoryIds);
        var wanted = productCategoryIds.Distinct().ToHashSet();
        foreach (var link in CategoryLinks.Where(l => !wanted.Contains(l.ProductCategoryId)).ToList())
        {
            CategoryLinks.Remove(link);
        }

        var existing = CategoryLinks.Select(l => l.ProductCategoryId).ToHashSet();
        foreach (var categoryId in wanted.Where(c => !existing.Contains(c)))
        {
            CategoryLinks.Add(ProductCategoryLink.Create(Id, categoryId));
        }
    }

    public void SetActive(bool isActive) => IsActive = isActive;

    public void UpdateFrom(Product source)
    {
        ArgumentNullException.ThrowIfNull(source);
        UpdateDetails(source.Sku, source.Name, source.UnitPrice, source.WeightKg);
        SetActive(source.IsActive);
    }
}
