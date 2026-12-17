namespace MovieCatalog.Models;

// Потокобезпечне навчальне сховище. Дані не зберігаються після перезапуску.
public enum StoreResult { Success, Duplicate, NotFound }

public static class MovieStore
{
    private static readonly object Gate = new();
    private static readonly List<Movie> Items = DemoMovies.Create();
    private static int NextId = Items.Max(m => m.Id) + 1;

    private static Movie Copy(Movie m) => new()
    {
        Id = m.Id, Title = m.Title, GenreName = m.GenreName, Year = m.Year,
        Duration = m.Duration, Director = m.Director, Rating = m.Rating, PremiereDate = m.PremiereDate
    };
    public static List<Movie> GetAll()
    {
        lock (Gate) { return Items.Select(Copy).ToList(); }
    }
    public static Movie? Find(int id)
    {
        lock (Gate)
        {
            var m = Items.FirstOrDefault(x => x.Id == id);
            return m is null ? null : Copy(m);
        }
    }
    private static bool Duplicate(Movie input, int exceptId = 0) =>
        Items.Any(m => m.Id != exceptId && m.Year == input.Year &&
            string.Equals(m.Title.Trim(), input.Title.Trim(), StringComparison.OrdinalIgnoreCase));

    public static StoreResult TryAdd(Movie input)
    {
        lock (Gate)
        {
            if (Duplicate(input)) return StoreResult.Duplicate;
            var m = Copy(input);
            m.Title = m.Title.Trim();
            m.Id = NextId++;
            Items.Add(m);
            return StoreResult.Success;
        }
    }
    public static StoreResult TryUpdate(int id, Movie input)
    {
        lock (Gate)
        {
            var index = Items.FindIndex(m => m.Id == id);
            if (index < 0) return StoreResult.NotFound;
            if (Duplicate(input, id)) return StoreResult.Duplicate;
            var movie = Copy(input);
            movie.Id = id;
            movie.Title = movie.Title.Trim();
            Items[index] = movie;
            return StoreResult.Success;
        }
    }
    public static bool Remove(int id)
    {
        lock (Gate) { return Items.RemoveAll(m => m.Id == id) > 0; }
    }
    public static bool Rate(int id, decimal rating)
    {
        lock (Gate)
        {
            var m = Items.FirstOrDefault(x => x.Id == id);
            if (m is null || rating < 1 || rating > 10) return false;
            m.Rating = rating;
            return true;
        }
    }
}
