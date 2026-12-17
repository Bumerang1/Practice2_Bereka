using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MovieCatalog.Pages;

public class AboutModel : PageModel
{
    public DateTime ServerTime { get; private set; }
    public void OnGet()
    {
        ServerTime = DateTime.Now;
    }
}
