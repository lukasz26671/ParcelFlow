namespace ParcelFlow.Domain.Entities.Auditing;

public interface IAuditableEntity
{
    DateTimeOffset? CreatedAtUtc { get; }
    EmployeeId? CreatedById { get; }
    DateTimeOffset? UpdatedAtUtc { get; }
    EmployeeId? UpdatedById { get; }
}
