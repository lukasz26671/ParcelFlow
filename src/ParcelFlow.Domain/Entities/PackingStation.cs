using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Domain.Entities;

public sealed class PackingStation
{
    public PackingStationId Id { get; set; }
    public required string Code { get; set; }
    public required string Name { get; set; }
    public EmployeeId? AssignedEmployeeId { get; set; }
    public bool IsActive { get; set; } = true;

    public Employee? AssignedEmployee { get; set; }
    public ICollection<Package> Packages { get; set; } = new List<Package>();
}
