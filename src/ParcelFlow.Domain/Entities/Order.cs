using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Fulfillment;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Domain.Entities;

public sealed class Order
{
    public OrderId Id { get; set; }
    public required string OrderNumber { get; set; }
    public CustomerId CustomerId { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Received;
    public DateTimeOffset OrderedAtUtc { get; set; }
    public string? Notes { get; set; }
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    public Customer Customer { get; set; } = null!;
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    public ICollection<Package> Packages { get; set; } = new List<Package>();

    public Result<Order> ApplyPackingProgress(IReadOnlyDictionary<OrderItemId, int> packedByLine)
    {
        ArgumentNullException.ThrowIfNull(packedByLine);

        if (!FulfillmentRules.CanPackOrder(Status))
        {
            return Error.BusinessRule(
                FulfillmentRules.PackOrderBlockedReason(Status),
                ErrorCodes.OrderPackNotAllowed);
        }

        if (Status == OrderStatus.Received)
        {
            Status = OrderStatus.Packing;
        }

        var fullyPacked = Items.Count > 0 && Items.All(item =>
            packedByLine.TryGetValue(item.Id, out var packed) && packed >= item.Quantity);

        if (fullyPacked)
        {
            Status = OrderStatus.Packed;
        }

        return this;
    }

    public void MarkShippedIfComplete(bool allPackagesShipped)
    {
        if (allPackagesShipped)
        {
            Status = OrderStatus.Shipped;
        }
    }
}
