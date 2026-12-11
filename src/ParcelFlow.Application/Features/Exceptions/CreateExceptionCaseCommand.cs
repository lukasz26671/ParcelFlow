using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Auditing;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Common.Numbering;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Application.Features.Exceptions;

public sealed record CreateExceptionCaseCommand(
    string? CaseNumber,
    PackageId? PackageId,
    ShipmentId? ShipmentId,
    EmployeeId? AssignedEmployeeId,
    ExceptionReasonCodeId ExceptionReasonCodeId,
    string? Notes) : ICommand<ExceptionCaseDetailDto>;
