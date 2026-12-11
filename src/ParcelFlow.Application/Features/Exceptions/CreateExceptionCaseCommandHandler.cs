using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Auditing;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Common.Numbering;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Application.Features.Exceptions;

public sealed class CreateExceptionCaseCommandHandler(
    IParcelFlowDbContext db,
    IDocumentNumberGenerator numbers,
    IAuditWriter audit,
    IOperationsNotifier notifier)
    : ICommandHandler<CreateExceptionCaseCommand, ExceptionCaseDetailDto>
{
    public async Task<Result<ExceptionCaseDetailDto>> HandleAsync(
        CreateExceptionCaseCommand command,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var reason = await db.ExceptionReasonCodes
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == command.ExceptionReasonCodeId, cancellationToken);
        if (reason is null)
        {
            return Error.NotFound(
                $"Powód wyjątku '{command.ExceptionReasonCodeId}' nie został znaleziony.",
                ErrorCodes.ExceptionReasonNotFound);
        }

        if (!reason.IsActive)
        {
            return Error.BusinessRule(
                $"Powód wyjątku '{reason.Code}' jest nieaktywny.",
                ErrorCodes.ExceptionReasonInactive);
        }

        string? packageNumber = null;
        if (command.PackageId is { } packageId)
        {
            var package = await db.Packages
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == packageId, cancellationToken);
            if (package is null)
            {
                return Error.NotFound(
                    $"Paczka '{packageId}' nie została znaleziona.",
                    ErrorCodes.PackageNotFound);
            }

            packageNumber = package.PackageNumber;
        }

        string? trackingNumber = null;
        if (command.ShipmentId is { } shipmentId)
        {
            var shipment = await db.Shipments
                .AsNoTracking()
                .Include(s => s.Package)
                .FirstOrDefaultAsync(s => s.Id == shipmentId, cancellationToken);
            if (shipment is null)
            {
                return Error.NotFound(
                    $"Wysyłka '{shipmentId}' nie została znaleziona.",
                    ErrorCodes.ShipmentNotFound);
            }

            if (command.PackageId is { } linkedPackageId && shipment.PackageId != linkedPackageId)
            {
                return Error.BusinessRule(
                    $"Wysyłka '{shipment.TrackingNumber}' nie należy do paczki '{packageNumber}'.",
                    ErrorCodes.ExceptionCasePackageShipmentMismatch);
            }

            trackingNumber = shipment.TrackingNumber;
            packageNumber ??= shipment.Package.PackageNumber;
        }

        string? employeeName = null;
        if (command.AssignedEmployeeId is { } employeeId)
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

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        var caseNumber = string.IsNullOrWhiteSpace(command.CaseNumber)
            ? await numbers.NextExceptionCaseNumberAsync(cancellationToken)
            : command.CaseNumber.Trim().ToUpperInvariant();

        if (await db.ExceptionCases.AnyAsync(c => c.CaseNumber == caseNumber, cancellationToken))
        {
            await transaction.RollbackAsync(cancellationToken);
            return Error.Conflict(
                $"Numer sprawy wyjątku '{caseNumber}' jest już używany.",
                ErrorCodes.ExceptionCaseNumberConflict);
        }

        var notes = string.IsNullOrWhiteSpace(command.Notes) ? null : command.Notes.Trim();
        var exceptionCase = new ExceptionCase
        {
            Id = ExceptionCaseId.New(),
            CaseNumber = caseNumber,
            PackageId = command.PackageId,
            ShipmentId = command.ShipmentId,
            AssignedEmployeeId = command.AssignedEmployeeId,
            ExceptionReasonCodeId = reason.Id,
            Status = ExceptionCaseStatus.Open,
            Reason = reason.Name,
            Notes = notes,
            OpenedAtUtc = DateTimeOffset.UtcNow,
        };

        db.ExceptionCases.Add(exceptionCase);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        await audit.WriteAsync(
            nameof(ExceptionCase),
            exceptionCase.Id.Value,
            nameof(AuditAction.Created),
            $"Exception {exceptionCase.CaseNumber} opened",
            cancellationToken);
        await notifier.NotifyChangedAsync(nameof(ExceptionCase), exceptionCase.Id.Value,
            nameof(AuditAction.Created),
            cancellationToken);

        return new ExceptionCaseDetailDto(
            exceptionCase.Id,
            exceptionCase.CaseNumber,
            exceptionCase.PackageId,
            packageNumber,
            exceptionCase.ShipmentId,
            trackingNumber,
            exceptionCase.AssignedEmployeeId,
            employeeName,
            exceptionCase.Status.ToString(),
            exceptionCase.ExceptionReasonCodeId,
            reason.Code,
            exceptionCase.Reason,
            exceptionCase.Notes,
            exceptionCase.OpenedAtUtc,
            exceptionCase.ResolvedAtUtc);
    }
}
