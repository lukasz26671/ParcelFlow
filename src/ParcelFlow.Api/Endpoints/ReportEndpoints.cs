using System.Globalization;
using System.Text;
using ParcelFlow.Api.ErrorHandling;
using ParcelFlow.Application.Authorization;
using ParcelFlow.Application.Common.Cqrs;
using ParcelFlow.Application.Features.Reports;
using ParcelFlow.Domain.Common;

namespace ParcelFlow.Api.Endpoints;

public sealed class ReportEndpoints : IEndpointMapper
{
    public void Map(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/reports").WithTags("Reports");

        group.MapGet("/fulfillment", async (
            DateOnly? from,
            DateOnly? to,
            IMediator mediator,
            HttpContext context,
            CancellationToken cancellationToken) =>
        {
            var (fromDate, toDate) = NormalizeRange(from, to);
            return ProblemDetailsMapper.Respond(
                context,
                await mediator.Query(new GetFulfillmentPerformanceQuery(fromDate, toDate), cancellationToken),
                Results.Ok);
        })
            .RequireAuthorization(Permissions.ReportsRead);

        group.MapGet("/packing-stations", async (
            DateOnly? from,
            DateOnly? to,
            IMediator mediator,
            HttpContext context,
            CancellationToken cancellationToken) =>
        {
            var (fromDate, toDate) = NormalizeRange(from, to);
            return ProblemDetailsMapper.Respond(
                context,
                await mediator.Query(new GetPackingStationAnalyticsQuery(fromDate, toDate), cancellationToken),
                Results.Ok);
        })
            .RequireAuthorization(Permissions.ReportsRead);

        group.MapGet("/conveyor-sorting", async (
            DateOnly? from,
            DateOnly? to,
            IMediator mediator,
            HttpContext context,
            CancellationToken cancellationToken) =>
        {
            var (fromDate, toDate) = NormalizeRange(from, to);
            return ProblemDetailsMapper.Respond(
                context,
                await mediator.Query(new GetConveyorSortingPerformanceQuery(fromDate, toDate), cancellationToken),
                Results.Ok);
        })
            .RequireAuthorization(Permissions.ReportsRead);

        group.MapGet("/exceptions-sla", async (
            DateOnly? from,
            DateOnly? to,
            int? slaHours,
            IMediator mediator,
            HttpContext context,
            CancellationToken cancellationToken) =>
        {
            var (fromDate, toDate) = NormalizeRange(from, to);
            return ProblemDetailsMapper.Respond(
                context,
                await mediator.Query(
                    new GetExceptionSlaOverviewQuery(fromDate, toDate, slaHours ?? 24),
                    cancellationToken),
                Results.Ok);
        })
            .RequireAuthorization(Permissions.ReportsRead);

        group.MapGet("/fulfillment/export.csv", async (
            DateOnly? from,
            DateOnly? to,
            IMediator mediator,
            HttpContext context,
            CancellationToken cancellationToken) =>
        {
            var (fromDate, toDate) = NormalizeRange(from, to);
            var result = await mediator.Query(new GetFulfillmentPerformanceQuery(fromDate, toDate), cancellationToken);
            return result switch
            {
                FulfillmentPerformanceReportDto report => Results.File(
                    Encoding.UTF8.GetBytes(BuildFulfillmentCsv(report)),
                    "text/csv",
                    $"fulfillment-{fromDate:yyyyMMdd}-{toDate:yyyyMMdd}.csv"),
                Error error => ProblemDetailsMapper.Map(context, error),
                _ => Results.Problem(statusCode: 500),
            };
        })
            .RequireAuthorization(Permissions.ReportsRead);
    }

    private static string BuildFulfillmentCsv(FulfillmentPerformanceReportDto report)
    {
        var sb = new StringBuilder();
        sb.AppendLine("day,ordersReceived,packagesPacked");
        foreach (var row in report.ThroughputByDay)
        {
            sb.Append(CultureInfo.InvariantCulture, $"{row.Day:yyyy-MM-dd},");
            sb.Append(CultureInfo.InvariantCulture, $"{row.OrdersReceived},");
            sb.AppendLine(CultureInfo.InvariantCulture, $"{row.PackagesPacked}");
        }

        return sb.ToString();
    }

    private static (DateOnly From, DateOnly To) NormalizeRange(DateOnly? from, DateOnly? to)
    {
        var toDate = to ?? DateOnly.FromDateTime(DateTime.UtcNow);
        var fromDate = from ?? toDate.AddDays(-30);
        return (fromDate, toDate);
    }
}
