using Microsoft.AspNetCore.Mvc.RazorPages;
namespace MovieCatalog.Pages.Genres;
public class InfoModel : PageModel
{
    public string? Genre { get; private set; }
    public void OnGet(string? genre) { Genre = genre; }
}
