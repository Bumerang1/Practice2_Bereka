using Microsoft.AspNetCore.Mvc;
using MovieCatalog.Services;
namespace MovieCatalog.Pages.Genres;
public class EditModel(ICatalogService catalog) : GenreFormModel(catalog)
{
    public int GenreId { get; private set; }
    public async Task<IActionResult> OnGetAsync(int id)
    {
        var g = await Catalog.GetGenreAsync(id);
        if (g is null) return NotFound();
        GenreId = id; Input = new() { Name = g.Name, Description = g.Description };
        return Page();
    }
    public async Task<IActionResult> OnPostAsync(int id)
    {
        GenreId = id;
        if (!await ValidateInput(id)) return Page();
        var result = await Catalog.UpdateGenreAsync(id, Input.Name, Input.Description?.Trim() ?? "");
        if (result == ChangeResult.NotFound) return NotFound();
        if (result == ChangeResult.Duplicate) { Duplicate(); return Page(); }
        TempData["Message"] = "Жанр оновлено.";
        return RedirectToPage("./Info", new { genre = "" });
    }
}
