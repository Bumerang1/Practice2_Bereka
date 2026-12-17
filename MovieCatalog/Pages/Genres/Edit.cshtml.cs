using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieCatalog.Data;
namespace MovieCatalog.Pages.Genres;
public class EditModel(AppDbContext db) : GenreFormModel(db)
{
    public int GenreId { get; private set; }
    public async Task<IActionResult> OnGetAsync(int id)
    {
        var g = await Db.Genres.FindAsync(id);
        if (g is null) return NotFound();
        GenreId = id; Input = new() { Name = g.Name, Description = g.Description };
        return Page();
    }
    public async Task<IActionResult> OnPostAsync(int id)
    {
        GenreId = id;
        var g = await Db.Genres.FindAsync(id);
        if (g is null) return NotFound();
        if (!await ValidateInput(id)) return Page();
        g.Name = Input.Name; g.Description = Input.Description?.Trim() ?? "";
        try { await Db.SaveChangesAsync(); }
        catch (DbUpdateException ex) when (IsDuplicate(ex)) { Duplicate(); return Page(); }
        TempData["Message"] = "Жанр оновлено.";
        return RedirectToPage("./Info", new { genre = "" });
    }
}
