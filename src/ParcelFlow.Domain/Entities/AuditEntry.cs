using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Domain.Entities;

public sealed class AuditEntry
{
    private AuditEntry()
    {
    }

    public AuditEntryId Id { get; private set; }
    public DateTimeOffset OccurredAtUtc { get; private set; }
    public string EntityType { get; private set; } = string.Empty;
    public Guid? EntityId { get; private set; }
    public string Action { get; private set; } = string.Empty;
    public string Summary { get; private set; } = string.Empty;

    public static AuditEntry Create(
        string entityType,
        Guid? entityId,
        string action,
        string summary,
        DateTimeOffset occurredAtUtc,
        AuditEntryId? id = null) =>
        new()
        {
            Id = id ?? AuditEntryId.New(),
            OccurredAtUtc = occurredAtUtc,
            EntityType = entityType,
            EntityId = entityId,
            Action = action,
            Summary = summary,
        };
}
