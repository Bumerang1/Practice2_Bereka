using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MovieCatalog.Models;
using MovieCatalog.Services;
namespace MovieCatalog.Pages.Genres;
public class DetailsModel(ICatalogService catalog) : PageModel
{
    public Genre Genre { get; private set; } = new();
    public async Task<IActionResult> OnGetAsync(int id)
    {
        var g = await catalog.GetGenreAsync(id);
        if (g is null) return NotFound();
        Genre = g; return Page();
    }
}
