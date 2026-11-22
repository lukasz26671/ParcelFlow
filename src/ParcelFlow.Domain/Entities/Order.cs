namespace ParcelFlow.Domain.Entities;

public sealed class Order
{
    public Guid Id { get; set; }
    public required string OrderNumber { get; set; }
    public Guid CustomerId { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Received;
    public DateTimeOffset OrderedAtUtc { get; set; }
    public string? Notes { get; set; }
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    public Customer Customer { get; set; } = null!;
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    public ICollection<Package> Packages { get; set; } = new List<Package>();
}
