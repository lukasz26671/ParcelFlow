using ParcelFlow.Domain.Ids;
namespace ParcelFlow.Application.Features.Exceptions;

public sealed record ExceptionCaseListItemDto(
    ExceptionCaseId Id,
    string CaseNumber,
    PackageId? PackageId,
    string? PackageNumber,
    ShipmentId? ShipmentId,
    string? TrackingNumber,
    EmployeeId? AssignedEmployeeId,
    string? AssignedEmployeeName,
    string Status,
    ExceptionReasonCodeId ExceptionReasonCodeId,
    string ReasonCode,
    string Reason,
    string? Notes,
    DateTimeOffset OpenedAtUtc,
    DateTimeOffset? ResolvedAtUtc);
