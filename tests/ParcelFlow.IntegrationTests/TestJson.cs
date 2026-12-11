using System.Text.Json;
using ParcelFlow.Domain.Serialization;

namespace ParcelFlow.IntegrationTests;

internal static class TestJson
{
    public static JsonSerializerOptions Options { get; } = CreateOptions();

    private static JsonSerializerOptions CreateOptions()
    {
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        };
        options.Converters.Add(new StronglyTypedIdJsonConverterFactory());
        return options;
    }
}
