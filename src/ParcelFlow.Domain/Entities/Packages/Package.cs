using ParcelFlow.Domain.Common;
using ParcelFlow.Domain.Entities.Auditing;
using ParcelFlow.Domain.Entities.Employees;
using ParcelFlow.Domain.Entities.Exceptions;
using ParcelFlow.Domain.Entities.Orders;
using ParcelFlow.Domain.Entities.Shipments;
using ParcelFlow.Domain.Entities.Warehouse;
using ParcelFlow.Domain.Fulfillment;

namespace ParcelFlow.Domain.Entities.Packages;

public sealed class Package : AuditableEntity
{
    private Package()
    {
    }

    public PackageId Id { get; private set; }
    public string PackageNumber { get; private set; } = string.Empty;
    public OrderId OrderId { get; private set; }
    public PackageTypeId PackageTypeId { get; private set; }
    public PackingStationId PackingStationId { get; private set; }
    public EmployeeId PackedByEmployeeId { get; private set; }
    public PackageStatus Status { get; private set; } = PackageStatus.Created;
    public decimal? WeightKg { get; private set; }
    public DateTimeOffset? PackedAtUtc { get; private set; }
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    public Order Order { get; private set; } = null!;
    public PackageType PackageType { get; private set; } = null!;
    public PackingStation PackingStation { get; private set; } = null!;
    public Employee PackedByEmployee { get; private set; } = null!;
    public ICollection<PackageItem> Items { get; private set; } = new List<PackageItem>();
    public ICollection<Shipment> Shipments { get; private set; } = new List<Shipment>();
    public ICollection<ExceptionCase> ExceptionCases { get; private set; } = new List<ExceptionCase>();

    public static Package CreatePacked(
        string packageNumber,
        OrderId orderId,
        PackageTypeId packageTypeId,
        PackingStationId packingStationId,
        EmployeeId packedByEmployeeId,
        decimal? weightKg,
        DateTimeOffset packedAtUtc,
        PackageId? id = null) =>
        Create(
            packageNumber,
            orderId,
            packageTypeId,
            packingStationId,
            packedByEmployeeId,
            PackageStatus.Packed,
            weightKg,
            packedAtUtc,
            id);

    public static Package Create(
        string packageNumber,
        OrderId orderId,
        PackageTypeId packageTypeId,
        PackingStationId packingStationId,
        EmployeeId packedByEmployeeId,
        PackageStatus status,
        decimal? weightKg,
        DateTimeOffset? packedAtUtc,
        PackageId? id = null) =>
        new()
        {
            Id = id ?? PackageId.New(),
            PackageNumber = packageNumber,
            OrderId = orderId,
            PackageTypeId = packageTypeId,
            PackingStationId = packingStationId,
            PackedByEmployeeId = packedByEmployeeId,
            Status = status,
            WeightKg = weightKg,
            PackedAtUtc = packedAtUtc,
        };

    public void Rename(string packageNumber) => PackageNumber = packageNumber;

    public void SetStatus(PackageStatus status) => Status = status;

    public void UpdateFrom(Package source)
    {
        ArgumentNullException.ThrowIfNull(source);
        Rename(source.PackageNumber);
        SetStatus(source.Status);
    }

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
