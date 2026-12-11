using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Auditing;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Entities.Shipments.Simulation;

namespace ParcelFlow.Application.Features.Shipments;

public sealed class PauseShipmentSimulationCommandHandler(
    IParcelFlowDbContext db,
    IAuditWriter audit,
    IOperationsNotifier notifier)
    : ICommandHandler<PauseShipmentSimulationCommand, ShipmentSimulationStatusDto>
{
    public async Task<Result<ShipmentSimulationStatusDto>> HandleAsync(
        PauseShipmentSimulationCommand command,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var now = DateTimeOffset.UtcNow;
        var run = await ShipmentSimulationRunStore.GetOrCreateAsync(db, now, cancellationToken);

        if (run.Status != ShipmentSimulationRunStatus.Running)
        {
            return Error.BusinessRule(
                "Można wstrzymać tylko działającą symulację.",
                ErrorCodes.ShipmentSimulationInvalidState);
        }

        run.Pause(now);
        await db.SaveChangesAsync(cancellationToken);

        await audit.WriteAsync(
            nameof(ShipmentSimulationRun),
            run.Id.Value,
            nameof(AuditAction.StatusChanged),
            "Simulation paused",
            cancellationToken);
        await notifier.NotifyChangedAsync(
            nameof(ShipmentSimulationRun),
            run.Id.Value,
            nameof(AuditAction.StatusChanged),
            cancellationToken);

        return await ShipmentSimulationRunStore.ToStatusDtoAsync(db, run, cancellationToken);
    }
}
