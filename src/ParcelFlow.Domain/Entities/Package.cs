namespace ParcelFlow.Domain.Entities;

public sealed class Package
{
    public Guid Id { get; set; }
    public required string PackageNumber { get; set; }
    public Guid OrderId { get; set; }
    public Guid PackageTypeId { get; set; }
    public Guid PackingStationId { get; set; }
    public Guid PackedByEmployeeId { get; set; }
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
}
