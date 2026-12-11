using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Auditing;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Application.Features.Exceptions;

public sealed record ResolveExceptionCaseCommand(ExceptionCaseId ExceptionCaseId) : ICommand<ExceptionCaseDetailDto>;
