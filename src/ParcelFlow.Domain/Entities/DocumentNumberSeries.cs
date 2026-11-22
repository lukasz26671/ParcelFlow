namespace ParcelFlow.Domain.Entities;

/// <summary>
/// Per-series counter for business document numbers.
/// <see cref="NextValue"/> is the next value to allocate (gaps allowed after rollback).
/// </summary>
public sealed class DocumentNumberSeries
{
    public string Series { get; set; } = string.Empty;

    /// <summary>Calendar year for yearly series; 0 for non-yearly (e.g. customer codes).</summary>
    public int PeriodYear { get; set; }

    public long NextValue { get; set; }
}
