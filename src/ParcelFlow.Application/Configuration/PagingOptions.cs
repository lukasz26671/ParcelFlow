using System.ComponentModel.DataAnnotations;

namespace ParcelFlow.Application.Configuration;

public sealed class PagingOptions
{
    public const string SectionName = "Paging";

    [Range(1, 100)]
    public int DefaultPageSize { get; init; } = 20;

    [Range(1, 500)]
    public int MaxPageSize { get; init; } = 100;
}
