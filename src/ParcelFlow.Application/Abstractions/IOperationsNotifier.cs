namespace ParcelFlow.Application.Abstractions;

public interface IOperationsNotifier
{
    Task NotifyChangedAsync(string entityType, Guid? entityId, string action, CancellationToken cancellationToken = default);
}
