using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Fulfillment;
using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Domain.Entities;

public sealed class Package
{
    public PackageId Id { get; set; }
    public required string PackageNumber { get; set; }
    public OrderId OrderId { get; set; }
    public PackageTypeId PackageTypeId { get; set; }
    public PackingStationId PackingStationId { get; set; }
    public EmployeeId PackedByEmployeeId { get; set; }
    public PackageStatus Status { get; set; } = PackageStatus.Created;
    public decimal? WeightKg { get; set; }
    public DateTimeOffset? PackedAtUtc { get; set; }
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    public Order Order { get; set; } = null!;
    public PackageType PackageType { get; set; } = null!;
    public PackingStation PackingStation { get; set; } = null!;
    public Employee PackedByEmployee { get; set; } = null!;
    public ICollection<PackageItem> Items { get; set; } = new List<PackageItem>();
    public ICollection<Shipment> Shipments { get; set; } = new List<Shipment>();
    public ICollection<ExceptionCase> ExceptionCases { get; set; } = new List<ExceptionCase>();

    public Result<Package> CompleteSorting()
    {
        if (!FulfillmentRules.CanSortPackage(Status))
        {
            return Error.BusinessRule(
                FulfillmentRules.SortPackageBlockedReason(Status),
                ErrorCodes.PackageSortNotAllowed);
        }

        Status = PackageStatus.ReadyForHandover;
        return this;
    }

    public Result<Package> MarkShipped()
    {
        if (!FulfillmentRules.CanShipPackage(Status))
        {
            return Error.BusinessRule(
                FulfillmentRules.ShipPackageBlockedReason(Status),
                ErrorCodes.PackageShipNotAllowed);
        }

        Status = PackageStatus.Shipped;
        return this;
    }
}
