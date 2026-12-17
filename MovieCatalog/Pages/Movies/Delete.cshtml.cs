using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MovieCatalog.Models;
using MovieCatalog.Services;
namespace MovieCatalog.Pages.Movies;
public class DeleteModel(ICatalogService catalog) : PageModel
{
    public Movie Movie { get; private set; } = new();
    [BindProperty] public string? VersionToken { get; set; }
    public async Task<IActionResult> OnGetAsync(int id)
    {
        var movie = await catalog.GetMovieAsync(id);
        if (movie is null) return NotFound();
        Movie = movie;
        VersionToken = Convert.ToBase64String(movie.RowVersion ?? Array.Empty<byte>());
        return Page();
    }
    public async Task<IActionResult> OnPostAsync(int id)
    {
        var movie = await catalog.GetMovieAsync(id);
        if (movie is null) return NotFound();
        Movie = movie;
        byte[] token;
        try { token = Convert.FromBase64String(VersionToken ?? ""); }
        catch (FormatException) { return BadRequest(); }
        if (token.Length != 8) return BadRequest();
        var result = await catalog.DeleteMovieAsync(id, token);
        if (result == ChangeResult.NotFound) return NotFound();
        if (result == ChangeResult.Conflict)
        {
            ModelState.AddModelError("", "Запис уже змінено або видалено. Поверніться до каталогу та повторіть дію.");
            return Page();
        }
        TempData["Message"] = "Фільм видалено.";
        return RedirectToPage("./Index");
    }
}
