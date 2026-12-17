using Microsoft.AspNetCore.Mvc;
using MovieCatalog.Models;

namespace MovieCatalog.Pages.Movies;

public class EditModel : MovieFormModel
{
    public int MovieId { get; private set; }
    public IActionResult OnGet(int id)
    {
        var movie = MovieStore.Find(id);
        if (movie is null) return NotFound();
        MovieId = id;
        Input = movie;
        return Page();
    }
    public IActionResult OnPost(int id)
    {
        MovieId = id;
        if (MovieStore.Find(id) is null) return NotFound();
        if (!ModelState.IsValid) return Page();
        var result = MovieStore.TryUpdate(id, Input);
        if (result == StoreResult.NotFound) return NotFound();
        if (result == StoreResult.Duplicate)
        {
            AddDuplicateError();
            return Page();
        }
        TempData["Message"] = "Зміни збережено.";
        return RedirectToPage("./Index");
    }
}
