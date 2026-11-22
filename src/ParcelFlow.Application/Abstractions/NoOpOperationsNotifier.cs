namespace ParcelFlow.Application.Abstractions;

public sealed class NoOpOperationsNotifier : IOperationsNotifier
{
    public Task NotifyChangedAsync(
        string entityType,
        Guid? entityId,
        string action,
        CancellationToken cancellationToken = default) =>
        Task.CompletedTask;
}
