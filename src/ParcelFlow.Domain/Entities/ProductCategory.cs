using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Domain.Entities;

public sealed class ProductCategory
{
    private ProductCategory()
    {
    }

    public ProductCategoryId Id { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }

    public ICollection<Product> Products { get; private set; } = new List<Product>();

    public static ProductCategory Create(
        string code,
        string name,
        string? description,
        ProductCategoryId? id = null) =>
        new()
        {
            Id = id ?? ProductCategoryId.New(),
            Code = code,
            Name = name,
            Description = description,
        };

    public void UpdateDetails(string code, string name, string? description)
    {
        Code = code;
        Name = name;
        Description = description;
    }

    public void UpdateFrom(ProductCategory source)
    {
        ArgumentNullException.ThrowIfNull(source);
        UpdateDetails(source.Code, source.Name, source.Description);
    }
}
