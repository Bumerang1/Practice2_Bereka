using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieCatalog.Data;
using MovieCatalog.Models;
namespace MovieCatalog.Pages.Genres;
public class CreateModel(AppDbContext db) : GenreFormModel(db)
{
    public void OnGet() { }
    public async Task<IActionResult> OnPostAsync()
    {
        if (!await ValidateInput()) return Page();
        Db.Genres.Add(new Genre { Name = Input.Name, Description = Input.Description?.Trim() ?? "" });
        try { await Db.SaveChangesAsync(); }
        catch (DbUpdateException ex) when (IsDuplicate(ex)) { Duplicate(); return Page(); }
        TempData["Message"] = "Жанр додано.";
        return RedirectToPage("./Info", new { genre = "" });
    }
}
