using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities;

namespace ParcelFlow.Application.Features.Reports;

public sealed record GetExceptionSlaOverviewQuery(DateOnly FromDate, DateOnly ToDate, int SlaHours = 24)
    : IQuery<ExceptionSlaOverviewReportDto>;
