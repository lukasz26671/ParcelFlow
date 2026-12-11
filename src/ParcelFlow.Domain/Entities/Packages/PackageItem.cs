using ParcelFlow.Domain.Entities.Orders;

namespace ParcelFlow.Domain.Entities.Packages;

public sealed class PackageItem
{
    private PackageItem()
    {
    }

    public PackageItemId Id { get; private set; }
    public PackageId PackageId { get; private set; }
    public OrderItemId OrderItemId { get; private set; }
    public int Quantity { get; private set; }

    public Package Package { get; private set; } = null!;
    public OrderItem OrderItem { get; private set; } = null!;

    public static PackageItem Create(
        PackageId packageId,
        OrderItemId orderItemId,
        int quantity,
        PackageItemId? id = null) =>
        new()
        {
            Id = id ?? PackageItemId.New(),
            PackageId = packageId,
            OrderItemId = orderItemId,
            Quantity = quantity,
        };
}
