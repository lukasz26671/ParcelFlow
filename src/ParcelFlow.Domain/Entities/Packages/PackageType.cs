using ParcelFlow.Domain.Entities.Auditing;

namespace ParcelFlow.Domain.Entities.Packages;

public sealed class PackageType : AuditableEntity
{
    private PackageType()
    {
    }

    public PackageTypeId Id { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public decimal LengthCm { get; private set; }
    public decimal WidthCm { get; private set; }
    public decimal HeightCm { get; private set; }
    public decimal MaxWeightKg { get; private set; }
    public bool IsActive { get; private set; } = true;

    public ICollection<Package> Packages { get; private set; } = new List<Package>();

    public static PackageType Create(
        string code,
        string name,
        decimal lengthCm,
        decimal widthCm,
        decimal heightCm,
        decimal maxWeightKg,
        bool isActive = true,
        PackageTypeId? id = null) =>
        new()
        {
            Id = id ?? PackageTypeId.New(),
            Code = code,
            Name = name,
            LengthCm = lengthCm,
            WidthCm = widthCm,
            HeightCm = heightCm,
            MaxWeightKg = maxWeightKg,
            IsActive = isActive,
        };

    public void UpdateDetails(
        string code,
        string name,
        decimal lengthCm,
        decimal widthCm,
        decimal heightCm,
        decimal maxWeightKg)
    {
        Code = code;
        Name = name;
        LengthCm = lengthCm;
        WidthCm = widthCm;
        HeightCm = heightCm;
        MaxWeightKg = maxWeightKg;
    }

    public void SetActive(bool isActive) => IsActive = isActive;

    public void UpdateFrom(PackageType source)
    {
        ArgumentNullException.ThrowIfNull(source);
        UpdateDetails(
            source.Code,
            source.Name,
            source.LengthCm,
            source.WidthCm,
            source.HeightCm,
            source.MaxWeightKg);
        SetActive(source.IsActive);
    }
}
