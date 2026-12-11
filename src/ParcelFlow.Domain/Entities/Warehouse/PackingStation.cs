using ParcelFlow.Domain.Entities.Auditing;
using ParcelFlow.Domain.Entities.Employees;
using ParcelFlow.Domain.Entities.Packages;

namespace ParcelFlow.Domain.Entities.Warehouse;

public sealed class PackingStation : AuditableEntity
{
    private PackingStation()
    {
    }

    public PackingStationId Id { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public EmployeeId? AssignedEmployeeId { get; private set; }
    public bool IsActive { get; private set; } = true;

    public Employee? AssignedEmployee { get; private set; }
    public ICollection<Package> Packages { get; private set; } = new List<Package>();

    public static PackingStation Create(
        string code,
        string name,
        EmployeeId? assignedEmployeeId,
        bool isActive = true,
        PackingStationId? id = null) =>
        new()
        {
            Id = id ?? PackingStationId.New(),
            Code = code,
            Name = name,
            AssignedEmployeeId = assignedEmployeeId,
            IsActive = isActive,
        };

    public void UpdateDetails(string code, string name)
    {
        Code = code;
        Name = name;
    }

    public void AssignEmployee(EmployeeId? employeeId) => AssignedEmployeeId = employeeId;

    public void SetActive(bool isActive) => IsActive = isActive;

    public void UpdateFrom(PackingStation source)
    {
        ArgumentNullException.ThrowIfNull(source);
        UpdateDetails(source.Code, source.Name);
        AssignEmployee(source.AssignedEmployeeId);
        SetActive(source.IsActive);
    }
}
