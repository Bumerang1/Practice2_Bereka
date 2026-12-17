using Microsoft.AspNetCore.Mvc;
using MovieCatalog.Models;

namespace MovieCatalog.Pages.Movies;

public class CreateModel : MovieFormModel
{
    public void OnGet() { }
    public IActionResult OnPost()
    {
        if (!ModelState.IsValid) return Page();
        if (MovieStore.TryAdd(Input) == StoreResult.Duplicate)
        {
            AddDuplicateError();
            return Page();
        }
        TempData["Message"] = "Фільм додано успішно.";
        return RedirectToPage("./Index");
    }
}
