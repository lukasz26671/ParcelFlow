using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Auditing;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Common.Validation;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Entities.Customers;

namespace ParcelFlow.Application.Features.Customers;

public sealed class UpdateCustomerCommandHandler(
    IParcelFlowDbContext db,
    IAuditWriter audit,
    IOperationsNotifier notifier)
    : ICommandHandler<UpdateCustomerCommand, CustomerDetailDto>
{
    public async Task<Result<CustomerDetailDto>> HandleAsync(
        UpdateCustomerCommand command,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var customer = await db.Customers
            .FirstOrDefaultAsync(c => c.Id == command.CustomerId, cancellationToken);

        if (customer is null)
        {
            return Error.NotFound(
                "Klient nie został znaleziony.",
                ErrorCodes.CustomerNotFound);
        }

        var code = string.IsNullOrWhiteSpace(command.Code)
            ? customer.Code
            : command.Code.Trim().ToUpperInvariant();

        if (code != customer.Code &&
            await db.Customers.AnyAsync(c => c.Code == code && c.Id != customer.Id, cancellationToken))
        {
            return Error.Conflict(
                $"Kod klienta '{code}' jest już używany.",
                ErrorCodes.CustomerCodeConflict);
        }

        customer.UpdateProfile(
            code,
            command.Name.Trim(),
            NormalizeOptional(command.Email),
            NormalizePhone(command.Phone, command.Country),
            NormalizeOptional(command.AddressLine1),
            NormalizeOptional(command.City),
            NormalizeOptional(command.PostalCode),
            NormalizeOptional(command.Country),
            command.Nip,
            command.ContactPerson);
        customer.SetActive(command.IsActive);

        await db.SaveChangesAsync(cancellationToken);

        await audit.WriteAsync(
            nameof(Customer),
            customer.Id.Value,
            nameof(AuditAction.Updated),
            $"Customer {customer.Code} updated",
            cancellationToken);
        await notifier.NotifyChangedAsync(nameof(Customer), customer.Id.Value, nameof(AuditAction.Updated), cancellationToken);

        var orderCount = await db.Orders.CountAsync(o => o.CustomerId == customer.Id, cancellationToken);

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
            orderCount,
            customer.Nip,
            customer.ContactPerson);
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static string? NormalizePhone(string? value, string? country) =>
        PhoneNumberNormalizer.TryNormalize(value, country, out var normalized) ? normalized : null;
}