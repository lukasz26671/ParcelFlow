namespace ParcelFlow.Domain.Entities.Auditing;

public abstract class AuditableEntity : IAuditableEntity
{
    protected AuditableEntity()
    {
    }

    public DateTimeOffset? CreatedAtUtc { get; protected set; }
    public string? CreatedBy { get; protected set; }
    public DateTimeOffset? UpdatedAtUtc { get; protected set; }
    public string? UpdatedBy { get; protected set; }
}
