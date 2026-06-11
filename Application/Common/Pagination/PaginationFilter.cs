namespace Application.Common.Pagination;

/// <summary>
/// Standard paging / filtering input shared by all "get-all-with-pagination" queries.
/// </summary>
public class PaginationFilter
{
    private const int MaxPageSize = 200;
    private int _pageSize = 10;
    private int _pageNumber = 1;

    public int PageNumber
    {
        get => _pageNumber;
        set => _pageNumber = value < 1 ? 1 : value;
    }

    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value < 1 ? 10 : (value > MaxPageSize ? MaxPageSize : value);
    }

    public bool? IsActive { get; set; }
    public string? SearchQuery { get; set; }
}
