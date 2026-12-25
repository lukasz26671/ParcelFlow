using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;

namespace ParcelFlow.Application.Features.Customers;

public sealed class GetCustomerByIdQueryHandler(IParcelFlowDbContext db)
    : IQueryHandler<GetCustomerByIdQuery, CustomerDetailDto>
{
    public async Task<Result<CustomerDetailDto>> HandleAsync(
        GetCustomerByIdQuery query,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var customer = await db.Customers
            .AsNoTracking()
            .Where(c => c.Id == query.CustomerId)
            .Select(c => new CustomerDetailDto(
                c.Id,
                c.Code,
                c.Name,
                c.Email,
                c.Phone,
                c.AddressLine1,
                c.City,
                c.PostalCode,
                c.Country,
                c.IsActive,
                c.CreatedAtUtc!.Value,
                c.Orders.Count,
                c.Nip,
                c.ContactPerson))
            .FirstOrDefaultAsync(cancellationToken);

        if (customer is null)
        {
            return Error.NotFound(
                "Klient nie został znaleziony.",
                ErrorCodes.CustomerNotFound);
        }

        return customer;
    }
}