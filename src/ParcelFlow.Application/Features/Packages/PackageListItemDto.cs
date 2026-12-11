using ParcelFlow.Domain.Ids;
namespace ParcelFlow.Application.Features.Packages;

public sealed record PackageListItemDto(
    PackageId Id,
    string PackageNumber,
    OrderId OrderId,
    string OrderNumber,
    string PackageTypeName,
    string PackingStationName,
    string PackedByEmployeeName,
    string Status,
    decimal? WeightKg,
    DateTimeOffset? PackedAtUtc,
    int ItemCount);
