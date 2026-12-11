using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Auditing;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Common.Numbering;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Fulfillment;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Application.Features.Shipments;

public sealed class CreateShipmentCommandHandler(
    IParcelFlowDbContext db,
    IDocumentNumberGenerator numbers,
    IAuditWriter audit,
    IOperationsNotifier notifier)
    : ICommandHandler<CreateShipmentCommand, ShipmentDetailDto>
{
    public async Task<Result<ShipmentDetailDto>> HandleAsync(
        CreateShipmentCommand command,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var package = await db.Packages
            .Include(p => p.Order)
            .FirstOrDefaultAsync(p => p.Id == command.PackageId, cancellationToken);
        if (package is null)
        {
            return Error.NotFound(
                $"Paczka '{command.PackageId}' nie została znaleziona.",
                ErrorCodes.PackageNotFound);
        }

        if (!FulfillmentRules.CanShipPackage(package.Status))
        {
            return Error.BusinessRule(
                FulfillmentRules.ShipPackageBlockedReason(package.Status),
                ErrorCodes.PackageShipNotAllowed);
        }

        var carrier = await db.Carriers
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == command.CarrierId, cancellationToken);
        if (carrier is null)
        {
            return Error.NotFound(
                $"Przewoźnik '{command.CarrierId}' nie został znaleziony.",
                ErrorCodes.CarrierNotFound);
        }

        if (!carrier.IsActive)
        {
            return Error.BusinessRule(
                $"Przewoźnik '{carrier.Code}' jest nieaktywny.",
                ErrorCodes.CarrierInactive);
        }

        string? sortingZoneName = null;
        if (command.SortingZoneId is { } zoneId)
        {
            var zone = await db.SortingZones
                .AsNoTracking()
                .FirstOrDefaultAsync(z => z.Id == zoneId, cancellationToken);
            if (zone is null)
            {
                return Error.NotFound(
                    $"Strefa sortowania '{zoneId}' nie została znaleziona.",
                    ErrorCodes.SortingZoneNotFound);
            }

            sortingZoneName = zone.Name;
        }

        string? employeeName = null;
        if (command.EmployeeId is { } employeeId)
        {
            var employee = await db.Employees
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == employeeId, cancellationToken);
            if (employee is null)
            {
                return Error.NotFound(
                    $"Pracownik '{employeeId}' nie został znaleziony.",
                    ErrorCodes.EmployeeNotFound);
            }

            employeeName = $"{employee.FirstName} {employee.LastName}";
        }

        var hasActive = await db.Shipments.AnyAsync(
            s => s.PackageId == package.Id && ShipmentStatuses.Active.Contains(s.Status),
            cancellationToken);
        if (hasActive)
        {
            return Error.Conflict(
                $"Paczka '{package.PackageNumber}' ma już aktywną wysyłkę.",
                ErrorCodes.ShipmentPackageActiveConflict);
        }

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        var trackingNumber = string.IsNullOrWhiteSpace(command.TrackingNumber)
            ? await numbers.NextTrackingNumberAsync(cancellationToken)
            : command.TrackingNumber.Trim().ToUpperInvariant();

        if (await db.Shipments.AnyAsync(s => s.TrackingNumber == trackingNumber, cancellationToken))
        {
            await transaction.RollbackAsync(cancellationToken);
            return Error.Conflict(
                $"Numer śledzenia '{trackingNumber}' jest już używany.",
                ErrorCodes.ShipmentTrackingConflict);
        }

        var shipmentId = ShipmentId.New();
        var now = DateTimeOffset.UtcNow;
        var shipment = new Shipment
        {
            Id = shipmentId,
            TrackingNumber = trackingNumber,
            PackageId = package.Id,
            CarrierId = carrier.Id,
            SortingZoneId = command.SortingZoneId,
            Status = ShipmentStatus.Created,
        };

        var createdEvent = new ShipmentEvent
        {
            Id = ShipmentEventId.New(),
            ShipmentId = shipmentId,
            EmployeeId = command.EmployeeId,
            EventType = ShipmentEventType.Created,
            OccurredAtUtc = now,
            Notes = string.IsNullOrWhiteSpace(command.EventNotes) ? null : command.EventNotes.Trim(),
        };

        db.Shipments.Add(shipment);
        db.ShipmentEvents.Add(createdEvent);

        if (package.MarkShipped() is Error shipError)
        {
            await transaction.RollbackAsync(cancellationToken);
            return shipError;
        }

        var openPackages = await db.Packages.CountAsync(
            p => p.OrderId == package.OrderId &&
                 p.Id != package.Id &&
                 p.Status != PackageStatus.Shipped,
            cancellationToken);
        package.Order.MarkShippedIfComplete(openPackages == 0);

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        await audit.WriteAsync(
            nameof(Shipment),
            shipment.Id.Value,
            nameof(AuditAction.Created),
            $"Shipment {shipment.TrackingNumber} for {package.PackageNumber}",
            cancellationToken);
        await notifier.NotifyChangedAsync(nameof(Shipment), shipment.Id.Value,
            nameof(AuditAction.Created),
            cancellationToken);

        return new ShipmentDetailDto(
            shipment.Id,
            shipment.TrackingNumber,
            package.Id,
            package.PackageNumber,
            carrier.Id,
            carrier.Name,
            command.SortingZoneId,
            sortingZoneName,
            shipment.Status.ToString(),
            shipment.ShippedAtUtc,
            shipment.DeliveredAtUtc,
            [
                new ShipmentEventDto(
                    createdEvent.Id,
                    createdEvent.EventType.ToString(),
                    createdEvent.OccurredAtUtc,
                    createdEvent.Notes,
                    employeeName),
            ]);
    }
}
