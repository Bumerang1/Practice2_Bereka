using Microsoft.AspNetCore.Mvc.RazorPages;
using MovieCatalog.Services;

namespace MovieCatalog.Pages.Reports;
public class IndexModel(ICatalogService catalog) : PageModel
{
    public List<GenreStat> Stats { get; private set; } = new();
    public async Task OnGetAsync() => Stats = await catalog.GetStatsAsync();
}
