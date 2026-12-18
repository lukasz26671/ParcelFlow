namespace ParcelFlow.Application.Features.Numbering;

public sealed record DocumentNumberSeriesDto(
    string Series,
    int PeriodYear,
    long NextValue);
