namespace ParcelFlow.Application.Abstractions;

public interface IAuditWriter
{
    Task WriteAsync(
        string entityType,
        Guid? entityId,
        string action,
        string summary,
        CancellationToken cancellationToken = default);
}
