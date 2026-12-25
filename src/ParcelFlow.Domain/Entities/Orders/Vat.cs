namespace ParcelFlow.Domain.Entities.Orders;

public readonly record struct Vat
{
    public int Value { get; }

    public Vat() => Value = 0;
    private Vat(int value) => Value = value;

    /// <summary>23%</summary>
    public static Vat Standard => new(23);
    /// <summary>8%</summary>
    public static Vat Reduced8 => new(8);
    /// <summary>5%</summary>
    public static Vat Reduced5 => new(5);

    /// <summary>0%</summary>
    public static Vat Zero => new();
    /// <summary>0%</summary>
    public static Vat Exempt => Zero;
    /// <summary>0%</summary>
    public static Vat NotApplicable => Zero;

    public static Vat FromValue(int value) => value switch
    {
        0 => Zero,
        5 => Reduced5,
        8 => Reduced8,
        23 => Standard,
        _ => throw new ArgumentOutOfRangeException(nameof(value), value, "Unsupported VAT rate."),
    };

    public static implicit operator int(Vat vat) => vat.Value;
    public static implicit operator decimal(Vat vat) => Convert.ToDecimal(vat.Value);
}
