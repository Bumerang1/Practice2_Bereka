using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieCatalog.Data;
using MovieCatalog.Models;
namespace MovieCatalog.Pages.Movies;
public class CreateModel(AppDbContext db) : MovieFormModel(db)
{
    public async Task OnGetAsync() => await LoadGenres();
    public async Task<IActionResult> OnPostAsync()
    {
        if (!await ValidateInput()) return Page();
        var movie = new Movie();
        CopyTo(movie);
        Db.Movies.Add(movie);
        try { await Db.SaveChangesAsync(); }
        catch (DbUpdateException ex) when (IsDuplicate(ex)) { AddDuplicateError(); return Page(); }
        TempData["Message"] = "Фільм додано успішно.";
        return RedirectToPage("./Index");
    }
}
