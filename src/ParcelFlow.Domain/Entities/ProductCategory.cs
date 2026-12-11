using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Domain.Entities;

public sealed class ProductCategory
{
    public ProductCategoryId Id { get; set; }
    public required string Code { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }

    public ICollection<Product> Products { get; set; } = new List<Product>();
}
