namespace ParcelFlow.Application.Features.Packages;

public sealed record PackageListItemDto(
    Guid Id,
    string PackageNumber,
    Guid OrderId,
    string OrderNumber,
    string PackageTypeName,
    string PackingStationName,
    string PackedByEmployeeName,
    string Status,
    decimal? WeightKg,
    DateTimeOffset? PackedAtUtc,
    int ItemCount);

public sealed record PackageDetailDto(
    Guid Id,
    string PackageNumber,
    Guid OrderId,
    string OrderNumber,
    Guid PackageTypeId,
    string PackageTypeName,
    Guid PackingStationId,
    string PackingStationName,
    Guid PackedByEmployeeId,
    string PackedByEmployeeName,
    string Status,
    decimal? WeightKg,
    DateTimeOffset? PackedAtUtc,
    IReadOnlyList<PackageItemDto> Items);

public sealed record PackageItemDto(
    Guid Id,
    Guid OrderItemId,
    string ProductSku,
    string ProductName,
    int Quantity);

public sealed record CreatePackageItemDto(Guid OrderItemId, int Quantity);

public sealed record PackageTypeLookupDto(Guid Id, string Code, string Name);

public sealed record PackingStationLookupDto(Guid Id, string Code, string Name);

public sealed record EmployeeLookupDto(Guid Id, string EmployeeNumber, string DisplayName);
