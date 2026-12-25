using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Common.Numbering;
using ParcelFlow.Application.Common.Validation;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Ids;
using ParcelFlow.Application.Common.Auditing;
using ParcelFlow.Domain.Entities.Customers;

namespace ParcelFlow.Application.Features.Customers;

public sealed class CreateCustomerCommandHandler(
    IParcelFlowDbContext db,
    IDocumentNumberGenerator numbers,
    IAuditWriter audit,
    IOperationsNotifier notifier)
    : ICommandHandler<CreateCustomerCommand, CustomerDetailDto>
{
    public async Task<Result<CustomerDetailDto>> HandleAsync(
        CreateCustomerCommand command,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        var code = string.IsNullOrWhiteSpace(command.Code)
            ? await numbers.NextCustomerCodeAsync(cancellationToken)
            : command.Code.Trim().ToUpperInvariant();

        if (await db.Customers.AnyAsync(c => c.Code == code, cancellationToken))
        {
            await transaction.RollbackAsync(cancellationToken);
            return Error.Conflict(
                $"Kod klienta '{code}' jest już używany.",
                ErrorCodes.CustomerCodeConflict);
        }

        var customer = Customer.Create(
            code,
            command.Name.Trim(),
            NormalizeOptional(command.Email),
            NormalizePhone(command.Phone, command.Country),
            NormalizeOptional(command.AddressLine1),
            NormalizeOptional(command.City),
            NormalizeOptional(command.PostalCode),
            NormalizeOptional(command.Country),
            command.IsActive,
            DateTimeOffset.UtcNow,
            nip: command.Nip,
            contactPerson: command.ContactPerson);

        db.Customers.Add(customer);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        await audit.WriteAsync(
            nameof(Customer),
            customer.Id.Value,
            nameof(AuditAction.Created),
            $"Customer {customer.Code} created",
            cancellationToken);
        await notifier.NotifyChangedAsync(nameof(Customer), customer.Id.Value, nameof(AuditAction.Created), cancellationToken);

        return new CustomerDetailDto(
            customer.Id,
            customer.Code,
            customer.Name,
            customer.Email,
            customer.Phone,
            customer.AddressLine1,
            customer.City,
            customer.PostalCode,
            customer.Country,
            customer.IsActive,
            customer.CreatedAtUtc!.Value,
            0,
            customer.Nip,
            customer.ContactPerson);
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static string? NormalizePhone(string? value, string? country) =>
        PhoneNumberNormalizer.TryNormalize(value, country, out var normalized) ? normalized : null;
}
