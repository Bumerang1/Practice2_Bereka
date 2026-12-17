using Microsoft.AspNetCore.Mvc;
using MovieCatalog.Services;
namespace MovieCatalog.Pages.Movies;
public class EditModel(ICatalogService catalog) : MovieFormModel(catalog)
{
    public int MovieId { get; private set; }
    [BindProperty] public string? VersionToken { get; set; }
    public async Task<IActionResult> OnGetAsync(int id)
    {
        var movie = await Catalog.GetMovieAsync(id);
        if (movie is null) return NotFound();
        MovieId = id; Input = movie;
        VersionToken = Convert.ToBase64String(movie.RowVersion ?? Array.Empty<byte>());
        await LoadGenres();
        return Page();
    }
    public async Task<IActionResult> OnPostAsync(int id)
    {
        MovieId = id;
        if (!await ValidateInput(id)) return Page();
        byte[] original;
        try { original = Convert.FromBase64String(VersionToken ?? ""); }
        catch (FormatException) { return BadRequest(); }
        if (original.Length != 8) return BadRequest();
        var result = await Catalog.UpdateMovieAsync(id, Input, original);
        if (result.Result == ChangeResult.NotFound) return NotFound();
        if (result.Result == ChangeResult.Duplicate) { AddDuplicateError(); return Page(); }
        if (result.Result == ChangeResult.Conflict)
        {
            VersionToken = Convert.ToBase64String(result.CurrentVersion ?? Array.Empty<byte>());
            ModelState.Remove(nameof(VersionToken));
            ModelState.AddModelError("", "Конфлікт редагування: інший користувач уже змінив цей фільм. Перевірте дані та, якщо бажаєте, збережіть повторно.");
            return Page();
        }
        TempData["Message"] = "Зміни збережено.";
        return RedirectToPage("./Index");
    }
}
