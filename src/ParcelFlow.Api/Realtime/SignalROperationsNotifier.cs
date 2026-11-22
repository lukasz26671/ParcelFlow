using Microsoft.AspNetCore.SignalR;
using ParcelFlow.Application.Abstractions;

namespace ParcelFlow.Api.Realtime;

public sealed class SignalROperationsNotifier(IHubContext<OperationsHub> hub) : IOperationsNotifier
{
    public Task NotifyChangedAsync(
        string entityType,
        Guid? entityId,
        string action,
        CancellationToken cancellationToken = default) =>
        hub.Clients.All.SendAsync(
            OperationsHub.ChangedMethod,
            new { entityType, entityId, action, atUtc = DateTimeOffset.UtcNow },
            cancellationToken);
}
