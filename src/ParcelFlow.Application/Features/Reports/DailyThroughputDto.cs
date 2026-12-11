namespace ParcelFlow.Application.Features.Reports;

public sealed record DailyThroughputDto(DateOnly Day, int OrdersReceived, int PackagesPacked);
