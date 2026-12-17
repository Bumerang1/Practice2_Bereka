using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MovieCatalog.Models;

namespace MovieCatalog.Pages.Movies;

public class CreateModel : PageModel
{
    [BindProperty]
    public Movie Input { get; set; } = new() { Year = DateTime.Now.Year, Duration = 90 };
    public void OnGet() { }
    public IActionResult OnPost()
    {
        if (string.IsNullOrWhiteSpace(Input.Title))
            ModelState.AddModelError("Input.Title", "Введіть назву.");
        if (Input.Year < 1895 || Input.Year > DateTime.Now.Year)
            ModelState.AddModelError("Input.Year", $"Рік має бути від 1895 до {DateTime.Now.Year}.");
        if (Input.Duration < 1 || Input.Duration > 600)
            ModelState.AddModelError("Input.Duration", "Тривалість має бути від 1 до 600 хв.");
        if (Input.Rating < 0 || Input.Rating > 10)
            ModelState.AddModelError("Input.Rating", "Рейтинг має бути від 0 до 10.");
        if (!ModelState.IsValid) return Page();
        MovieStore.Add(Input);
        TempData["Message"] = "Фільм додано успішно.";
        return RedirectToPage("./Index");
    }
}
