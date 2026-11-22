namespace ParcelFlow.Application.Features.Exceptions;

public sealed record ExceptionCaseListItemDto(
    Guid Id,
    string CaseNumber,
    Guid? PackageId,
    string? PackageNumber,
    Guid? ShipmentId,
    string? TrackingNumber,
    Guid? AssignedEmployeeId,
    string? AssignedEmployeeName,
    string Status,
    string Reason,
    DateTimeOffset OpenedAtUtc,
    DateTimeOffset? ResolvedAtUtc);

public sealed record ExceptionCaseDetailDto(
    Guid Id,
    string CaseNumber,
    Guid? PackageId,
    string? PackageNumber,
    Guid? ShipmentId,
    string? TrackingNumber,
    Guid? AssignedEmployeeId,
    string? AssignedEmployeeName,
    string Status,
    string Reason,
    DateTimeOffset OpenedAtUtc,
    DateTimeOffset? ResolvedAtUtc);

public sealed record ShipmentLookupDto(Guid Id, string TrackingNumber, string PackageNumber);
