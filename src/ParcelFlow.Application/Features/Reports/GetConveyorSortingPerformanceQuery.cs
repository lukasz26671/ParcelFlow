using Microsoft.EntityFrameworkCore;
using ParcelFlow.Application.Abstractions;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Domain.Common;

namespace ParcelFlow.Application.Features.Reports;

public sealed record GetConveyorSortingPerformanceQuery(DateOnly FromDate, DateOnly ToDate)
    : IQuery<ConveyorSortingPerformanceReportDto>;
