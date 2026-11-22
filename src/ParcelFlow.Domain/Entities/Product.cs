namespace ParcelFlow.Domain.Entities;

public sealed class Product
{
    public Guid Id { get; set; }
    public required string Sku { get; set; }
    public required string Name { get; set; }
    public Guid ProductCategoryId { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal WeightKg { get; set; }
    public bool IsActive { get; set; } = true;

    public ProductCategory ProductCategory { get; set; } = null!;
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
