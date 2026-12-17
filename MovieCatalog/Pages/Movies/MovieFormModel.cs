using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using MovieCatalog.Data;
using MovieCatalog.Models;
namespace MovieCatalog.Pages.Movies;

public abstract class MovieFormModel(AppDbContext db) : PageModel
{
    protected AppDbContext Db { get; } = db;
    [BindProperty]
    public Movie Input { get; set; } = new() { Year = DateTime.Today.Year, Duration = 90 };
    public List<Genre> Genres { get; private set; } = new();
    public SelectList GenreOptions => new(Genres, "Id", "Name", Input.GenreId);
    protected async Task LoadGenres() => Genres = await Db.Genres.AsNoTracking().OrderBy(g => g.Name).ToListAsync();
    protected async Task<bool> ValidateInput(int exceptId = 0)
    {
        await LoadGenres();
        if (!ModelState.IsValid) return false;
        Input.Title = Input.Title.Trim();
        if (!Genres.Any(g => g.Id == Input.GenreId))
            ModelState.AddModelError("Input.GenreId", "Оберіть жанр із переліку.");
        if (await Db.Movies.AnyAsync(m => m.Id != exceptId && m.Title == Input.Title && m.Year == Input.Year))
            AddDuplicateError();
        return ModelState.IsValid;
    }
    protected void AddDuplicateError() =>
        ModelState.AddModelError("Input.Title", "Фільм із такою назвою та роком уже існує.");
    protected static bool IsDuplicate(DbUpdateException ex) =>
        ex.GetBaseException() is SqlException { Number: 2601 or 2627 };
    protected void CopyTo(Movie movie)
    {
        movie.Title = Input.Title; movie.GenreId = Input.GenreId; movie.Year = Input.Year;
        movie.Duration = Input.Duration; movie.Director = Input.Director;
        movie.Rating = Input.Rating; movie.PremiereDate = Input.PremiereDate;
    }
}
