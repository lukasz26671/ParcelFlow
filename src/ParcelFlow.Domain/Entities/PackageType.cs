using ParcelFlow.Domain.Ids;

namespace ParcelFlow.Domain.Entities;

public sealed class PackageType
{
    public PackageTypeId Id { get; set; }
    public required string Code { get; set; }
    public required string Name { get; set; }
    public decimal LengthCm { get; set; }
    public decimal WidthCm { get; set; }
    public decimal HeightCm { get; set; }
    public decimal MaxWeightKg { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Package> Packages { get; set; } = new List<Package>();
}
