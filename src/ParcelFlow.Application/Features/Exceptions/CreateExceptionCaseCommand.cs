using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Common.Numbering;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;

namespace ParcelFlow.Application.Features.Exceptions;

public sealed record CreateExceptionCaseCommand(
    string? CaseNumber,
    Guid? PackageId,
    Guid? ShipmentId,
    Guid? AssignedEmployeeId,
    string Reason) : ICommand<ExceptionCaseDetailDto>;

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

        string? packageNumber = null;
        if (command.PackageId is Guid packageId)
        {
            var package = await db.Packages
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == packageId, cancellationToken);
            if (package is null)
            {
                return Error.NotFound(
                    $"Package '{packageId}' was not found.",
                    "package.not_found");
            }

            packageNumber = package.PackageNumber;
        }

        string? trackingNumber = null;
        if (command.ShipmentId is Guid shipmentId)
        {
            var shipment = await db.Shipments
                .AsNoTracking()
                .Include(s => s.Package)
                .FirstOrDefaultAsync(s => s.Id == shipmentId, cancellationToken);
            if (shipment is null)
            {
                return Error.NotFound(
                    $"Shipment '{shipmentId}' was not found.",
                    "shipment.not_found");
            }

            trackingNumber = shipment.TrackingNumber;
            packageNumber ??= shipment.Package.PackageNumber;
        }

        string? employeeName = null;
        if (command.AssignedEmployeeId is Guid employeeId)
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

        var caseNumber = string.IsNullOrWhiteSpace(command.CaseNumber)
            ? await numbers.NextExceptionCaseNumberAsync(cancellationToken)
            : command.CaseNumber.Trim().ToUpperInvariant();

        var numberTaken = await db.ExceptionCases.AnyAsync(c => c.CaseNumber == caseNumber, cancellationToken);
        if (numberTaken)
        {
            return Error.Conflict(
                $"Exception case number '{caseNumber}' is already in use.",
                "exception_case.number_conflict");
        }

        var exceptionCase = new ExceptionCase
        {
            Id = Guid.NewGuid(),
            CaseNumber = caseNumber,
            PackageId = command.PackageId,
            ShipmentId = command.ShipmentId,
            AssignedEmployeeId = command.AssignedEmployeeId,
            Status = ExceptionCaseStatus.Open,
            Reason = command.Reason.Trim(),
            OpenedAtUtc = DateTimeOffset.UtcNow,
        };

        db.ExceptionCases.Add(exceptionCase);
        await db.SaveChangesAsync(cancellationToken);

        await audit.WriteAsync(
            "ExceptionCase",
            exceptionCase.Id,
            "Created",
            $"Exception {exceptionCase.CaseNumber} opened",
            cancellationToken);
        await notifier.NotifyChangedAsync("ExceptionCase", exceptionCase.Id, "Created", cancellationToken);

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
            exceptionCase.Reason,
            exceptionCase.OpenedAtUtc,
            exceptionCase.ResolvedAtUtc);
    }
}
