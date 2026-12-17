namespace MovieCatalog.Models;

public static class DemoMovies
{
    public static List<Genre> Genres() => new()
    {
        new() { Id = 1, Name = "Драма", Description = "Історії про людські долі та переживання." },
        new() { Id = 2, Name = "Фантастика", Description = "Вигадані світи, технології та незвичайні події." },
        new() { Id = 3, Name = "Пригоди", Description = "Мандрівки, пошуки та випробування." },
        new() { Id = 4, Name = "Комедія", Description = "Гумористичні історії." },
        new() { Id = 5, Name = "Детектив", Description = "Розслідування та загадки." }
    };
    public static List<Movie> Create() => new()
    {
        new() { Id = 1, Title = "Останній сеанс", GenreId = 1, Year = 2021, Duration = 108, Director = "Олена Коваль", Rating = 8.2m },
        new() { Id = 2, Title = "Орбіта тиші", GenreId = 2, Year = 2024, Duration = 126, Director = "Максим Левченко", Rating = 8.8m },
        new() { Id = 3, Title = "Дорога до моря", GenreId = 3, Year = 2019, Duration = 96, Director = "Ірина Савчук", Rating = 7.4m },
        new() { Id = 4, Title = "Кава о сьомій", GenreId = 4, Year = 2023, Duration = 89, Director = "Андрій Бондар", Rating = 7.6m },
        new() { Id = 5, Title = "Сліди на склі", GenreId = 5, Year = 2022, Duration = 114, Director = "Марія Гнатюк", Rating = 8.1m },
        new() { Id = 6, Title = "Після дощу", GenreId = 1, Year = 2020, Duration = 102, Director = "Олена Коваль", Rating = 7.9m },
        new() { Id = 7, Title = "Місто без меж", GenreId = 2, Year = 2025, Duration = 135, Director = "Максим Левченко", Rating = 8.5m },
        new() { Id = 8, Title = "Теплий вітер", GenreId = 1, Year = 2022, Duration = 101, Director = "Ірина Савчук", Rating = 7.8m },
        new() { Id = 9, Title = "Загублена карта", GenreId = 3, Year = 2023, Duration = 110, Director = "Андрій Бондар", Rating = 8.0m },
        new() { Id = 10, Title = "Код опівночі", GenreId = 5, Year = 2024, Duration = 117, Director = "Марія Гнатюк", Rating = 8.4m }
    };
}
