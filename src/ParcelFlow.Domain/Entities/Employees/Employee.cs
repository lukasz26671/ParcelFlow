using ParcelFlow.Domain.Entities.Auditing;
using ParcelFlow.Domain.Entities.Exceptions;
using ParcelFlow.Domain.Entities.Packages;
using ParcelFlow.Domain.Entities.Shipments;
using ParcelFlow.Domain.Entities.Warehouse;

namespace ParcelFlow.Domain.Entities.Employees;

public sealed class Employee : AuditableEntity
{
    private Employee()
    {
    }

    public EmployeeId Id { get; private set; }
    public string EmployeeNumber { get; private set; } = string.Empty;
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string? Email { get; private set; }
    public bool IsActive { get; private set; } = true;
    public DateOnly? HiredOn { get; private set; }

    public ICollection<PackingStation> AssignedPackingStations { get; private set; } = new List<PackingStation>();
    public ICollection<Package> PackedPackages { get; private set; } = new List<Package>();
    public ICollection<ShipmentEvent> ShipmentEvents { get; private set; } = new List<ShipmentEvent>();
    public ICollection<ExceptionCase> AssignedExceptionCases { get; private set; } = new List<ExceptionCase>();

    public static Employee Create(
        string employeeNumber,
        string firstName,
        string lastName,
        string? email,
        DateOnly? hiredOn,
        bool isActive = true,
        EmployeeId? id = null) =>
        new()
        {
            Id = id ?? EmployeeId.New(),
            EmployeeNumber = employeeNumber,
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            HiredOn = hiredOn,
            IsActive = isActive,
        };

    public void UpdateProfile(
        string employeeNumber,
        string firstName,
        string lastName,
        string? email,
        DateOnly? hiredOn = null)
    {
        EmployeeNumber = employeeNumber;
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        HiredOn = hiredOn;
    }

    public void SetActive(bool isActive) => IsActive = isActive;

    public void UpdateFrom(Employee source)
    {
        ArgumentNullException.ThrowIfNull(source);
        UpdateProfile(
            source.EmployeeNumber,
            source.FirstName,
            source.LastName,
            source.Email,
            source.HiredOn);
        SetActive(source.IsActive);
    }
}
