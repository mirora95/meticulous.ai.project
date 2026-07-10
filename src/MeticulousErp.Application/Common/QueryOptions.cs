namespace MeticulousErp.Application.Common;

/// <summary>Common query options for list endpoints: free-text search and paging.</summary>
public sealed class QueryOptions
{
    /// <summary>The default page size used when none is specified.</summary>
    public const int DefaultPageSize = 10;

    private int _page = 1;
    private int _pageSize = DefaultPageSize;

    /// <summary>Gets or sets an optional free-text search term.</summary>
    public string? Search { get; set; }

    /// <summary>Gets or sets the one-based page number. Values below 1 are coerced to 1.</summary>
    public int Page
    {
        get => _page;
        set => _page = value < 1 ? 1 : value;
    }

    /// <summary>Gets or sets the page size. Values are clamped to the range 1–100.</summary>
    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = Math.Clamp(value, 1, 100);
    }
}
