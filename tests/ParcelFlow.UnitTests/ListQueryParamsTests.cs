using ParcelFlow.Application.Common.Paging;
using ParcelFlow.Application.Configuration;

namespace ParcelFlow.UnitTests;

public sealed class ListQueryParamsTests
{
    [Fact]
    public void Configure_drives_default_and_max_page_size()
    {
        ListQueryParams.Configure(new PagingOptions { DefaultPageSize = 15, MaxPageSize = 40 });
        try
        {
            Assert.Equal(15, ListQueryParams.DefaultPageSize);
            Assert.Equal(40, ListQueryParams.MaxPageSize);
            Assert.Equal(15, new ListQueryParams(PageSize: 0).SafePageSize);
            Assert.Equal(40, new ListQueryParams(PageSize: 100).SafePageSize);
        }
        finally
        {
            ListQueryParams.Configure(new PagingOptions { DefaultPageSize = 20, MaxPageSize = 100 });
        }
    }
}
