using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Domain.Entities;

public sealed class Product
{
    public ProductId Id { get; set; }
    public required string Sku { get; set; }
    public required string Name { get; set; }
    public ProductCategoryId ProductCategoryId { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal WeightKg { get; set; }
    public bool IsActive { get; set; } = true;

    public ProductCategory ProductCategory { get; set; } = null!;
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
