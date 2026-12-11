using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;

namespace ParcelFlow.Application.Features.Packages;

public sealed class GetEmployeeLookupsQueryHandler(IParcelFlowDbContext db)
    : IQueryHandler<GetEmployeeLookupsQuery, IReadOnlyList<EmployeeLookupDto>>
{
    public async Task<Result<IReadOnlyList<EmployeeLookupDto>>> HandleAsync(
        GetEmployeeLookupsQuery query,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var employees = await db.Employees
            .AsNoTracking()
            .Where(e => e.IsActive)
            .OrderBy(e => e.EmployeeNumber)
            .Select(e => new EmployeeLookupDto(
                e.Id,
                e.EmployeeNumber,
                e.FirstName + " " + e.LastName))
            .ToListAsync(cancellationToken);

        return employees;
    }
}
