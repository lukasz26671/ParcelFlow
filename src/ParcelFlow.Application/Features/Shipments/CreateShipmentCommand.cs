using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Common.Numbering;
using ParcelFlow.Application.Common.Workflow;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;

namespace ParcelFlow.Application.Features.Shipments;

public sealed record CreateShipmentCommand(
    string? TrackingNumber,
    Guid PackageId,
    Guid CarrierId,
    Guid? SortingZoneId,
    Guid? EmployeeId,
    string? EventNotes) : ICommand<ShipmentDetailDto>;

public sealed class CreateShipmentCommandHandler(
    IParcelFlowDbContext db,
    IDocumentNumberGenerator numbers,
    IAuditWriter audit,
    IOperationsNotifier notifier)
    : ICommandHandler<CreateShipmentCommand, ShipmentDetailDto>
{
    private static readonly ShipmentStatus[] ActiveStatuses =
    [
        ShipmentStatus.Created,
        ShipmentStatus.HandedOver,
        ShipmentStatus.InTransit,
    ];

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
                $"Package '{command.PackageId}' was not found.",
                "package.not_found");
        }

        if (!FulfillmentRules.CanShipPackage(package.Status))
        {
            return Error.BusinessRule(
                FulfillmentRules.ShipPackageBlockedReason(package.Status),
                "package.ship_not_allowed");
        }

        var carrier = await db.Carriers
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == command.CarrierId, cancellationToken);
        if (carrier is null)
        {
            return Error.NotFound(
                $"Carrier '{command.CarrierId}' was not found.",
                "carrier.not_found");
        }

        if (!carrier.IsActive)
        {
            return Error.BusinessRule(
                $"Carrier '{carrier.Code}' is inactive.",
                "carrier.inactive");
        }

        string? sortingZoneName = null;
        if (command.SortingZoneId is Guid zoneId)
        {
            var zone = await db.SortingZones
                .AsNoTracking()
                .FirstOrDefaultAsync(z => z.Id == zoneId, cancellationToken);
            if (zone is null)
            {
                return Error.NotFound(
                    $"Sorting zone '{zoneId}' was not found.",
                    "sorting_zone.not_found");
            }

            sortingZoneName = zone.Name;
        }

        string? employeeName = null;
        if (command.EmployeeId is Guid employeeId)
        {
            var employee = await db.Employees
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == employeeId, cancellationToken);
            if (employee is null)
            {
                return Error.NotFound(
                    $"Employee '{employeeId}' was not found.",
                    "employee.not_found");
            }

            employeeName = $"{employee.FirstName} {employee.LastName}";
        }

        var trackingNumber = string.IsNullOrWhiteSpace(command.TrackingNumber)
            ? await numbers.NextTrackingNumberAsync(cancellationToken)
            : command.TrackingNumber.Trim().ToUpperInvariant();

        var trackingTaken = await db.Shipments.AnyAsync(s => s.TrackingNumber == trackingNumber, cancellationToken);
        if (trackingTaken)
        {
            return Error.Conflict(
                $"Tracking number '{trackingNumber}' is already in use.",
                "shipment.tracking_conflict");
        }

        var hasActive = await db.Shipments.AnyAsync(
            s => s.PackageId == package.Id && ActiveStatuses.Contains(s.Status),
            cancellationToken);
        if (hasActive)
        {
            return Error.Conflict(
                $"Package '{package.PackageNumber}' already has an active shipment.",
                "shipment.package_active_conflict");
        }

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        var shipmentId = Guid.NewGuid();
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
            Id = Guid.NewGuid(),
            ShipmentId = shipmentId,
            EmployeeId = command.EmployeeId,
            EventType = ShipmentEventType.Created,
            OccurredAtUtc = now,
            Notes = string.IsNullOrWhiteSpace(command.EventNotes) ? null : command.EventNotes.Trim(),
        };

        db.Shipments.Add(shipment);
        db.ShipmentEvents.Add(createdEvent);

        package.Status = PackageStatus.Shipped;
        var openPackages = await db.Packages.CountAsync(
            p => p.OrderId == package.OrderId &&
                 p.Id != package.Id &&
                 p.Status != PackageStatus.Shipped,
            cancellationToken);
        if (openPackages == 0)
        {
            package.Order.Status = OrderStatus.Shipped;
        }

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        await audit.WriteAsync(
            "Shipment",
            shipment.Id,
            "Created",
            $"Shipment {shipment.TrackingNumber} for {package.PackageNumber}",
            cancellationToken);
        await notifier.NotifyChangedAsync("Shipment", shipment.Id, "Created", cancellationToken);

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
