using System.ComponentModel.DataAnnotations;

namespace ParcelFlow.Application.Configuration;

public sealed class ExceptionSlaOptions
{
    public const string SectionName = "ExceptionSla";

    [Range(1, 168)]
    public int DefaultSlaHours { get; init; } = 24;
}
