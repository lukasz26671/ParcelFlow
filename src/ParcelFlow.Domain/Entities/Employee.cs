using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Domain.Entities;

public sealed class Employee
{
    public EmployeeId Id { get; set; }
    public required string EmployeeNumber { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public string? Email { get; set; }
    public bool IsActive { get; set; } = true;
    public DateOnly? HiredOn { get; set; }

    public ICollection<PackingStation> AssignedPackingStations { get; set; } = new List<PackingStation>();
    public ICollection<Package> PackedPackages { get; set; } = new List<Package>();
    public ICollection<ShipmentEvent> ShipmentEvents { get; set; } = new List<ShipmentEvent>();
    public ICollection<ExceptionCase> AssignedExceptionCases { get; set; } = new List<ExceptionCase>();
}
