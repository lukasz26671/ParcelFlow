namespace ParcelFlow.Application.Abstractions;

public sealed record PackageLabelModel(
    string PackageNumber,
    string OrderNumber,
    string CustomerName,
    string Status,
    decimal? WeightKg);
