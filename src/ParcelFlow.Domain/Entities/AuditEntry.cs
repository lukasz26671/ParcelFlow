using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Domain.Entities;

public sealed class AuditEntry
{
    public AuditEntryId Id { get; set; }
    public DateTimeOffset OccurredAtUtc { get; set; }
    public required string EntityType { get; set; }
    public Guid? EntityId { get; set; }
    public required string Action { get; set; }
    public required string Summary { get; set; }
}
