using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MovieCatalog.Models;
using MovieCatalog.Data;
namespace MovieCatalog.Pages.Movies;
public class DeleteModel(AppDbContext db) : PageModel
{
    public Movie Movie { get; private set; } = new();
    [BindProperty] public string? VersionToken { get; set; }
    public async Task<IActionResult> OnGetAsync(int id)
    {
        var movie = await db.Movies.AsNoTracking().Include(m => m.Genre).FirstOrDefaultAsync(m => m.Id == id);
        if (movie is null) return NotFound();
        Movie = movie;
        VersionToken = Convert.ToBase64String(movie.RowVersion ?? Array.Empty<byte>());
        return Page();
    }
    public async Task<IActionResult> OnPostAsync(int id)
    {
        var movie = await db.Movies.Include(m => m.Genre).FirstOrDefaultAsync(m => m.Id == id);
        if (movie is null) return NotFound();
        Movie = movie;
        byte[] token;
        try { token = Convert.FromBase64String(VersionToken ?? ""); }
        catch (FormatException) { return BadRequest(); }
        if (token.Length != 8) return BadRequest();
        db.Entry(movie).Property(m => m.RowVersion).OriginalValue = token;
        db.Movies.Remove(movie);
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException)
        {
            ModelState.AddModelError("", "Запис уже змінено або видалено. Поверніться до каталогу та повторіть дію.");
            return Page();
        }
        TempData["Message"] = "Фільм видалено.";
        return RedirectToPage("./Index");
    }
}
