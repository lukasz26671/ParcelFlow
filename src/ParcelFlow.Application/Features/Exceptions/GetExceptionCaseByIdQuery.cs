using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Application.Features.Exceptions;

public sealed record GetExceptionCaseByIdQuery(ExceptionCaseId ExceptionCaseId) : IQuery<ExceptionCaseDetailDto>;
