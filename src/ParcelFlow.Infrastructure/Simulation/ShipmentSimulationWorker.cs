using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Features.Shipments;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Entities.Shipments.Simulation;

namespace ParcelFlow.Infrastructure.Simulation;

public sealed class ShipmentSimulationWorker(
    IServiceScopeFactory scopeFactory,
    ILogger<ShipmentSimulationWorker> logger) : BackgroundService
{
    private static readonly TimeSpan IdleDelay = TimeSpan.FromSeconds(3);
    private readonly string _leaseOwner = $"{Environment.MachineName}:{Guid.NewGuid():N}";

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Shipment simulation worker started ({LeaseOwner})", _leaseOwner);

        while (!stoppingToken.IsCancellationRequested)
        {
            var delay = IdleDelay;
            try
            {
                await using var scope = scopeFactory.CreateAsyncScope();
                var queries = scope.ServiceProvider.GetRequiredService<IQueryDispatcher>();
                var commands = scope.ServiceProvider.GetRequiredService<ICommandDispatcher>();

                var statusResult = await queries.Query(new GetShipmentSimulationStatusQuery(), stoppingToken);
                if (statusResult is ShipmentSimulationStatusDto status &&
                    string.Equals(status.Status, nameof(ShipmentSimulationRunStatus.Running), StringComparison.Ordinal))
                {
                    var tickResult = await commands.Send(
                        new TickShipmentSimulationCommand(_leaseOwner),
                        stoppingToken);

                    if (tickResult is ShipmentSimulationStatusDto afterTick)
                    {
                        delay = ComputeDelay(afterTick.SpeedMultiplier);
                    }
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Shipment simulation worker tick failed");
                delay = TimeSpan.FromSeconds(5);
            }

            try
            {
                await Task.Delay(delay, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
        }

        logger.LogInformation("Shipment simulation worker stopped");
    }

    private static TimeSpan ComputeDelay(double speedMultiplier)
    {
        var clamped = Math.Clamp(speedMultiplier, 0.25d, 64d);
        var ms = 2000d / clamped;
        return TimeSpan.FromMilliseconds(Math.Clamp(ms, 250d, 10_000d));
    }
}
