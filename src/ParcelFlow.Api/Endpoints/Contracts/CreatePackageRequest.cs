using ParcelFlow.Application.Features.Packages;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Api.Endpoints.Contracts;

public sealed record CreatePackageRequest(
    string? PackageNumber,
    OrderId OrderId,
    PackageTypeId PackageTypeId,
    PackingStationId PackingStationId,
    EmployeeId PackedByEmployeeId,
    decimal? WeightKg,
    IReadOnlyList<CreatePackageItemDto>? Items);
