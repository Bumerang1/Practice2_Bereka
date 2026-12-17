using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MovieCatalog.Models;

namespace MovieCatalog.Pages.Movies;

public class IndexModel : PageModel
{
    public List<Movie> Movies { get; private set; } = new();
    public string ViewMode { get; private set; } = "table";
    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }
    public decimal AverageRating => Movies.Count == 0 ? 0 : Movies.Average(m => m.Rating);

    private List<Movie> Filter()
    {
        var all = MovieStore.GetAll();
        return string.IsNullOrWhiteSpace(Search) ? all
            : all.Where(m => m.Title.Contains(Search.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();
    }
    public void OnGet(string? view, bool empty = false)
    {
        ViewMode = view == "cards" ? "cards" : "table";
        Movies = empty ? new() : Filter();
    }
    public IActionResult OnPostDelete(int id)
    {
        if (!MovieStore.Remove(id)) return NotFound();
        TempData["Message"] = "Фільм видалено.";
        return RedirectToPage();
    }
    public IActionResult OnGetExport()
    {
        static string Escape(string value)
        {
            // Захист текстових комірок під час відкриття CSV в електронній таблиці.
            if (value.Length > 0 && "=+-@".Contains(value.TrimStart().FirstOrDefault())) value = "'" + value;
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
        var lines = new List<string> { "Назва;Жанр;Рік;Тривалість;Режисер;Рейтинг" };
        foreach (var m in Filter())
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
