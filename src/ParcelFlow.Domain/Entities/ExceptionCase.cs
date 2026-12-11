using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Domain.Entities;

public sealed class ExceptionCase
{
    public ExceptionCaseId Id { get; set; }
    public required string CaseNumber { get; set; }
    public PackageId? PackageId { get; set; }
    public ShipmentId? ShipmentId { get; set; }
    public EmployeeId? AssignedEmployeeId { get; set; }
    public ExceptionReasonCodeId ExceptionReasonCodeId { get; set; }
    public ExceptionCaseStatus Status { get; set; } = ExceptionCaseStatus.Open;
    /// <summary>Snapshot of the reason name at open time for stable history/search.</summary>
    public required string Reason { get; set; }
    public string? Notes { get; set; }
    public DateTimeOffset OpenedAtUtc { get; set; }
    public DateTimeOffset? ResolvedAtUtc { get; set; }

    public Package? Package { get; set; }
    public Shipment? Shipment { get; set; }
    public Employee? AssignedEmployee { get; set; }
    public ExceptionReasonCode? ExceptionReasonCode { get; set; }
}
