using System.ComponentModel.DataAnnotations;

namespace MovieCatalog.Models;

public class Movie
{
    public int Id { get; set; }

    [Display(Name = "Назва")]
    [Required(ErrorMessage = "Введіть назву фільму.")]
    [StringLength(200, MinimumLength = 1, ErrorMessage = "Назва має містити від 1 до 200 символів.")]
    public string Title { get; set; } = "";

    [Display(Name = "Жанр")]
    [Required(ErrorMessage = "Оберіть жанр.")]
    [RegularExpression("^(Драма|Фантастика|Пригоди|Комедія|Детектив)$", ErrorMessage = "Оберіть жанр із переліку.")]
    public string GenreName { get; set; } = "";

    [Display(Name = "Рік випуску")]
    [Required(ErrorMessage = "Введіть рік.")]
    [Range(1895, 9999, ErrorMessage = "Рік має бути не раніше 1895.")]
    [NotInFuture(ErrorMessage = "Рік випуску не може бути в майбутньому.")]
    public int Year { get; set; }

    [Display(Name = "Тривалість, хв")]
    [Required(ErrorMessage = "Введіть тривалість.")]
    [Range(1, 600, ErrorMessage = "Тривалість має бути від 1 до 600 хв.")]
    public int Duration { get; set; }

    [Display(Name = "Режисер")]
    [Required(ErrorMessage = "Введіть ім'я режисера.")]
    [StringLength(150, ErrorMessage = "Ім'я режисера має містити до 150 символів.")]
    public string Director { get; set; } = "";

    [Display(Name = "Рейтинг (0–10)")]
    [Required(ErrorMessage = "Введіть рейтинг.")]
    [Range(0, 10, ErrorMessage = "Рейтинг має бути від 0 до 10.")]
    public decimal Rating { get; set; }

    [Display(Name = "Дата прем'єри (необов'язково)")]
    [DataType(DataType.Date)]
    [NotInFuture(ErrorMessage = "Дата прем'єри не може бути в майбутньому.")]
    public DateTime? PremiereDate { get; set; }
}
