using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MovieCatalog.Services;
using MovieCatalog.Models;
namespace MovieCatalog.Pages.Movies;

public abstract class MovieFormModel(ICatalogService catalog) : PageModel
{
    protected ICatalogService Catalog { get; } = catalog;
    [BindProperty]
    public Movie Input { get; set; } = new() { Year = DateTime.Today.Year, Duration = 90 };
    public List<Genre> Genres { get; private set; } = new();
    public SelectList GenreOptions => new(Genres, "Id", "Name", Input.GenreId);
    protected async Task LoadGenres() => Genres = await Catalog.GetGenresAsync();
    protected async Task<bool> ValidateInput(int exceptId = 0)
    {
        await LoadGenres();
        if (!ModelState.IsValid) return false;
        Input.Title = Input.Title.Trim();
        if (!Genres.Any(g => g.Id == Input.GenreId))
            ModelState.AddModelError("Input.GenreId", "Оберіть жанр із переліку.");
        if (await Catalog.MovieExistsAsync(Input.Title, Input.Year, exceptId))
            AddDuplicateError();
        return ModelState.IsValid;
    }
    protected void AddDuplicateError() =>
        ModelState.AddModelError("Input.Title", "Фільм із такою назвою та роком уже існує.");
}
