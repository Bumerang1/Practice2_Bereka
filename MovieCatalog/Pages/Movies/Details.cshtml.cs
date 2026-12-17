using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MovieCatalog.Models;

namespace MovieCatalog.Pages.Movies;

public class DetailsModel : PageModel
{
    public Movie Movie { get; private set; } = new();
    public IActionResult OnGet(int id)
    {
        var m = MovieStore.Find(id);
        if (m is null) return NotFound();
        Movie = m;
        return Page();
    }
    public IActionResult OnPostRate(int id, int rating)
    {
        var m = MovieStore.Find(id);
        if (m is null) return NotFound();
        Movie = m;
        if (!ModelState.IsValid || rating < 1 || rating > 10)
        {
            ModelState.AddModelError("rating", "Оберіть оцінку від 1 до 10.");
            return Page();
        }
        if (!MovieStore.Rate(id, rating)) return NotFound();
        TempData["Message"] = "Рейтинг оновлено.";
        return RedirectToPage(new { id });
    }
}
