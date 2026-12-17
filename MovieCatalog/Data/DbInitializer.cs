using Microsoft.EntityFrameworkCore;
using MovieCatalog.Models;
namespace MovieCatalog.Data;
public static class DbInitializer
{
    public static async Task Seed(AppDbContext db)
    {
        // InitialCreate вже містить InsertData. Відновлення лише повністю порожньої БД.
        if (await db.Genres.AnyAsync() || await db.Movies.AnyAsync()) return;
        var genres = DemoMovies.Genres().ToDictionary(g => g.Id);
        foreach (var g in genres.Values) g.Id = 0;
        var movies = DemoMovies.Create();
        foreach (var m in movies)
        {
            m.Id = 0; m.Genre = genres[m.GenreId]; m.GenreId = 0;
        }
        db.Genres.AddRange(genres.Values);
        db.Movies.AddRange(movies);
        await db.SaveChangesAsync();
    }
}
