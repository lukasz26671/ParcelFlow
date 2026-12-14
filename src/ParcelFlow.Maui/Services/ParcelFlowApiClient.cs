using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Maui.Storage;

namespace ParcelFlow.Maui;

public sealed class ParcelFlowApiClient
{
    public const string ApiBaseUrlPreferenceKey = "ParcelFlow.ApiBaseUrl";
    public const string DemoPersonaPreferenceKey = "ParcelFlow.DemoPersona";
    public const string ImpersonationPreferenceKey = "ParcelFlow.DemoImpersonate";

    private readonly HttpClient _httpClient;
    private Uri _baseAddress;

    public ParcelFlowApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _baseAddress = httpClient.BaseAddress
            ?? new Uri("https://localhost:7183/");
    }

    public static JsonSerializerOptions JsonOptions { get; } = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
    };

    public string BaseUrl => _baseAddress.ToString().TrimEnd('/');

    public void SetBaseUrl(string value)
    {
        if (!Uri.TryCreate(value.Trim(), UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            throw new ArgumentException("Adres API musi być pełnym adresem HTTP lub HTTPS.", nameof(value));
        }

        var normalized = uri.ToString().TrimEnd('/') + "/";
        _baseAddress = new Uri(normalized);
        Preferences.Default.Set(ApiBaseUrlPreferenceKey, normalized.TrimEnd('/'));
    }

    public Task<JsonNode?> GetAsync(string path, CancellationToken cancellationToken = default) =>
        SendAsync(HttpMethod.Get, path, null, cancellationToken);

    public Task<JsonNode?> PostAsync(
        string path,
        object? payload = null,
        CancellationToken cancellationToken = default) =>
        SendAsync(HttpMethod.Post, path, payload, cancellationToken);

    public async Task<byte[]> DownloadAsync(string path, CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, new Uri(_baseAddress, ResolvePath(path)));
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("*/*"));

        var persona = Preferences.Default.Get(DemoPersonaPreferenceKey, "admin");
        request.Headers.TryAddWithoutValidation("X-ParcelFlow-Demo-Persona",
            string.IsNullOrWhiteSpace(persona) ? "admin" : persona);
        var impersonation = Preferences.Default.Get(ImpersonationPreferenceKey, string.Empty);
        if (!string.IsNullOrWhiteSpace(impersonation) &&
            !string.Equals(impersonation, persona, StringComparison.OrdinalIgnoreCase))
        {
            request.Headers.TryAddWithoutValidation("X-ParcelFlow-Impersonate", impersonation);
        }

        using var response = await _httpClient.SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            var problem = TryParseObject(content);
            throw new NativeApiException(
                Text(problem?["detail"], Text(problem?["title"], "Pobranie pliku nie powiodło się.")),
                (int)response.StatusCode);
        }

        return await response.Content.ReadAsByteArrayAsync(cancellationToken);
    }

    public async Task<JsonArray> GetArrayAsync(string path, CancellationToken cancellationToken = default)
    {
        var node = await GetAsync(path, cancellationToken);
        if (node is JsonArray array)
        {
            return array;
        }

        if (node is JsonObject obj && obj["items"] is JsonArray items)
        {
            return items;
        }

        return [];
    }

    public static string Text(JsonNode? node, string fallback = "—")
    {
        if (node is null)
        {
            return fallback;
        }

        if (node is JsonValue value)
        {
            if (value.TryGetValue<string>(out var text))
            {
                return string.IsNullOrWhiteSpace(text) ? fallback : text;
            }

            return value.ToJsonString();
        }

        if (node is JsonArray array)
        {
            return array.Count == 0 ? fallback : array.Count.ToString();
        }

        return node.ToJsonString();
    }

    private async Task<JsonNode?> SendAsync(
        HttpMethod method,
        string path,
        object? payload,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(method, new Uri(_baseAddress, ResolvePath(path)));
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/problem+json"));

        var persona = Preferences.Default.Get(DemoPersonaPreferenceKey, "admin");
        request.Headers.TryAddWithoutValidation("X-ParcelFlow-Demo-Persona",
            string.IsNullOrWhiteSpace(persona) ? "admin" : persona);

        var impersonation = Preferences.Default.Get(ImpersonationPreferenceKey, string.Empty);
        if (!string.IsNullOrWhiteSpace(impersonation) &&
            !string.Equals(impersonation, persona, StringComparison.OrdinalIgnoreCase))
        {
            request.Headers.TryAddWithoutValidation("X-ParcelFlow-Impersonate", impersonation);
        }

        if (payload is not null)
        {
            var json = payload is JsonNode jsonNode
                ? jsonNode.ToJsonString(JsonOptions)
                : JsonSerializer.Serialize(payload, JsonOptions);
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");
        }

        HttpResponseMessage response;
        try
        {
            response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        }
        catch (HttpRequestException exception)
        {
            throw new NativeApiException(
                "Nie można połączyć się z API. Sprawdź adres, uruchomienie serwera i certyfikat HTTPS.",
                null,
                exception);
        }
        catch (TaskCanceledException exception) when (!cancellationToken.IsCancellationRequested)
        {
            throw new NativeApiException("Przekroczono limit czasu połączenia z API.", null, exception);
        }

        using (response)
        {
            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                var problem = TryParseObject(content);
                var title = Text(problem?["title"], response.ReasonPhrase ?? "Błąd API");
                var detail = Text(problem?["detail"], content);
                var code = Text(problem?["code"], string.Empty);
                var showErrorCode = Preferences.Default.Get("ParcelFlow.ShowErrorCodes", false);
                var message = !showErrorCode || string.IsNullOrWhiteSpace(code)
                    ? title + Environment.NewLine + detail
                    : title + Environment.NewLine + detail + Environment.NewLine + "Kod: " + code;

                throw new NativeApiException(message, (int)response.StatusCode);
            }

            if (string.IsNullOrWhiteSpace(content))
            {
                return null;
            }

            try
            {
                return JsonNode.Parse(content);
            }
            catch (JsonException)
            {
                return JsonValue.Create(content);
            }
        }
    }

    private static string ResolvePath(string path)
    {
        var normalized = path.StartsWith('/') ? path : "/" + path;
        if (normalized.StartsWith("/api/v", StringComparison.OrdinalIgnoreCase))
        {
            return normalized.TrimStart('/');
        }

        if (normalized.StartsWith("/api/", StringComparison.OrdinalIgnoreCase))
        {
            return "api/v1/" + normalized["/api/".Length..];
        }

        return normalized.TrimStart('/');
    }

    private static JsonObject? TryParseObject(string content)
    {
        try
        {
            return JsonNode.Parse(content) as JsonObject;
        }
        catch (JsonException)
        {
            return null;
        }
    }
}

public sealed class NativeApiException(string message, int? statusCode, Exception? innerException = null)
    : Exception(message, innerException)
{
    public int? StatusCode { get; } = statusCode;
}
