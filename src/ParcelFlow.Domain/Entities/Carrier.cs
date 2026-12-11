using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Domain.Entities;

public sealed class Carrier
{
    public CarrierId Id { get; set; }
    public required string Code { get; set; }
    public required string Name { get; set; }
    public string? TrackingUrlTemplate { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Shipment> Shipments { get; set; } = new List<Shipment>();
}
