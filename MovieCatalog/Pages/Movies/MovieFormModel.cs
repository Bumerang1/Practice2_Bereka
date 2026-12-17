using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MovieCatalog.Models;

namespace MovieCatalog.Pages.Movies;

public abstract class MovieFormModel : PageModel
{
    [BindProperty]
    public Movie Input { get; set; } = new() { Year = DateTime.Today.Year, Duration = 90 };
    public string[] Genres { get; } = new[] { "Драма", "Фантастика", "Пригоди", "Комедія", "Детектив" };

    protected void AddDuplicateError() =>
        ModelState.AddModelError("Input.Title", "Фільм із такою назвою та роком уже існує.");
}
