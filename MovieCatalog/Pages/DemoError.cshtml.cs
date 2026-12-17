using Microsoft.AspNetCore.Mvc.RazorPages;
namespace MovieCatalog.Pages;
public class DemoErrorModel : PageModel
{
    public void OnGet() => throw new InvalidOperationException("Тестова помилка навчального застосунку.");
}
