using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MovieCatalog.Models;
using MovieCatalog.Services;
namespace MovieCatalog.Pages.Movies;

public class DetailsModel(ICatalogService catalog) : PageModel
{
    public Movie Movie { get; private set; } = new();
    public RatingSummary Ratings { get; private set; } = new(null, null, 0);
    [BindProperty, Required(ErrorMessage = "Вкажіть оцінку."), Range(1, 10, ErrorMessage = "Оберіть оцінку від 1 до 10.")]
    public int? Rating { get; set; }
    private string? UserId => User.FindFirstValue(ClaimTypes.NameIdentifier);
    private async Task<bool> Load(int id)
    {
        var movie = await catalog.GetMovieAsync(id);
        if (movie is null) return false;
        Movie = movie;
        Ratings = await catalog.GetRatingsAsync(id, UserId);
        return true;
    }
    public async Task<IActionResult> OnGetAsync(int id)
    {
        if (!await Load(id)) return NotFound();
        Rating = Ratings.Own ?? 5;
        return Page();
    }
    public async Task<IActionResult> OnPostRateAsync(int id)
    {
        if (User.Identity?.IsAuthenticated != true || UserId is not string userId) return Challenge();
        if (!User.IsInRole("User") && !User.IsInRole("Admin")) return Forbid();
        if (!await Load(id)) return NotFound();
        if (!ModelState.IsValid || Rating is not int value) return Page();
        if (!await catalog.SaveRatingAsync(id, userId, value)) return NotFound();
        TempData["Message"] = Ratings.Own.HasValue ? "Вашу оцінку оновлено." : "Вашу оцінку додано.";
        return RedirectToPage(new { id });
    }
}
