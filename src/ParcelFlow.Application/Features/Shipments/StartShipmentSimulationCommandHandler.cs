using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Auditing;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Entities.Shipments.Simulation;

namespace ParcelFlow.Application.Features.Shipments;

public sealed class StartShipmentSimulationCommandHandler(
    IParcelFlowDbContext db,
    IAuditWriter audit,
    IOperationsNotifier notifier)
    : ICommandHandler<StartShipmentSimulationCommand, ShipmentSimulationStatusDto>
{
    public async Task<Result<ShipmentSimulationStatusDto>> HandleAsync(
        StartShipmentSimulationCommand command,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var now = DateTimeOffset.UtcNow;
        var run = await ShipmentSimulationRunStore.GetOrCreateAsync(db, now, cancellationToken);

        if (run.Status is ShipmentSimulationRunStatus.Running or ShipmentSimulationRunStatus.Paused)
        {
            return Error.Conflict(
                "Symulacja jest już uruchomiona. Zatrzymaj ją przed startem nowego przebiegu.",
                ErrorCodes.ShipmentSimulationConflict);
        }

        var oldLogs = await db.ShipmentSimulationDecisionLogs
            .Where(l => l.RunId == run.Id)
            .ToListAsync(cancellationToken);
        if (oldLogs.Count > 0)
        {
            db.ShipmentSimulationDecisionLogs.RemoveRange(oldLogs);
        }

        var seed = command.Seed ?? now.UtcTicks;
        run.ConfigureAndStart(
            command.Mode,
            command.RangeFromUtc?.ToUniversalTime().Date,
            command.RangeToUtc?.ToUniversalTime().Date,
            seed,
            command.SpeedMultiplier,
            command.MaxShipmentsPerTick,
            now);

        await db.SaveChangesAsync(cancellationToken);

        await audit.WriteAsync(
            nameof(ShipmentSimulationRun),
            run.Id.Value,
            nameof(AuditAction.StatusChanged),
            $"Simulation started ({run.Mode}, seed={run.Seed})",
            cancellationToken);
        await notifier.NotifyChangedAsync(
            nameof(ShipmentSimulationRun),
            run.Id.Value,
            nameof(AuditAction.StatusChanged),
            cancellationToken);

        return await ShipmentSimulationRunStore.ToStatusDtoAsync(db, run, cancellationToken);
    }
}
