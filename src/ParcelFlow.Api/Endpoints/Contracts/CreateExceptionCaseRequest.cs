using ParcelFlow.Domain.Ids;
namespace ParcelFlow.Api.Endpoints.Contracts;

public sealed record CreateExceptionCaseRequest(
    string? CaseNumber,
    PackageId? PackageId,
    ShipmentId? ShipmentId,
    EmployeeId? AssignedEmployeeId,
    ExceptionReasonCodeId ExceptionReasonCodeId,
    string? Notes);
