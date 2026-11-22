namespace ParcelFlow.Domain.Entities;

public sealed class PackingStation
{
    public Guid Id { get; set; }
    public required string Code { get; set; }
    public required string Name { get; set; }
    public Guid? AssignedEmployeeId { get; set; }
    public bool IsActive { get; set; } = true;

    public Employee? AssignedEmployee { get; set; }
    public ICollection<Package> Packages { get; set; } = new List<Package>();
}
