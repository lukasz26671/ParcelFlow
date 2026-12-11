using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Domain.Entities;

public sealed class OrderItem
{
    public OrderItemId Id { get; set; }
    public OrderId OrderId { get; set; }
    public ProductId ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }

    public Order Order { get; set; } = null!;
    public Product Product { get; set; } = null!;
    public ICollection<PackageItem> PackageItems { get; set; } = new List<PackageItem>();
}
