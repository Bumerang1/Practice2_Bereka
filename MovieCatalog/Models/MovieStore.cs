namespace MovieCatalog.Models;

// Потокобезпечне навчальне сховище. Дані не зберігаються після перезапуску.
public static class MovieStore
{
    private static readonly object Gate = new();
    private static readonly List<Movie> Items = DemoMovies.Create();
    private static int NextId = Items.Max(m => m.Id) + 1;

    private static Movie Copy(Movie m) => new()
    {
        Id = m.Id, Title = m.Title, GenreName = m.GenreName, Year = m.Year,
        Duration = m.Duration, Director = m.Director, Rating = m.Rating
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
    public static int Add(Movie input)
    {
        lock (Gate)
        {
            var m = Copy(input);
            m.Id = NextId++;
            Items.Add(m);
            return m.Id;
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
