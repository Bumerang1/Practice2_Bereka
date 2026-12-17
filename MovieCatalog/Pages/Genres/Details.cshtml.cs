using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MovieCatalog.Data;
using MovieCatalog.Models;
namespace MovieCatalog.Pages.Genres;
public class DetailsModel(AppDbContext db) : PageModel
{
    public Genre Genre { get; private set; } = new();
    public async Task<IActionResult> OnGetAsync(int id)
    {
        var g = await db.Genres.AsNoTracking().Include(g => g.Movies).FirstOrDefaultAsync(g => g.Id == id);
        if (g is null) return NotFound();
        Genre = g; return Page();
    }
}
