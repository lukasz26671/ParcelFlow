namespace ParcelFlow.Domain.Entities;

public sealed class SortingZone
{
    public Guid Id { get; set; }
    public required string Code { get; set; }
    public required string Name { get; set; }
    public Guid ConveyorLineId { get; set; }
    public int SortOrder { get; set; }

    public ConveyorLine ConveyorLine { get; set; } = null!;
    public ICollection<Shipment> Shipments { get; set; } = new List<Shipment>();
}
