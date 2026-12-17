using Microsoft.AspNetCore.Mvc.RazorPages;
using MovieCatalog.Models;

namespace MovieCatalog.Pages.Movies;

public class IndexModel : PageModel
{
    public List<Movie> Movies { get; private set; } = new();
    public string ViewMode { get; private set; } = "table";
    public decimal AverageRating => Movies.Count == 0 ? 0 : Movies.Average(m => m.Rating);

    public void OnGet(string? view, bool empty = false)
    {
        ViewMode = view == "cards" ? "cards" : "table";
        if (!empty)
        {
            Movies = DemoMovies.Create();
        }
    }
}
