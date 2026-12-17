using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MovieCatalog.Data;
using MovieCatalog.Models;
namespace MovieCatalog.Pages.Genres;
public class DeleteModel(AppDbContext db) : PageModel
{
    public Genre Genre { get; private set; } = new();
    public int MovieCount { get; private set; }
    private async Task<bool> Load(int id)
    {
        var g = await db.Genres.FindAsync(id);
        if (g is null) return false;
        Genre = g;
        MovieCount = await db.Movies.CountAsync(m => m.GenreId == id);
        return true;
    }
    public async Task<IActionResult> OnGetAsync(int id) => await Load(id) ? Page() : NotFound();
    public async Task<IActionResult> OnPostAsync(int id)
    {
        if (!await Load(id)) return NotFound();
        if (await db.Movies.AnyAsync(m => m.GenreId == id))
        {
            ModelState.AddModelError("", "Неможливо видалити жанр, до якого належать фільми.");
            return Page();
        }
        db.Genres.Remove(Genre);
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("", "Не вдалося видалити жанр: перевірте пов’язані записи.");
            return Page();
        }
        TempData["Message"] = "Жанр видалено.";
        return RedirectToPage("./Info", new { genre = "" });
    }
}
