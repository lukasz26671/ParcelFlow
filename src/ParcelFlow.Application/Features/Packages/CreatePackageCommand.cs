using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Application.Features.Packages;

public sealed record CreatePackageCommand(
    string? PackageNumber,
    OrderId OrderId,
    PackageTypeId PackageTypeId,
    PackingStationId PackingStationId,
    EmployeeId PackedByEmployeeId,
    decimal? WeightKg,
    IReadOnlyList<CreatePackageItemDto> Items) : ICommand<PackageDetailDto>;
