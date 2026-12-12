using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Auditing;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Common.Numbering;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Entities.Exceptions;
using ParcelFlow.Domain.Entities.Shipments;
using ParcelFlow.Domain.Entities.Shipments.Simulation;

namespace ParcelFlow.Application.Features.Shipments;

public sealed class TickShipmentSimulationCommandHandler(
    IParcelFlowDbContext db,
    IDocumentNumberGenerator numbers,
    IAuditWriter audit,
    IOperationsNotifier notifier)
    : ICommandHandler<TickShipmentSimulationCommand, ShipmentSimulationStatusDto>
{
    private static readonly TimeSpan LeaseDuration = TimeSpan.FromSeconds(45);

    public async Task<Result<ShipmentSimulationStatusDto>> HandleAsync(
        TickShipmentSimulationCommand command,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var now = DateTimeOffset.UtcNow;
        var leaseOwner = string.IsNullOrWhiteSpace(command.LeaseOwner)
            ? Environment.MachineName
            : command.LeaseOwner.Trim();

        var run = await ShipmentSimulationRunStore.GetOrCreateAsync(db, now, cancellationToken);
        if (run.Status != ShipmentSimulationRunStatus.Running)
        {
            return await ShipmentSimulationRunStore.ToStatusDtoAsync(db, run, cancellationToken);
        }

        if (!run.TryAcquireLease(leaseOwner, now, LeaseDuration))
        {
            return await ShipmentSimulationRunStore.ToStatusDtoAsync(db, run, cancellationToken);
        }

        await db.SaveChangesAsync(cancellationToken);

        var nextTurn = run.TurnNumber + 1;
        var turnId = ShipmentSimulationDecisionEngine.BuildTurnId(run.Id.Value, nextTurn);
        if (run.HasCompletedTurn(turnId))
        {
            run.ReleaseLease(leaseOwner, now);
            await db.SaveChangesAsync(cancellationToken);
            return await ShipmentSimulationRunStore.ToStatusDtoAsync(db, run, cancellationToken);
        }

        try
        {
            var virtualTime = ResolveVirtualTime(run, now);
            run.SetVirtualDate(virtualTime.Date, now);

            var carrierDelayReason = await db.ExceptionReasonCodes
                .FirstOrDefaultAsync(r => r.Code == "CARRIER_DELAY" && r.IsActive, cancellationToken);

            var candidates = await db.Shipments
                .Include(s => s.Events)
                .Where(s => ShipmentStatuses.Active.Contains(s.Status))
                .OrderBy(s => s.Id)
                .Take(Math.Max(run.MaxShipmentsPerTick * 4, 50))
                .ToListAsync(cancellationToken);

            var selected = new List<Shipment>(run.MaxShipmentsPerTick);
            foreach (var shipment in candidates)
            {
                if (selected.Count >= run.MaxShipmentsPerTick)
                {
                    break;
                }

                // Historical calendar can precede real creation — never invent pre-birth events.
                if (!ShipmentSimulationEligibility.ExistsAtVirtualTime(
                        virtualTime,
                        shipment.CreatedAtUtc,
                        shipment.Events
                            .Where(e => e.EventType == ShipmentEventType.Created)
                            .Select(e => e.OccurredAtUtc)))
                {
                    continue;
                }

                if (shipment.Events.Any(e => e.EventType == ShipmentEventType.Exception))
                {
                    continue;
                }

                if (shipment.Status == ShipmentStatus.InTransit)
                {
                    var delayDays = ShipmentSimulationDecisionEngine.ChooseTransitDelayDays(
                        run.Seed,
                        shipment.Id.Value);
                    var shippedDay = (shipment.ShippedAtUtc ?? virtualTime).UtcDateTime.Date;
                    if (virtualTime.UtcDateTime.Date < shippedDay.AddDays(delayDays))
                    {
                        continue;
                    }
                }

                selected.Add(shipment);
            }

            var steps = 0;

            foreach (var shipment in selected)
            {
                var scenario = ShipmentSimulationDecisionEngine.ChooseScenario(run.Seed, shipment.Id.Value);
                var alreadyProblem = shipment.Events.Any(e => e.EventType == ShipmentEventType.Exception);
                var action = ShipmentSimulationDecisionEngine.NextAction(
                    shipment.Status,
                    scenario,
                    alreadyProblem);

                var statusBefore = shipment.Status;
                var applied = shipment.Apply(action, virtualTime);
                if (applied is not ShipmentTransitionOutcome outcome)
                {
                    continue;
                }
                var notes = action switch
                {
                    ShipmentTransitionAction.HandOver => "Symulacja: przekazanie kurierowi",
                    ShipmentTransitionAction.StartTransit => "Symulacja: w transporcie",
                    ShipmentTransitionAction.Deliver => "Symulacja: doręczenie",
                    ShipmentTransitionAction.Return => "Symulacja: zwrot",
                    ShipmentTransitionAction.RecordTransportProblem => "Symulacja: problem w transporcie",
                    _ => null,
                };

                db.ShipmentEvents.Add(ShipmentEvent.Create(
                    shipment.Id,
                    outcome.EventType,
                    virtualTime,
                    notes));

                ExceptionCaseId? exceptionCaseId = null;
                SimulationScenario? loggedScenario = null;

                if (outcome.OpenCarrierDelayException)
                {
                    if (carrierDelayReason is null)
                    {
                        run.Fail("Brak aktywnego powodu wyjątku CARRIER_DELAY.", now);
                        run.ReleaseLease(leaseOwner, now);
                        await db.SaveChangesAsync(cancellationToken);
                        return await ShipmentSimulationRunStore.ToStatusDtoAsync(db, run, cancellationToken);
                    }

                    var caseNumber = await numbers.NextExceptionCaseNumberAsync(cancellationToken);
                    var exceptionCase = ExceptionCase.Open(
                        caseNumber,
                        carrierDelayReason.Id,
                        carrierDelayReason.Name,
                        virtualTime,
                        shipment.PackageId,
                        shipment.Id,
                        assignedEmployeeId: null,
                        notes: "Automatycznie otwarte przez symulator wysyłek.");
                    db.ExceptionCases.Add(exceptionCase);
                    exceptionCaseId = exceptionCase.Id;
                    loggedScenario = SimulationScenario.TransportProblem;
                    run.RecordScenario(SimulationScenario.TransportProblem);
                }
                else if (action is ShipmentTransitionAction.Deliver)
                {
                    loggedScenario = SimulationScenario.Deliver;
                    run.RecordScenario(SimulationScenario.Deliver);
                }
                else if (action is ShipmentTransitionAction.Return)
                {
                    loggedScenario = SimulationScenario.Return;
                    run.RecordScenario(SimulationScenario.Return);
                }

                db.ShipmentSimulationDecisionLogs.Add(ShipmentSimulationDecisionLog.Create(
                    run.Id,
                    nextTurn,
                    turnId,
                    shipment.Id,
                    shipment.TrackingNumber,
                    statusBefore,
                    outcome.Status,
                    action,
                    loggedScenario,
                    virtualTime,
                    run.Seed,
                    exceptionCaseId,
                    now));

                steps++;

                await audit.WriteAsync(
                    nameof(Shipment),
                    shipment.Id.Value,
                    nameof(AuditAction.StatusChanged),
                    $"Simulation {action}: {statusBefore} → {outcome.Status}",
                    cancellationToken);
                await notifier.NotifyChangedAsync(
                    nameof(Shipment),
                    shipment.Id.Value,
                    nameof(AuditAction.StatusChanged),
                    cancellationToken);

                if (exceptionCaseId is not null)
                {
                    await notifier.NotifyChangedAsync(
                        nameof(ExceptionCase),
                        exceptionCaseId.Value.Value,
                        nameof(AuditAction.Created),
                        cancellationToken);
                }
            }

            run.CompleteTurn(nextTurn, turnId, steps, now);

            if (run.Mode == ShipmentSimulationMode.Historical)
            {
                var nextDay = virtualTime.UtcDateTime.Date.AddDays(1);
                var rangeTo = run.RangeToUtc?.UtcDateTime.Date ?? nextDay;
                if (nextDay > rangeTo)
                {
                    run.Complete(now);
                }
                else
                {
                    run.SetVirtualDate(new DateTimeOffset(nextDay, TimeSpan.Zero), now);
                }
            }

            run.ReleaseLease(leaseOwner, now);
            await db.SaveChangesAsync(cancellationToken);

            await notifier.NotifyChangedAsync(
                nameof(ShipmentSimulationRun),
                run.Id.Value,
                nameof(AuditAction.StatusChanged),
                cancellationToken);

            return await ShipmentSimulationRunStore.ToStatusDtoAsync(db, run, cancellationToken);
        }
        catch (DbUpdateException ex) when (IsDuplicateTurn(ex))
        {
            run.ReleaseLease(leaseOwner, DateTimeOffset.UtcNow);
            try
            {
                await db.SaveChangesAsync(cancellationToken);
            }
            catch
            {
                // best-effort lease release
            }

            return await ShipmentSimulationRunStore.ToStatusDtoAsync(db, run, cancellationToken);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            run.ReleaseLease(leaseOwner, DateTimeOffset.UtcNow);
            try
            {
                await db.SaveChangesAsync(cancellationToken);
            }
            catch
            {
                // lease release best-effort after concurrency conflict
            }

            return Error.Conflict(
                $"Konflikt współbieżności tury symulacji: {ex.Message}",
                ErrorCodes.ShipmentSimulationConflict);
        }
        catch (Exception ex)
        {
            run.Fail(ex.Message, DateTimeOffset.UtcNow);
            run.ReleaseLease(leaseOwner, DateTimeOffset.UtcNow);
            await db.SaveChangesAsync(cancellationToken);
            return await ShipmentSimulationRunStore.ToStatusDtoAsync(db, run, cancellationToken);
        }
    }

    private static DateTimeOffset ResolveVirtualTime(ShipmentSimulationRun run, DateTimeOffset nowUtc)
    {
        if (run.Mode == ShipmentSimulationMode.Live)
        {
            return nowUtc;
        }

        var day = run.CurrentVirtualDateUtc?.UtcDateTime.Date
                  ?? run.RangeFromUtc?.UtcDateTime.Date
                  ?? nowUtc.UtcDateTime.Date;
        return new DateTimeOffset(day.AddHours(12), TimeSpan.Zero);
    }

    private static bool IsDuplicateTurn(DbUpdateException ex) =>
        ex.InnerException?.Message.Contains(
            "IX_ShipmentSimulationDecisionLogs_RunId_TurnNumber_ShipmentId",
            StringComparison.OrdinalIgnoreCase) == true;
}
