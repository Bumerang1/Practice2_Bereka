using Microsoft.AspNetCore.Mvc.RazorPages;
using MovieCatalog.Services;
namespace MovieCatalog.Pages.Genres;
public class InfoModel(ICatalogService catalog) : PageModel
{
    public List<GenreRow> Genres { get; private set; } = new();
    public string? Genre { get; private set; }
    public async Task OnGetAsync(string? genre)
    {
        Genre = genre;
        Genres = await catalog.GetGenreRowsAsync(genre);
    }
}
