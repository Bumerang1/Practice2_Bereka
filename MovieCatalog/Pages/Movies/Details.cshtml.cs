using Microsoft.EntityFrameworkCore;
using MovieCatalog.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MovieCatalog.Models;

namespace MovieCatalog.Pages.Movies;

public class DetailsModel(AppDbContext db) : PageModel
{
    public Movie Movie { get; private set; } = new();
    public async Task<IActionResult> OnGetAsync(int id)
    {
        var m = await db.Movies.Include(m => m.Genre).FirstOrDefaultAsync(m => m.Id == id);
        if (m is null) return NotFound();
        Movie = m;
        return Page();
    }
    public async Task<IActionResult> OnPostRateAsync(int id, int rating)
    {
        var m = await db.Movies.Include(m => m.Genre).FirstOrDefaultAsync(m => m.Id == id);
        if (m is null) return NotFound();
        Movie = m;
        if (!ModelState.IsValid || rating < 1 || rating > 10)
        {
            ModelState.AddModelError("rating", "Оберіть оцінку від 1 до 10.");
            return Page();
        }
        m.Rating = rating;
        await db.SaveChangesAsync();
        TempData["Message"] = "Рейтинг оновлено.";
        return RedirectToPage(new { id });
    }
}
