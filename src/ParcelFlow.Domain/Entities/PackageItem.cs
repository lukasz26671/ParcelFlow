using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Domain.Entities;

public sealed class PackageItem
{
    public PackageItemId Id { get; set; }
    public PackageId PackageId { get; set; }
    public OrderItemId OrderItemId { get; set; }
    public int Quantity { get; set; }

    public Package Package { get; set; } = null!;
    public OrderItem OrderItem { get; set; } = null!;
}
