using ParcelFlow.Domain.Entities.Auditing;
using ParcelFlow.Domain.Entities.Employees;
using ParcelFlow.Domain.Entities.Packages;
using ParcelFlow.Domain.Entities.Shipments;

namespace ParcelFlow.Domain.Entities.Exceptions;

public sealed class ExceptionCase : AuditableEntity
{
    private ExceptionCase()
    {
    }

    public ExceptionCaseId Id { get; private set; }
    public string CaseNumber { get; private set; } = string.Empty;
    public PackageId? PackageId { get; private set; }
    public ShipmentId? ShipmentId { get; private set; }
    public EmployeeId? AssignedEmployeeId { get; private set; }
    public ExceptionReasonCodeId ExceptionReasonCodeId { get; private set; }
    public ExceptionCaseStatus Status { get; private set; } = ExceptionCaseStatus.Open;

    /// <summary>Snapshot of the reason name at open time for stable history/search.</summary>
    public string Reason { get; private set; } = string.Empty;
    public string? Notes { get; private set; }
    public DateTimeOffset OpenedAtUtc { get; private set; }
    public DateTimeOffset? ResolvedAtUtc { get; private set; }

    public Package? Package { get; private set; }
    public Shipment? Shipment { get; private set; }
    public Employee? AssignedEmployee { get; private set; }
    public ExceptionReasonCode? ExceptionReasonCode { get; private set; }

    public static ExceptionCase Open(
        string caseNumber,
        ExceptionReasonCodeId exceptionReasonCodeId,
        string reason,
        DateTimeOffset openedAtUtc,
        PackageId? packageId,
        ShipmentId? shipmentId,
        EmployeeId? assignedEmployeeId,
        string? notes,
        ExceptionCaseId? id = null) =>
        new()
        {
            Id = id ?? ExceptionCaseId.New(),
            CaseNumber = caseNumber,
            PackageId = packageId,
            ShipmentId = shipmentId,
            AssignedEmployeeId = assignedEmployeeId,
            ExceptionReasonCodeId = exceptionReasonCodeId,
            Status = ExceptionCaseStatus.Open,
            Reason = reason,
            Notes = notes,
            OpenedAtUtc = openedAtUtc,
        };

    public void Resolve(DateTimeOffset resolvedAtUtc)
    {
        Status = ExceptionCaseStatus.Resolved;
        ResolvedAtUtc = resolvedAtUtc;
    }

    public void UpdateReason(ExceptionReasonCodeId exceptionReasonCodeId, string reason)
    {
        ExceptionReasonCodeId = exceptionReasonCodeId;
        Reason = reason;
    }

    public void UpdateNotes(string? notes) => Notes = notes;

    public void Rename(string caseNumber) => CaseNumber = caseNumber;

    public void SetStatus(ExceptionCaseStatus status) => Status = status;

    public void ClearResolution() => ResolvedAtUtc = null;

    public void UpdateFrom(ExceptionCase source)
    {
        ArgumentNullException.ThrowIfNull(source);
        Rename(source.CaseNumber);
        UpdateReason(source.ExceptionReasonCodeId, source.Reason);
        UpdateNotes(source.Notes);
        SetStatus(source.Status);
        if (source.ResolvedAtUtc is null)
        {
            ClearResolution();
        }
        else
        {
            ResolvedAtUtc = source.ResolvedAtUtc;
        }
    }
}
