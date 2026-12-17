using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MovieCatalog.Data;
namespace MovieCatalog.Pages.Genres;
public class InfoModel(AppDbContext db) : PageModel
{
    public record GenreRow(int Id, string Name, string Description, int Count);
    public List<GenreRow> Genres { get; private set; } = new();
    public string? Genre { get; private set; }
    public async Task OnGetAsync(string? genre)
    {
        Genre = genre;
        var query = db.Genres.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(genre)) query = query.Where(g => g.Name == genre);
        Genres = await query.OrderBy(g => g.Name).Select(g => new GenreRow(g.Id, g.Name, g.Description, g.Movies.Count)).ToListAsync();
    }
}
