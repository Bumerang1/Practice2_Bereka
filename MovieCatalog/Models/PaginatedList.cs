using Microsoft.EntityFrameworkCore;

namespace MovieCatalog.Models;
public sealed class PaginatedList<T> : List<T>
{
    public int PageIndex { get; }
    public int TotalPages { get; }
    public int TotalCount { get; }
    public bool HasPreviousPage => PageIndex > 1;
    public bool HasNextPage => PageIndex < TotalPages;
    private PaginatedList(IEnumerable<T> items, int count, int pageIndex, int pageSize) : base(items)
    {
        TotalCount = count;
        PageIndex = pageIndex;
        TotalPages = Math.Max(1, (int)Math.Ceiling(count / (double)pageSize));
    }
    public static async Task<PaginatedList<T>> CreateAsync(IQueryable<T> query, int pageIndex, int pageSize, ILogger? logger = null)
    {
        pageSize = Math.Max(1, pageSize);
        int count = await query.CountAsync();
        int pages = Math.Max(1, (int)Math.Ceiling(count / (double)pageSize));
        pageIndex = Math.Clamp(pageIndex, 1, pages);
        var pageQuery = query.Skip((pageIndex - 1) * pageSize).Take(pageSize);
        logger?.LogInformation("DAY 8 SQL:\n{Sql}", pageQuery.ToQueryString());
        return new PaginatedList<T>(await pageQuery.ToListAsync(), count, pageIndex, pageSize);
    }
}
