using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities.Auditing;
using ParcelFlow.Domain.Entities.Customers;
using ParcelFlow.Domain.Entities.Packages;
using ParcelFlow.Domain.Fulfillment;

namespace ParcelFlow.Domain.Entities.Orders;

public sealed class Order : AuditableEntity
{
    private Order()
    {
    }

    public OrderId Id { get; private set; }
    public string OrderNumber { get; private set; } = string.Empty;
    public CustomerId CustomerId { get; private set; }
    public OrderStatus Status { get; private set; } = OrderStatus.Received;
    public DateTimeOffset OrderedAtUtc { get; private set; }
    public string? Notes { get; private set; }
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    public Customer Customer { get; private set; } = null!;
    public ICollection<OrderItem> Items { get; private set; } = new List<OrderItem>();
    public ICollection<Package> Packages { get; private set; } = new List<Package>();

    public static Order Create(
        CustomerId customerId,
        string orderNumber,
        DateTimeOffset orderedAtUtc,
        string? notes,
        OrderStatus status = OrderStatus.Received,
        OrderId? id = null) =>
        new()
        {
            Id = id ?? OrderId.New(),
            CustomerId = customerId,
            OrderNumber = orderNumber,
            OrderedAtUtc = orderedAtUtc,
            Notes = notes,
            Status = status,
        };

    public void UpdateNotes(string? notes) => Notes = notes;

    public void Rename(string orderNumber) => OrderNumber = orderNumber;

    public void SetStatus(OrderStatus status) => Status = status;

    public void UpdateFrom(Order source)
    {
        ArgumentNullException.ThrowIfNull(source);
        Rename(source.OrderNumber);
        UpdateNotes(source.Notes);
        SetStatus(source.Status);
    }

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
