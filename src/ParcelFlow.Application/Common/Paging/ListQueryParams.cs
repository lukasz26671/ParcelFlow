using ParcelFlow.Application.Configuration;

namespace ParcelFlow.Application.Common.Paging;

public sealed record ListQueryParams(
    string? Search = null,
    string? SortBy = null,
    string? SortDir = null,
    int Page = 1,
    int PageSize = 0)
{
    private static int _defaultPageSize = 20;
    private static int _maxPageSize = 100;

    public static int DefaultPageSize => _defaultPageSize;
    public static int MaxPageSize => _maxPageSize;

    public static void Configure(PagingOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        _defaultPageSize = options.DefaultPageSize;
        _maxPageSize = options.MaxPageSize;
    }

    public string NormalizedSearch => Search?.Trim() ?? string.Empty;

    public bool Descending =>
        string.Equals(SortDir, "desc", StringComparison.OrdinalIgnoreCase);

    public int SafePage => Page < 1 ? 1 : Page;

    public int SafePageSize
    {
        get
        {
            var size = PageSize < 1 ? _defaultPageSize : PageSize;
            return Math.Min(size, _maxPageSize);
        }
    }
}
