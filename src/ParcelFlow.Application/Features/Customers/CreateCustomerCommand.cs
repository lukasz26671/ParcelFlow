using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Common.Numbering;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;

namespace ParcelFlow.Application.Features.Customers;

public sealed record CreateCustomerCommand(
    string? Code,
    string Name,
    string? Email,
    string? Phone,
    string? AddressLine1,
    string? City,
    string? PostalCode,
    string? Country,
    bool IsActive) : ICommand<CustomerDetailDto>;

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

        var code = string.IsNullOrWhiteSpace(command.Code)
            ? await numbers.NextCustomerCodeAsync(cancellationToken)
            : command.Code.Trim().ToUpperInvariant();

        var codeTaken = await db.Customers.AnyAsync(c => c.Code == code, cancellationToken);
        if (codeTaken)
        {
            return Error.Conflict(
                $"Customer code '{code}' is already in use.",
                "customer.code_conflict");
        }

        var customer = new Customer
        {
            Id = Guid.NewGuid(),
            Code = code,
            Name = command.Name.Trim(),
            Email = NormalizeOptional(command.Email),
            Phone = NormalizeOptional(command.Phone),
            AddressLine1 = NormalizeOptional(command.AddressLine1),
            City = NormalizeOptional(command.City),
            PostalCode = NormalizeOptional(command.PostalCode),
            Country = NormalizeOptional(command.Country),
            IsActive = command.IsActive,
            CreatedAtUtc = DateTimeOffset.UtcNow,
        };

        db.Customers.Add(customer);
        await db.SaveChangesAsync(cancellationToken);

        await audit.WriteAsync(
            "Customer",
            customer.Id,
            "Created",
            $"Customer {customer.Code} created",
            cancellationToken);
        await notifier.NotifyChangedAsync("Customer", customer.Id, "Created", cancellationToken);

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
            customer.CreatedAtUtc,
            0);
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
