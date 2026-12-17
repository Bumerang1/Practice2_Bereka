using MovieCatalog.Services;
using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using MovieCatalog.Models;

namespace MovieCatalog.Pages.Movies;

public class IndexModel(ICatalogService catalog) : PageModel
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
    private CatalogFilter Filter(bool empty = false) =>
        new(Search, GenreId, FromYear, ToYear, SortOrder ?? "title", empty);
    public Dictionary<string, string> Routes(string? sort = null, int? page = null, string? view = null)
    {
        var values = new Dictionary<string, string>
        {
            ["sortOrder"] = sort ?? SortOrder ?? "title",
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
        GenreOptions = new SelectList(await catalog.GetGenresAsync(), "Id", "Name", GenreId);
        if (FromYear.HasValue && ToYear.HasValue && FromYear > ToYear)
            ModelState.AddModelError("", "Початковий рік не може бути більшим за кінцевий.");
        var result = await catalog.SearchAsync(Filter(empty || !ModelState.IsValid), PageIndex, PageSize);
        AverageRating = result.AverageRating;
        Movies = result.Movies;
        PageIndex = Movies.PageIndex;
    }
    public async Task<IActionResult> OnGetExportAsync()
    {
        Normalize();
        if (!ModelState.IsValid || (FromYear.HasValue && ToYear.HasValue && FromYear > ToYear)) return BadRequest();
        static string Escape(string value)
        {
            if (value.Length > 0 && "=+-@".Contains(value.TrimStart().FirstOrDefault())) value = "'" + value;
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
        var lines = new List<string> { "Назва;Жанр;Рік;Тривалість;Режисер;Рейтинг" };
        foreach (var m in await catalog.ExportAsync(Filter()))
            lines.Add(string.Join(";", Escape(m.Title), Escape(m.GenreName),
                m.Year.ToString(), m.Duration.ToString(), Escape(m.Director),
                m.Rating.ToString("F2", CultureInfo.GetCultureInfo("uk-UA"))));
        var encoding = new UTF8Encoding(true);
        var bytes = encoding.GetPreamble().Concat(encoding.GetBytes(string.Join("\r\n", lines))).ToArray();
        return File(bytes, "text/csv; charset=utf-8", "movies.csv");
    }
}

