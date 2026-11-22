using ParcelFlow.Application.Abstractions;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Infrastructure.Persistence;

namespace ParcelFlow.Infrastructure.Auditing;

public sealed class EfAuditWriter(ParcelFlowDbContext db) : IAuditWriter
{
    public async Task WriteAsync(
        string entityType,
        Guid? entityId,
        string action,
        string summary,
        CancellationToken cancellationToken = default)
    {
        db.AuditEntries.Add(new AuditEntry
        {
            Id = Guid.NewGuid(),
            OccurredAtUtc = DateTimeOffset.UtcNow,
            EntityType = entityType,
            EntityId = entityId,
            Action = action,
            Summary = summary.Length <= 512 ? summary : summary[..512],
        });
        await db.SaveChangesAsync(cancellationToken);
    }
}
