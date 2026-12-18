namespace ParcelFlow.Maui.Services;

public sealed class ApiException(string message, int? statusCode, Exception? innerException = null)
    : Exception(message, innerException)
{
    public int? StatusCode { get; } = statusCode;
}
