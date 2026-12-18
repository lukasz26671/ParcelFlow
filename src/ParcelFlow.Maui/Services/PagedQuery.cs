using System.Globalization;

namespace ParcelFlow.Maui.Services;

public sealed record PagedQuery(
    string Endpoint,
    string SortBy,
    string? Search = null,
    int Page = 1,
    int PageSize = 50,
    string SortDir = "desc")
{
    public const int DefaultPageSize = 50;

    public string ToPath()
    {
        var query = new List<string>
        {
            "page=" + Page.ToString(CultureInfo.InvariantCulture),
            "pageSize=" + PageSize.ToString(CultureInfo.InvariantCulture),
            "sortBy=" + Uri.EscapeDataString(SortBy),
            "sortDir=" + Uri.EscapeDataString(SortDir),
        };

        if (!string.IsNullOrWhiteSpace(Search))
            query.Add("search=" + Uri.EscapeDataString(Search));

        return Endpoint + "?" + string.Join("&", query);
    }
}
