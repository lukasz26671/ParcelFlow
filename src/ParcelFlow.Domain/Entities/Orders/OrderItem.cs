using System.ComponentModel.DataAnnotations.Schema;
using ParcelFlow.Domain.Entities.Catalog;
using ParcelFlow.Domain.Entities.Packages;

namespace ParcelFlow.Domain.Entities.Orders;

public sealed class OrderItem
{
    private OrderItem()
    {
    }

    public OrderItemId Id { get; private set; }
    public OrderId OrderId { get; private set; }
    public ProductId ProductId { get; private set; }
    public string ProductSkuSnapshot { get; private set; } = string.Empty;
    public string ProductNameSnapshot { get; private set; } = string.Empty;
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    /// <summary>VAT rate captured when the line was added.</summary>
    public int VatPercent { get; private set; }
    public DiscountType? DiscountType { get; private set; }
    public decimal? DiscountValue { get; private set; }

    [NotMapped]
    public decimal Subtotal => Quantity * UnitPrice;

    [NotMapped]
    public decimal DiscountAmount => DiscountCalculator.CalculateAmount(Subtotal, DiscountType, DiscountValue);

    [NotMapped]
    public decimal NetPrice => Subtotal - DiscountAmount;

    [NotMapped]
    public decimal GrossPrice => decimal.Round(NetPrice * (1m + VatPercent * 0.01m), 2, MidpointRounding.AwayFromZero);

    public Order Order { get; private set; } = null!;
    public Product Product { get; private set; } = null!;
    public ICollection<PackageItem> PackageItems { get; private set; } = new List<PackageItem>();

    public void ChangeQuantity(int quantity) => Quantity = quantity;

    public void RefreshUnitPrice(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);
        if (product.Id != ProductId)
        {
            throw new ArgumentException("Product does not match this order item.", nameof(product));
        }

        UnitPrice = product.UnitPrice;
    }

    public static OrderItem Create(
        OrderId orderId,
        Product product,
        int quantity,
        OrderItemId? id = null,
        DiscountType? discountType = null,
        decimal? discountValue = null)
    {
        ArgumentNullException.ThrowIfNull(product);

        return new OrderItem
        {
            Id = id ?? OrderItemId.New(),
            OrderId = orderId,
            ProductId = product.Id,
            ProductSkuSnapshot = product.Sku,
            ProductNameSnapshot = product.Name,
            Product = product,
            Quantity = quantity,
            UnitPrice = product.UnitPrice,
            VatPercent = product.Vat.Value,
            DiscountType = discountType,
            DiscountValue = discountValue,
        };
    }

    public void SetDiscount(DiscountType? discountType, decimal? discountValue)
    {
        DiscountType = discountType;
        DiscountValue = discountValue;
    }
}
