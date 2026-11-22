namespace ParcelFlow.Application.Common.Paging;

public sealed record ListQueryParams(
    string? Search = null,
    string? SortBy = null,
    string? SortDir = null,
    int Page = 1,
    int PageSize = 20)
{
    public const int MaxPageSize = 100;

    public string NormalizedSearch => Search?.Trim() ?? string.Empty;

    public bool Descending =>
        string.Equals(SortDir, "desc", StringComparison.OrdinalIgnoreCase);

    public int SafePage => Page < 1 ? 1 : Page;

    public int SafePageSize =>
        PageSize < 1 ? 20 : Math.Min(PageSize, MaxPageSize);
}
