using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Common.Numbering;
using ParcelFlow.Application.Common.Workflow;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;

namespace ParcelFlow.Application.Features.Packages;

public sealed record CreatePackageCommand(
    string? PackageNumber,
    Guid OrderId,
    Guid PackageTypeId,
    Guid PackingStationId,
    Guid PackedByEmployeeId,
    decimal? WeightKg,
    IReadOnlyList<CreatePackageItemDto> Items) : ICommand<PackageDetailDto>;

public sealed class CreatePackageCommandHandler(
    IParcelFlowDbContext db,
    IDocumentNumberGenerator numbers,
    IAuditWriter audit,
    IOperationsNotifier notifier)
    : ICommandHandler<CreatePackageCommand, PackageDetailDto>
{
    public async Task<Result<PackageDetailDto>> HandleAsync(
        CreatePackageCommand command,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var order = await db.Orders
            .Include(o => o.Items)
            .ThenInclude(i => i.Product)
            .Include(o => o.Packages)
            .ThenInclude(p => p.Items)
            .FirstOrDefaultAsync(o => o.Id == command.OrderId, cancellationToken);

        if (order is null)
        {
            return Error.NotFound(
                $"Order '{command.OrderId}' was not found.",
                "order.not_found");
        }

        if (!FulfillmentRules.CanPackOrder(order.Status))
        {
            return Error.BusinessRule(
                FulfillmentRules.PackOrderBlockedReason(order.Status),
                "order.pack_not_allowed");
        }

        var packageType = await db.PackageTypes
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == command.PackageTypeId, cancellationToken);
        if (packageType is null)
        {
            return Error.NotFound(
                $"Package type '{command.PackageTypeId}' was not found.",
                "package_type.not_found");
        }

        var station = await db.PackingStations
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == command.PackingStationId, cancellationToken);
        if (station is null)
        {
            return Error.NotFound(
                $"Packing station '{command.PackingStationId}' was not found.",
                "packing_station.not_found");
        }

        if (!station.IsActive)
        {
            return Error.BusinessRule(
                $"Packing station '{station.Code}' is inactive.",
                "packing_station.inactive");
        }

        var employee = await db.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == command.PackedByEmployeeId, cancellationToken);
        if (employee is null)
        {
            return Error.NotFound(
                $"Employee '{command.PackedByEmployeeId}' was not found.",
                "employee.not_found");
        }

        if (!employee.IsActive)
        {
            return Error.BusinessRule(
                $"Employee '{employee.EmployeeNumber}' is inactive.",
                "employee.inactive");
        }

        var packageNumber = string.IsNullOrWhiteSpace(command.PackageNumber)
            ? await numbers.NextPackageNumberAsync(cancellationToken)
            : command.PackageNumber.Trim().ToUpperInvariant();

        var numberTaken = await db.Packages.AnyAsync(p => p.PackageNumber == packageNumber, cancellationToken);
        if (numberTaken)
        {
            return Error.Conflict(
                $"Package number '{packageNumber}' is already in use.",
                "package.number_conflict");
        }

        var orderItemsById = order.Items.ToDictionary(i => i.Id);
        foreach (var item in command.Items)
        {
            if (!orderItemsById.TryGetValue(item.OrderItemId, out var orderItem))
            {
                return Error.NotFound(
                    $"Order item '{item.OrderItemId}' was not found on order '{order.OrderNumber}'.",
                    "order_item.not_found");
            }

            if (item.Quantity > orderItem.Quantity)
            {
                return Error.BusinessRule(
                    $"Quantity for '{orderItem.Product.Sku}' exceeds the ordered quantity ({orderItem.Quantity}).",
                    "package_item.quantity_exceeds_order");
            }
        }

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        var packageId = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;
        var packageItems = command.Items.Select(item => new PackageItem
        {
            Id = Guid.NewGuid(),
            PackageId = packageId,
            OrderItemId = item.OrderItemId,
            Quantity = item.Quantity,
        }).ToList();

        var package = new Package
        {
            Id = packageId,
            PackageNumber = packageNumber,
            OrderId = order.Id,
            PackageTypeId = packageType.Id,
            PackingStationId = station.Id,
            PackedByEmployeeId = employee.Id,
            Status = PackageStatus.Packed,
            WeightKg = command.WeightKg,
            PackedAtUtc = now,
        };

        db.Packages.Add(package);
        db.PackageItems.AddRange(packageItems);

        // Advance order: Received → Packing; fully covered lines → Packed.
        if (order.Status == OrderStatus.Received)
        {
            order.Status = OrderStatus.Packing;
        }

        var packedByOrderItem = order.Packages
            .SelectMany(p => p.Items)
            .Concat(packageItems)
            .GroupBy(i => i.OrderItemId)
            .ToDictionary(g => g.Key, g => g.Sum(i => i.Quantity));

        var fullyPacked = order.Items.All(item =>
            packedByOrderItem.TryGetValue(item.Id, out var packed) && packed >= item.Quantity);
        if (fullyPacked)
        {
            order.Status = OrderStatus.Packed;
        }

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        await audit.WriteAsync(
            "Package",
            package.Id,
            "Created",
            $"Package {package.PackageNumber} packed for {order.OrderNumber}",
            cancellationToken);
        await notifier.NotifyChangedAsync("Package", package.Id, "Created", cancellationToken);

        return new PackageDetailDto(
            package.Id,
            package.PackageNumber,
            order.Id,
            order.OrderNumber,
            packageType.Id,
            packageType.Name,
            station.Id,
            station.Name,
            employee.Id,
            $"{employee.FirstName} {employee.LastName}",
            package.Status.ToString(),
            package.WeightKg,
            package.PackedAtUtc,
            packageItems.Select(pi =>
            {
                var orderItem = orderItemsById[pi.OrderItemId];
                return new PackageItemDto(
                    pi.Id,
                    pi.OrderItemId,
                    orderItem.Product.Sku,
                    orderItem.Product.Name,
                    pi.Quantity);
            }).ToArray());
    }
}
