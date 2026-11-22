namespace ParcelFlow.Domain.Entities;

public sealed class ConveyorLine
{
    public Guid Id { get; set; }
    public required string Code { get; set; }
    public required string Name { get; set; }
    public ConveyorLineStatus Status { get; set; } = ConveyorLineStatus.Idle;
    public bool IsActive { get; set; } = true;

    public ICollection<SortingZone> SortingZones { get; set; } = new List<SortingZone>();
}
