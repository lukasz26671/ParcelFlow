namespace ParcelFlow.Domain.Entities;

public sealed class ExceptionCase
{
    public Guid Id { get; set; }
    public required string CaseNumber { get; set; }
    public Guid? PackageId { get; set; }
    public Guid? ShipmentId { get; set; }
    public Guid? AssignedEmployeeId { get; set; }
    public ExceptionCaseStatus Status { get; set; } = ExceptionCaseStatus.Open;
    public required string Reason { get; set; }
    public DateTimeOffset OpenedAtUtc { get; set; }
    public DateTimeOffset? ResolvedAtUtc { get; set; }

    public Package? Package { get; set; }
    public Shipment? Shipment { get; set; }
    public Employee? AssignedEmployee { get; set; }
}
