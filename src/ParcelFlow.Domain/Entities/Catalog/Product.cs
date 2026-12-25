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
    public string? Description { get; private set; }
    public string? Barcode { get; private set; }
    public decimal UnitPrice { get; private set; }
    public Vat Vat { get; private set; }
    public decimal WeightKg { get; private set; }
    public decimal? LengthCm { get; private set; }
    public decimal? WidthCm { get; private set; }
    public decimal? HeightCm { get; private set; }
    public bool IsActive { get; private set; } = true;

    public ICollection<ProductCategoryLink> CategoryLinks { get; private set; } = new List<ProductCategoryLink>();
    public ICollection<OrderItem> OrderItems { get; private set; } = new List<OrderItem>();

    public static Product Create(
        string sku,
        string name,
        IEnumerable<ProductCategoryId> productCategoryIds,
        decimal unitPrice,
        Vat vat,
        decimal weightKg,
        bool isActive = true,
        ProductId? id = null,
        string? description = null,
        string? barcode = null,
        decimal? lengthCm = null,
        decimal? widthCm = null,
        decimal? heightCm = null) =>
        CreateCore(sku, name, productCategoryIds, unitPrice, vat, weightKg, isActive, id ?? ProductId.New(),
            description, barcode, lengthCm, widthCm, heightCm);

    private static Product CreateCore(
        string sku,
        string name,
        IEnumerable<ProductCategoryId> productCategoryIds,
        decimal unitPrice,
        Vat vat,
        decimal weightKg,
        bool isActive,
        ProductId id,
        string? description,
        string? barcode,
        decimal? lengthCm,
        decimal? widthCm,
        decimal? heightCm)
    {
        var product = new Product
        {
            Id = id,
            Sku = sku,
            Name = name,
            Description = NormalizeOptionalText(description),
            Barcode = NormalizeOptionalText(barcode),
            UnitPrice = unitPrice,
            Vat = vat,
            WeightKg = weightKg,
            LengthCm = lengthCm,
            WidthCm = widthCm,
            HeightCm = heightCm,
            IsActive = isActive,
        };
        product.SetCategories(productCategoryIds);
        return product;
    }

    public void UpdateDetails(
        string sku,
        string name,
        decimal unitPrice,
        Vat vat,
        decimal weightKg,
        string? description = null,
        string? barcode = null,
        decimal? lengthCm = null,
        decimal? widthCm = null,
        decimal? heightCm = null)
    {
        Sku = sku;
        Name = name;
        Description = NormalizeOptionalText(description);
        Barcode = NormalizeOptionalText(barcode);
        UnitPrice = unitPrice;
        Vat = vat;
        WeightKg = weightKg;
        LengthCm = lengthCm;
        WidthCm = widthCm;
        HeightCm = heightCm;
    }

    private static string? NormalizeOptionalText(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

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
        UpdateDetails(
            source.Sku,
            source.Name,
            source.UnitPrice,
            source.Vat,
            source.WeightKg,
            source.Description,
            source.Barcode,
            source.LengthCm,
            source.WidthCm,
            source.HeightCm);
        SetActive(source.IsActive);
    }
}
