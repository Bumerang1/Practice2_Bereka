using Microsoft.AspNetCore.Mvc;
using MovieCatalog.Services;
namespace MovieCatalog.Pages.Genres;
public class CreateModel(ICatalogService catalog) : GenreFormModel(catalog)
{
    public void OnGet() { }
    public async Task<IActionResult> OnPostAsync()
    {
        if (!await ValidateInput()) return Page();
        if (await Catalog.CreateGenreAsync(Input.Name, Input.Description?.Trim() ?? "") == ChangeResult.Duplicate)
        { Duplicate(); return Page(); }
        TempData["Message"] = "Жанр додано.";
        return RedirectToPage("./Info", new { genre = "" });
    }
}
