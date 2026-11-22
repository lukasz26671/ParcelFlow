using Microsoft.AspNetCore.SignalR;

namespace ParcelFlow.Api.Realtime;

public sealed class OperationsHub : Hub
{
    public const string HubPath = "/hubs/operations";
    public const string ChangedMethod = "operationsChanged";
}
