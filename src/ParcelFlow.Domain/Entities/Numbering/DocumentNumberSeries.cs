namespace ParcelFlow.Domain.Entities.Numbering;

/// <summary>
/// Per-series counter for business document numbers
/// <see cref="NextValue"/> is the next value to allocate (gaps allowed after rollback)
/// </summary>
public sealed class DocumentNumberSeries
{
    private DocumentNumberSeries()
    {
    }

    public string Series { get; private set; } = string.Empty;

    /// <summary>Calendar year for yearly series; 0 for non-yearly (customer codes)</summary>
    public int PeriodYear { get; private set; }

    public long NextValue { get; private set; }

    public static DocumentNumberSeries Create(string series, int periodYear, long nextValue) =>
        new()
        {
            Series = series,
            PeriodYear = periodYear,
            NextValue = nextValue,
        };

    public void EnsureNextValueAtLeast(long nextValue)
    {
        if (NextValue < nextValue)
        {
            NextValue = nextValue;
        }
    }
}
