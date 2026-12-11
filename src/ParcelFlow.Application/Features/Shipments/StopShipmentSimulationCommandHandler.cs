using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Auditing;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Entities.Shipments.Simulation;

namespace ParcelFlow.Application.Features.Shipments;

public sealed class StopShipmentSimulationCommandHandler(
    IParcelFlowDbContext db,
    IAuditWriter audit,
    IOperationsNotifier notifier)
    : ICommandHandler<StopShipmentSimulationCommand, ShipmentSimulationStatusDto>
{
    public async Task<Result<ShipmentSimulationStatusDto>> HandleAsync(
        StopShipmentSimulationCommand command,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var now = DateTimeOffset.UtcNow;
        var run = await ShipmentSimulationRunStore.GetOrCreateAsync(db, now, cancellationToken);

        if (run.Status is not (ShipmentSimulationRunStatus.Running or ShipmentSimulationRunStatus.Paused))
        {
            return Error.BusinessRule(
                "Brak aktywnej symulacji do zatrzymania.",
                ErrorCodes.ShipmentSimulationInvalidState);
        }

        run.Stop(now);
        await db.SaveChangesAsync(cancellationToken);

        await audit.WriteAsync(
            nameof(ShipmentSimulationRun),
            run.Id.Value,
            nameof(AuditAction.StatusChanged),
            "Simulation stopped",
            cancellationToken);
        await notifier.NotifyChangedAsync(
            nameof(ShipmentSimulationRun),
            run.Id.Value,
            nameof(AuditAction.StatusChanged),
            cancellationToken);

        return await ShipmentSimulationRunStore.ToStatusDtoAsync(db, run, cancellationToken);
    }
}