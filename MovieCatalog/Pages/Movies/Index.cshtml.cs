using Microsoft.EntityFrameworkCore;
using MovieCatalog.Data;
using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using MovieCatalog.Models;

namespace MovieCatalog.Pages.Movies;

public class IndexModel(AppDbContext db, ILogger<IndexModel> logger) : PageModel
{
    public PaginatedList<Movie> Movies { get; private set; } = default!;
    public string ViewMode { get; private set; } = "table";
    [BindProperty(SupportsGet = true)] public string? Search { get; set; }
    [BindProperty(SupportsGet = true)] public int? GenreId { get; set; }
    [BindProperty(SupportsGet = true)] public int? FromYear { get; set; }
    [BindProperty(SupportsGet = true)] public int? ToYear { get; set; }
    [BindProperty(SupportsGet = true)] public string? SortOrder { get; set; } = "title";
    [BindProperty(SupportsGet = true)] public int PageSize { get; set; } = 5;
    [BindProperty(SupportsGet = true)] public int PageIndex { get; set; } = 1;
    public SelectList GenreOptions { get; private set; } = default!;
    public decimal AverageRating { get; private set; }
    public string TitleSort => SortOrder == "title" ? "title_desc" : "title";
    public string DurationSort => SortOrder == "duration" ? "duration_desc" : "duration";

    private void Normalize()
    {
        if (PageSize is not (5 or 10 or 20)) PageSize = 5;
        if (SortOrder is not ("title" or "title_desc" or "duration" or "duration_desc")) SortOrder = "title";
    }
    private IQueryable<Movie> Filter()
    {
        IQueryable<Movie> query = db.Movies.AsNoTracking().Include(m => m.Genre);
        if (!string.IsNullOrWhiteSpace(Search))
            query = query.Where(m => m.Title.Contains(Search.Trim()));
        if (GenreId.HasValue) query = query.Where(m => m.GenreId == GenreId.Value);
        if (FromYear.HasValue) query = query.Where(m => m.Year >= FromYear.Value);
        if (ToYear.HasValue) query = query.Where(m => m.Year <= ToYear.Value);
        return query;
    }
    private IOrderedQueryable<Movie> Order(IQueryable<Movie> query) => SortOrder switch
    {
        "title_desc" => query.OrderByDescending(m => m.Title).ThenBy(m => m.Id),
        "duration" => query.OrderBy(m => m.Duration).ThenBy(m => m.Id),
        "duration_desc" => query.OrderByDescending(m => m.Duration).ThenBy(m => m.Id),
        _ => query.OrderBy(m => m.Title).ThenBy(m => m.Id)
    };
    public Dictionary<string, string> Routes(string? sort = null, int? page = null, string? view = null)
    {
        var values = new Dictionary<string, string>
        {
            ["sortOrder"] = sort ?? SortOrder,
            ["pageIndex"] = (page ?? PageIndex).ToString(CultureInfo.InvariantCulture),
            ["pageSize"] = PageSize.ToString(CultureInfo.InvariantCulture),
            ["view"] = view ?? ViewMode
        };
        if (!string.IsNullOrWhiteSpace(Search)) values["search"] = Search;
        if (GenreId.HasValue) values["genreId"] = GenreId.Value.ToString(CultureInfo.InvariantCulture);
        if (FromYear.HasValue) values["fromYear"] = FromYear.Value.ToString(CultureInfo.InvariantCulture);
        if (ToYear.HasValue) values["toYear"] = ToYear.Value.ToString(CultureInfo.InvariantCulture);
        return values;
    }
    public async Task OnGetAsync(string? view, bool empty = false)
    {
        ViewMode = view == "cards" ? "cards" : "table";
        Normalize();
        GenreOptions = new SelectList(await db.Genres.AsNoTracking().OrderBy(g => g.Name).ToListAsync(), "Id", "Name", GenreId);
        var query = Filter();
        if (empty || !ModelState.IsValid) query = query.Where(m => false);
        if (FromYear.HasValue && ToYear.HasValue && FromYear > ToYear)
            ModelState.AddModelError("", "Початковий рік не може бути більшим за кінцевий.");
        AverageRating = await query.AverageAsync(m => (decimal?)m.Rating) ?? 0;
        Movies = await PaginatedList<Movie>.CreateAsync(Order(query), PageIndex, PageSize, logger);
        PageIndex = Movies.PageIndex;
    }
    public async Task<IActionResult> OnGetExportAsync()
    {
        Normalize();
        if (!ModelState.IsValid) return BadRequest();
        static string Escape(string value)
        {
            if (value.Length > 0 && "=+-@".Contains(value.TrimStart().FirstOrDefault())) value = "'" + value;
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
        var lines = new List<string> { "Назва;Жанр;Рік;Тривалість;Режисер;Рейтинг" };
        foreach (var m in await Order(Filter()).ToListAsync())
            lines.Add(string.Join(";", Escape(m.Title), Escape(m.GenreName),
                m.Year.ToString(), m.Duration.ToString(), Escape(m.Director),
                m.Rating.ToString("F2", CultureInfo.GetCultureInfo("uk-UA"))));
        var encoding = new UTF8Encoding(true);
        var bytes = encoding.GetPreamble().Concat(encoding.GetBytes(string.Join("\r\n", lines))).ToArray();
        return File(bytes, "text/csv; charset=utf-8", "movies.csv");
    }
}

