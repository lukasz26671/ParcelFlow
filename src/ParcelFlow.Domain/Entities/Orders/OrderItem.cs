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
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }

    public Order Order { get; private set; } = null!;
    public Product Product { get; private set; } = null!;
    public ICollection<PackageItem> PackageItems { get; private set; } = new List<PackageItem>();

    public void ChangeQuantity(int quantity) => Quantity = quantity;

    public static OrderItem Create(
        OrderId orderId,
        ProductId productId,
        int quantity,
        decimal unitPrice,
        OrderItemId? id = null) =>
        new()
        {
            Id = id ?? OrderItemId.New(),
            OrderId = orderId,
            ProductId = productId,
            Quantity = quantity,
            UnitPrice = unitPrice,
        };
}
