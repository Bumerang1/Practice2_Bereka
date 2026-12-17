using System.ComponentModel.DataAnnotations;
namespace MovieCatalog.Models;

public class Genre
{
    public int Id { get; set; }
    [Display(Name = "Назва"), Required(ErrorMessage = "Введіть назву жанру."), StringLength(100, ErrorMessage = "Не більше 100 символів.")]
    public string Name { get; set; } = "";
    [Display(Name = "Опис"), StringLength(500, ErrorMessage = "Не більше 500 символів.")]
    public string Description { get; set; } = "";
    public List<Movie> Movies { get; set; } = new();
}
