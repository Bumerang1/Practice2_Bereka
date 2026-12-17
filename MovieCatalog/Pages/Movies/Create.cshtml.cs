using Microsoft.AspNetCore.Mvc;
using MovieCatalog.Services;
namespace MovieCatalog.Pages.Movies;
public class CreateModel(ICatalogService catalog) : MovieFormModel(catalog)
{
    public async Task OnGetAsync() => await LoadGenres();
    public async Task<IActionResult> OnPostAsync()
    {
        if (!await ValidateInput()) return Page();
        if (await Catalog.CreateMovieAsync(Input) == ChangeResult.Duplicate) { AddDuplicateError(); return Page(); }
        TempData["Message"] = "Фільм додано успішно.";
        return RedirectToPage("./Index");
    }
}
