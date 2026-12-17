using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using MovieCatalog.Data;
namespace MovieCatalog.Pages.Genres;
public class GenreInput
{
    [Display(Name = "Назва")]
    [Required(ErrorMessage = "Введіть назву жанру.")]
    [StringLength(100, ErrorMessage = "Не більше 100 символів.")]
    public string Name { get; set; } = "";
    [Display(Name = "Опис")]
    [StringLength(500, ErrorMessage = "Не більше 500 символів.")]
    public string? Description { get; set; }
}
public abstract class GenreFormModel(AppDbContext db) : PageModel
{
    protected AppDbContext Db { get; } = db;
    [BindProperty] public GenreInput Input { get; set; } = new();
    protected void Duplicate() => ModelState.AddModelError("Input.Name", "Жанр із такою назвою уже існує.");
    protected async Task<bool> ValidateInput(int id = 0)
    {
        if (!ModelState.IsValid) return false;
        Input.Name = Input.Name.Trim();
        if (await Db.Genres.AnyAsync(g => g.Id != id && g.Name == Input.Name)) Duplicate();
        return ModelState.IsValid;
    }
    protected static bool IsDuplicate(DbUpdateException ex) =>
        ex.GetBaseException() is SqlException { Number: 2601 or 2627 };
}
