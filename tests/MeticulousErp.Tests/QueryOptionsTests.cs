using MeticulousErp.Application.Common;

namespace MeticulousErp.Tests;

/// <summary>Tests for the paging/search guard rails in <see cref="QueryOptions"/>.</summary>
public sealed class QueryOptionsTests
{
    [Theory]
    [InlineData(0, 1)]
    [InlineData(-5, 1)]
    [InlineData(3, 3)]
    public void Page_IsCoercedToAtLeastOne(int input, int expected)
    {
        var options = new QueryOptions { Page = input };
        Assert.Equal(expected, options.Page);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(500, 100)]
    [InlineData(25, 25)]
    public void PageSize_IsClampedToRange(int input, int expected)
    {
        var options = new QueryOptions { PageSize = input };
        Assert.Equal(expected, options.PageSize);
    }

    [Fact]
    public void PagedResult_ComputesTotalPages()
    {
        var result = new PagedResult<string>(["a", "b"], totalCount: 21, page: 1, pageSize: 10);
        Assert.Equal(3, result.TotalPages);
    }
}
