namespace ParcelFlow.Domain.Entities;

public sealed class PackageItem
{
    public Guid Id { get; set; }
    public Guid PackageId { get; set; }
    public Guid OrderItemId { get; set; }
    public int Quantity { get; set; }

    public Package Package { get; set; } = null!;
    public OrderItem OrderItem { get; set; } = null!;
}
