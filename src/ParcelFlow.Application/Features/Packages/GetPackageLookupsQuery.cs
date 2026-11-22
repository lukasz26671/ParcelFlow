using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;

namespace ParcelFlow.Application.Features.Packages;

public sealed record GetPackageTypeLookupsQuery : IQuery<IReadOnlyList<PackageTypeLookupDto>>;

public sealed class GetPackageTypeLookupsQueryHandler(IParcelFlowDbContext db)
    : IQueryHandler<GetPackageTypeLookupsQuery, IReadOnlyList<PackageTypeLookupDto>>
{
    public async Task<Result<IReadOnlyList<PackageTypeLookupDto>>> HandleAsync(
        GetPackageTypeLookupsQuery query,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var types = await db.PackageTypes
            .AsNoTracking()
            .OrderBy(t => t.Code)
            .Select(t => new PackageTypeLookupDto(t.Id, t.Code, t.Name))
            .ToListAsync(cancellationToken);

        return types;
    }
}

public sealed record GetPackingStationLookupsQuery : IQuery<IReadOnlyList<PackingStationLookupDto>>;

public sealed class GetPackingStationLookupsQueryHandler(IParcelFlowDbContext db)
    : IQueryHandler<GetPackingStationLookupsQuery, IReadOnlyList<PackingStationLookupDto>>
{
    public async Task<Result<IReadOnlyList<PackingStationLookupDto>>> HandleAsync(
        GetPackingStationLookupsQuery query,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var stations = await db.PackingStations
            .AsNoTracking()
            .Where(s => s.IsActive)
            .OrderBy(s => s.Code)
            .Select(s => new PackingStationLookupDto(s.Id, s.Code, s.Name))
            .ToListAsync(cancellationToken);

        return stations;
    }
}

public sealed record GetEmployeeLookupsQuery : IQuery<IReadOnlyList<EmployeeLookupDto>>;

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
