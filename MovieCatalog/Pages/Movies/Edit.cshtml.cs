using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieCatalog.Data;
namespace MovieCatalog.Pages.Movies;
public class EditModel(AppDbContext db) : MovieFormModel(db)
{
    public int MovieId { get; private set; }
    [BindProperty]
    public string? VersionToken { get; set; }
    public async Task<IActionResult> OnGetAsync(int id)
    {
        var movie = await Db.Movies.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);
        if (movie is null) return NotFound();
        MovieId = id; Input = movie;
        VersionToken = Convert.ToBase64String(movie.RowVersion ?? Array.Empty<byte>());
        await LoadGenres();
        return Page();
    }
    private void Conflict(byte[]? current)
    {
        VersionToken = Convert.ToBase64String(current ?? Array.Empty<byte>());
        ModelState.Remove(nameof(VersionToken));
        ModelState.AddModelError("", "Конфлікт редагування: інший користувач уже змінив цей фільм. Перевірте дані та, якщо бажаєте, збережіть повторно.");
    }
    public async Task<IActionResult> OnPostAsync(int id)
    {
        MovieId = id;
        var movie = await Db.Movies.FindAsync(id);
        if (movie is null) return NotFound();
        if (!await ValidateInput(id)) return Page();
        byte[] original;
        try { original = Convert.FromBase64String(VersionToken ?? ""); }
        catch (FormatException) { return BadRequest(); }
        if (original.Length != 8) return BadRequest();
        if (movie.RowVersion is null || !original.SequenceEqual(movie.RowVersion))
        { Conflict(movie.RowVersion); return Page(); }
        Db.Entry(movie).Property(m => m.RowVersion).OriginalValue = original;
        if (!await TryUpdateModelAsync(movie, "Input",
            m => m.Title, m => m.GenreId, m => m.Year, m => m.Duration,
            m => m.Director, m => m.Rating, m => m.PremiereDate)) return Page();
        movie.Title = movie.Title.Trim();
        try { await Db.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException)
        {
            var values = await Db.Entry(movie).GetDatabaseValuesAsync();
            if (values is null) return NotFound();
            Conflict(values.GetValue<byte[]>("RowVersion"));
            return Page();
        }
        catch (DbUpdateException ex) when (IsDuplicate(ex)) { AddDuplicateError(); return Page(); }
        TempData["Message"] = "Зміни збережено.";
        return RedirectToPage("./Index");
    }
}
