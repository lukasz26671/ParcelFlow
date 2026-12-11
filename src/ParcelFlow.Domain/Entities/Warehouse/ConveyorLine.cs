using ParcelFlow.Domain.Entities.Auditing;

namespace ParcelFlow.Domain.Entities.Warehouse;

public sealed class ConveyorLine : AuditableEntity
{
    private ConveyorLine()
    {
    }

    public ConveyorLineId Id { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public ConveyorLineStatus Status { get; private set; } = ConveyorLineStatus.Idle;
    public bool IsActive { get; private set; } = true;

    public ICollection<SortingZone> SortingZones { get; private set; } = new List<SortingZone>();

    public static ConveyorLine Create(
        string code,
        string name,
        ConveyorLineStatus status = ConveyorLineStatus.Idle,
        bool isActive = true,
        ConveyorLineId? id = null) =>
        new()
        {
            Id = id ?? ConveyorLineId.New(),
            Code = code,
            Name = name,
            Status = status,
            IsActive = isActive,
        };

    public void UpdateDetails(string code, string name)
    {
        Code = code;
        Name = name;
    }

    public void SetStatus(ConveyorLineStatus status) => Status = status;

    public void SetActive(bool isActive) => IsActive = isActive;

    public void UpdateFrom(ConveyorLine source)
    {
        ArgumentNullException.ThrowIfNull(source);
        UpdateDetails(source.Code, source.Name);
        SetStatus(source.Status);
        SetActive(source.IsActive);
    }
}
