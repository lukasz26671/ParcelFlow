using System.ComponentModel.DataAnnotations;

namespace ParcelFlow.Api.Configuration;

public sealed class CorsOptions
{
    public const string SectionName = "Cors";
    public const string PolicyName = "ParcelFlowUi";

    [MinLength(1)]
    public string[] AllowedOrigins { get; init; } =
    [
        "http://localhost:5173",
        "http://127.0.0.1:5173",
        "https://0.0.0.1",
    ];
}
