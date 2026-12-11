using ParcelFlow.Domain.Ids;
namespace ParcelFlow.Application.Features.Packages;

public sealed record PackageDetailDto(
    PackageId Id,
    string PackageNumber,
    OrderId OrderId,
    string OrderNumber,
    PackageTypeId PackageTypeId,
    string PackageTypeName,
    PackingStationId PackingStationId,
    string PackingStationName,
    EmployeeId PackedByEmployeeId,
    string PackedByEmployeeName,
    string Status,
    decimal? WeightKg,
    DateTimeOffset? PackedAtUtc,
    IReadOnlyList<PackageItemDto> Items);
