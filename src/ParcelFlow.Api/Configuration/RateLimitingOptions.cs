using System.ComponentModel.DataAnnotations;

namespace ParcelFlow.Api.Configuration;

public sealed class RateLimitingOptions
{
    public const string SectionName = "RateLimiting";

    [Range(1, 10_000)]
    public int ApiPermitLimit { get; init; } = 300;

    [Range(1, 3_600)]
    public int ApiWindowSeconds { get; init; } = 60;

    [Range(1, 10_000)]
    public int MutationPermitLimit { get; init; } = 60;

    [Range(1, 3_600)]
    public int MutationWindowSeconds { get; init; } = 60;

    [Range(0, 100)]
    public int QueueLimit { get; init; } = 20;
}
