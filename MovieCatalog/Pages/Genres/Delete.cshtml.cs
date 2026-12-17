using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MovieCatalog.Models;
using MovieCatalog.Services;
namespace MovieCatalog.Pages.Genres;
public class DeleteModel(ICatalogService catalog) : PageModel
{
    public Genre Genre { get; private set; } = new();
    public int MovieCount { get; private set; }
    private async Task<bool> Load(int id)
    {
        var g = await catalog.GetGenreAsync(id);
        if (g is null) return false;
        Genre = g;
        MovieCount = g.Movies.Count;
        return true;
    }
    public async Task<IActionResult> OnGetAsync(int id) => await Load(id) ? Page() : NotFound();
    public async Task<IActionResult> OnPostAsync(int id)
    {
        if (!await Load(id)) return NotFound();
        var result = await catalog.DeleteGenreAsync(id);
        if (result == ChangeResult.NotFound) return NotFound();
        if (result == ChangeResult.InUse)
        {
            ModelState.AddModelError("", "Неможливо видалити жанр, до якого належать фільми.");
            return Page();
        }
        TempData["Message"] = "Жанр видалено.";
        return RedirectToPage("./Info", new { genre = "" });
    }
}
