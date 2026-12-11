using ParcelFlow.Application.Abstractions;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Entities.Auditing;
using ParcelFlow.Domain.Ids;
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
        db.AuditEntries.Add(AuditEntry.Create(
            entityType,
            entityId,
            action,
            summary.Length <= 512 ? summary : summary[..512],
            DateTimeOffset.UtcNow));
        await db.SaveChangesAsync(cancellationToken);
    }
}
