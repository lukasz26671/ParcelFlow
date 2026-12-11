using ParcelFlow.Domain.Entities.Auditing;
using ParcelFlow.Domain.Entities.Shipments;

namespace ParcelFlow.Domain.Entities.Warehouse;

public sealed class Carrier : AuditableEntity
{
    private Carrier()
    {
    }

    public CarrierId Id { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string? TrackingUrlTemplate { get; private set; }
    public bool IsActive { get; private set; } = true;

    public ICollection<Shipment> Shipments { get; private set; } = new List<Shipment>();

    public static Carrier Create(
        string code,
        string name,
        string? trackingUrlTemplate,
        bool isActive = true,
        CarrierId? id = null) =>
        new()
        {
            Id = id ?? CarrierId.New(),
            Code = code,
            Name = name,
            TrackingUrlTemplate = trackingUrlTemplate,
            IsActive = isActive,
        };

    public void UpdateDetails(string code, string name, string? trackingUrlTemplate)
    {
        Code = code;
        Name = name;
        TrackingUrlTemplate = trackingUrlTemplate;
    }

    public void SetActive(bool isActive) => IsActive = isActive;

    public void UpdateFrom(Carrier source)
    {
        ArgumentNullException.ThrowIfNull(source);
        UpdateDetails(source.Code, source.Name, source.TrackingUrlTemplate);
        SetActive(source.IsActive);
    }
}
