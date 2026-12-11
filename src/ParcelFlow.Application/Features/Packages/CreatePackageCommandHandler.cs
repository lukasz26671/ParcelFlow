using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Auditing;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Common.Numbering;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Fulfillment;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Application.Features.Packages;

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
                $"Zamówienie '{command.OrderId}' nie zostało znalezione.",
                ErrorCodes.OrderNotFound);
        }

        if (!FulfillmentRules.CanPackOrder(order.Status))
        {
            return Error.BusinessRule(
                FulfillmentRules.PackOrderBlockedReason(order.Status),
                ErrorCodes.OrderPackNotAllowed);
        }

        var packageType = await db.PackageTypes
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == command.PackageTypeId, cancellationToken);

        if (packageType is null)
        {
            return Error.NotFound(
                $"Typ paczki '{command.PackageTypeId}' nie został znaleziony.",
                ErrorCodes.PackageTypeNotFound);
        }

        if (!packageType.IsActive)
        {
            return Error.BusinessRule(
                $"Typ paczki '{packageType.Code}' jest nieaktywny.",
                ErrorCodes.PackageTypeInactive);
        }

        if (command.WeightKg is decimal weightKg && weightKg > packageType.MaxWeightKg)
        {
            return Error.BusinessRule(
                $"Waga {weightKg:0.###} kg przekracza limit typu paczki '{packageType.Code}' wynoszący {packageType.MaxWeightKg:0.###} kg.",
                ErrorCodes.PackageWeightExceedsType);
        }

        var station = await db.PackingStations
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == command.PackingStationId, cancellationToken);
        if (station is null)
        {
            return Error.NotFound(
                $"Stanowisko pakowania '{command.PackingStationId}' nie zostało znalezione.",
                ErrorCodes.PackingStationNotFound);
        }

        if (!station.IsActive)
        {
            return Error.BusinessRule(
                $"Stanowisko pakowania '{station.Code}' jest nieaktywne.",
                ErrorCodes.PackingStationInactive);
        }

        var employee = await db.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == command.PackedByEmployeeId, cancellationToken);
        if (employee is null)
        {
            return Error.NotFound(
                $"Pracownik '{command.PackedByEmployeeId}' nie został znaleziony.",
                ErrorCodes.EmployeeNotFound);
        }

        if (!employee.IsActive)
        {
            return Error.BusinessRule(
                $"Pracownik '{employee.EmployeeNumber}' jest nieaktywny.",
                ErrorCodes.EmployeeInactive);
        }

        var orderItemsById = order.Items.ToDictionary(i => i.Id);
        foreach (var item in command.Items)
        {
            if (!orderItemsById.TryGetValue(item.OrderItemId, out var orderItem))
            {
                return Error.NotFound(
                    $"Pozycja zamówienia '{item.OrderItemId}' nie została znaleziona w zamówieniu '{order.OrderNumber}'.",
                    ErrorCodes.OrderItemNotFound);
            }

            if (item.Quantity > orderItem.Quantity)
            {
                return Error.BusinessRule(
                    $"Ilość dla '{orderItem.Product.Sku}' przekracza zamówioną ilość ({orderItem.Quantity}).",
                    ErrorCodes.PackageItemQuantityExceedsOrder);
            }
        }

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        var packageNumber = string.IsNullOrWhiteSpace(command.PackageNumber)
            ? await numbers.NextPackageNumberAsync(cancellationToken)
            : command.PackageNumber.Trim().ToUpperInvariant();

        if (await db.Packages.AnyAsync(p => p.PackageNumber == packageNumber, cancellationToken))
        {
            await transaction.RollbackAsync(cancellationToken);
            return Error.Conflict(
                $"Numer paczki '{packageNumber}' jest już używany.",
                ErrorCodes.PackageNumberConflict);
        }

        var packageId = PackageId.New();
        var now = DateTimeOffset.UtcNow;
        var packageItems = command.Items.Select(item => new PackageItem
        {
            Id = PackageItemId.New(),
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

        var packedByOrderItem = order.Packages
            .SelectMany(p => p.Items)
            .Concat(packageItems)
            .GroupBy(i => i.OrderItemId)
            .ToDictionary(g => g.Key, g => g.Sum(i => i.Quantity));

        if (order.ApplyPackingProgress(packedByOrderItem) is Error packingError)
        {
            await transaction.RollbackAsync(cancellationToken);
            return packingError;
        }

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        await audit.WriteAsync(
            nameof(Package),
            package.Id.Value,
            nameof(AuditAction.Created),
            $"Package {package.PackageNumber} packed for {order.OrderNumber}",
            cancellationToken);
        await notifier.NotifyChangedAsync(nameof(Package), package.Id.Value,
            nameof(AuditAction.Created),
            cancellationToken);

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
