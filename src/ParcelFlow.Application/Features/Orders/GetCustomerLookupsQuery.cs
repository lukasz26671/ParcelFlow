using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;

namespace ParcelFlow.Application.Features.Orders;

public sealed record GetCustomerLookupsQuery : IQuery<IReadOnlyList<CustomerLookupDto>>;

public sealed class GetCustomerLookupsQueryHandler(IParcelFlowDbContext db)
    : IQueryHandler<GetCustomerLookupsQuery, IReadOnlyList<CustomerLookupDto>>
{
    public async Task<Result<IReadOnlyList<CustomerLookupDto>>> HandleAsync(
        GetCustomerLookupsQuery query,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var customers = await db.Customers
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.Name)
            .Select(c => new CustomerLookupDto(c.Id, c.Code, c.Name, c.Email))
            .ToListAsync(cancellationToken);

        return customers;
    }
}
