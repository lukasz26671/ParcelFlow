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
    public ProductCategoryId ProductCategoryId { get; private set; }
    public decimal UnitPrice { get; private set; }
    public decimal WeightKg { get; private set; }
    public bool IsActive { get; private set; } = true;

    public ProductCategory ProductCategory { get; private set; } = null!;
    public ICollection<OrderItem> OrderItems { get; private set; } = new List<OrderItem>();

    public static Product Create(
        string sku,
        string name,
        ProductCategoryId productCategoryId,
        decimal unitPrice,
        decimal weightKg,
        bool isActive = true,
        ProductId? id = null) =>
        new()
        {
            Id = id ?? ProductId.New(),
            Sku = sku,
            Name = name,
            ProductCategoryId = productCategoryId,
            UnitPrice = unitPrice,
            WeightKg = weightKg,
            IsActive = isActive,
        };

    public void UpdateDetails(string sku, string name, decimal unitPrice, decimal weightKg)
    {
        Sku = sku;
        Name = name;
        UnitPrice = unitPrice;
        WeightKg = weightKg;
    }

    public void SetActive(bool isActive) => IsActive = isActive;

    public void UpdateFrom(Product source)
    {
        ArgumentNullException.ThrowIfNull(source);
        UpdateDetails(source.Sku, source.Name, source.UnitPrice, source.WeightKg);
        SetActive(source.IsActive);
    }
}
