using ParcelFlow.Domain.Entities.Auditing;
using ParcelFlow.Domain.Entities.Shipments;

namespace ParcelFlow.Domain.Entities.Warehouse;

public sealed class SortingZone : AuditableEntity
{
    private SortingZone()
    {
    }

    public SortingZoneId Id { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public ConveyorLineId ConveyorLineId { get; private set; }
    public int SortOrder { get; private set; }

    public ConveyorLine ConveyorLine { get; private set; } = null!;
    public ICollection<Shipment> Shipments { get; private set; } = new List<Shipment>();

    public static SortingZone Create(
        string code,
        string name,
        ConveyorLineId conveyorLineId,
        int sortOrder,
        SortingZoneId? id = null) =>
        new()
        {
            Id = id ?? SortingZoneId.New(),
            Code = code,
            Name = name,
            ConveyorLineId = conveyorLineId,
            SortOrder = sortOrder,
        };

    public void UpdateDetails(string code, string name, int sortOrder)
    {
        Code = code;
        Name = name;
        SortOrder = sortOrder;
    }

    public void UpdateFrom(SortingZone source)
    {
        ArgumentNullException.ThrowIfNull(source);
        UpdateDetails(source.Code, source.Name, source.SortOrder);
    }
}
