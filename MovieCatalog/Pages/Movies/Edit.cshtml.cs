using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieCatalog.Data;
namespace MovieCatalog.Pages.Movies;
public class EditModel(AppDbContext db) : MovieFormModel(db)
{
    public int MovieId { get; private set; }
    public async Task<IActionResult> OnGetAsync(int id)
    {
        var movie = await Db.Movies.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);
        if (movie is null) return NotFound();
        MovieId = id; Input = movie;
        await LoadGenres();
        return Page();
    }
    public async Task<IActionResult> OnPostAsync(int id)
    {
        MovieId = id;
        var movie = await Db.Movies.FindAsync(id);
        if (movie is null) return NotFound();
        if (!await ValidateInput(id)) return Page();
        CopyTo(movie);
        try { await Db.SaveChangesAsync(); }
        catch (DbUpdateException ex) when (IsDuplicate(ex)) { AddDuplicateError(); return Page(); }
        TempData["Message"] = "Зміни збережено.";
        return RedirectToPage("./Index");
    }
}
