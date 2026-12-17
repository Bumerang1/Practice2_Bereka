using Microsoft.EntityFrameworkCore;
using MovieCatalog.Data;
using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MovieCatalog.Models;

namespace MovieCatalog.Pages.Movies;

public class IndexModel(AppDbContext db) : PageModel
{
    public List<Movie> Movies { get; private set; } = new();
    public string ViewMode { get; private set; } = "table";
    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }
    public decimal AverageRating => Movies.Count == 0 ? 0 : Movies.Average(m => m.Rating);

    private IQueryable<Movie> Filter()
    {
        IQueryable<Movie> query = db.Movies.AsNoTracking().Include(m => m.Genre);
        if (!string.IsNullOrWhiteSpace(Search))
            query = query.Where(m => m.Title.Contains(Search.Trim()));
        return query.OrderBy(m => m.Title).ThenBy(m => m.Id);
    }
    public async Task OnGetAsync(string? view, bool empty = false)
    {
        ViewMode = view == "cards" ? "cards" : "table";
        Movies = empty ? new() : await Filter().ToListAsync();
    }
    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var movie = await db.Movies.FindAsync(id);
        if (movie is null) return NotFound();
        db.Movies.Remove(movie);
        await db.SaveChangesAsync();
        TempData["Message"] = "Фільм видалено.";
        return RedirectToPage();
    }
    public async Task<IActionResult> OnGetExportAsync()
    {
        static string Escape(string value)
        {
            // Захист текстових комірок під час відкриття CSV в електронній таблиці.
            if (value.Length > 0 && "=+-@".Contains(value.TrimStart().FirstOrDefault())) value = "'" + value;
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
        var lines = new List<string> { "Назва;Жанр;Рік;Тривалість;Режисер;Рейтинг" };
        foreach (var m in await Filter().ToListAsync())
        {
            lines.Add(string.Join(";", Escape(m.Title), Escape(m.GenreName),
                m.Year.ToString(), m.Duration.ToString(), Escape(m.Director),
                m.Rating.ToString("F2", CultureInfo.GetCultureInfo("uk-UA"))));
        }
        var encoding = new UTF8Encoding(true);
        var bytes = encoding.GetPreamble().Concat(encoding.GetBytes(string.Join("\r\n", lines))).ToArray();
        return File(bytes, "text/csv; charset=utf-8", "movies.csv");
    }
}
