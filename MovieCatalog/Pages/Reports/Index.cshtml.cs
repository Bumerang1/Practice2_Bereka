using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MovieCatalog.Data;

namespace MovieCatalog.Pages.Reports;
public class IndexModel(AppDbContext db) : PageModel
{
    public record GenreStat(string Genre, int Count, decimal AverageRating, int TotalDuration);
    public List<GenreStat> Stats { get; private set; } = new();
    public async Task OnGetAsync()
    {
        var groups = await db.Movies.AsNoTracking().GroupBy(m => m.GenreId)
            .Select(g => new { Id = g.Key, Count = g.Count(), Avg = g.Average(m => m.Rating), Duration = g.Sum(m => m.Duration) })
            .ToDictionaryAsync(g => g.Id);
        var genres = await db.Genres.AsNoTracking().OrderBy(g => g.Name).ToListAsync();
        Stats = genres.Select(g => groups.TryGetValue(g.Id, out var stat)
            ? new GenreStat(g.Name, stat.Count, stat.Avg, stat.Duration)
            : new GenreStat(g.Name, 0, 0, 0)).ToList();
    }
}
