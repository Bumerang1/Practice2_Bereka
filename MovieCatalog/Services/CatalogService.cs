using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MovieCatalog.Data;
using MovieCatalog.Models;

namespace MovieCatalog.Services;

public sealed class CatalogService(AppDbContext db, ILogger<CatalogService> logger) : ICatalogService
{
    public Task<List<Genre>> GetGenresAsync() => db.Genres.AsNoTracking().OrderBy(g => g.Name).ToListAsync();
    public Task<List<GenreRow>> GetGenreRowsAsync(string? name)
    {
        var query = db.Genres.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(name)) query = query.Where(g => g.Name == name);
        return query.OrderBy(g => g.Name).Select(g => new GenreRow(g.Id, g.Name, g.Description, g.Movies.Count)).ToListAsync();
    }

    public async Task<List<GenreStat>> GetStatsAsync()
    {
        var groups = await db.Movies.AsNoTracking().GroupBy(m => m.GenreId)
            .Select(g => new { Id = g.Key, Count = g.Count(), Avg = g.Average(m => m.Rating), Duration = g.Sum(m => m.Duration) })
            .ToDictionaryAsync(g => g.Id);
        return (await GetGenresAsync()).Select(g => groups.TryGetValue(g.Id, out var stat)
            ? new GenreStat(g.Name, stat.Count, stat.Avg, stat.Duration)
            : new GenreStat(g.Name, 0, 0, 0)).ToList();
    }

    private IQueryable<Movie> Filter(CatalogFilter filter)
    {
        IQueryable<Movie> query = db.Movies.AsNoTracking().Include(m => m.Genre);
        if (filter.Empty) return query.Where(m => false);
        if (!string.IsNullOrWhiteSpace(filter.Search)) query = query.Where(m => m.Title.Contains(filter.Search.Trim()));
        if (filter.GenreId.HasValue) query = query.Where(m => m.GenreId == filter.GenreId.Value);
        if (filter.FromYear.HasValue) query = query.Where(m => m.Year >= filter.FromYear.Value);
        if (filter.ToYear.HasValue) query = query.Where(m => m.Year <= filter.ToYear.Value);
        return query;
    }
    private static IOrderedQueryable<Movie> Order(IQueryable<Movie> query, string sort) => sort switch
    {
        "title_desc" => query.OrderByDescending(m => m.Title).ThenBy(m => m.Id),
        "duration" => query.OrderBy(m => m.Duration).ThenBy(m => m.Id),
        "duration_desc" => query.OrderByDescending(m => m.Duration).ThenBy(m => m.Id),
        _ => query.OrderBy(m => m.Title).ThenBy(m => m.Id)
    };

    public async Task<CatalogResult> SearchAsync(CatalogFilter filter, int pageIndex, int pageSize)
    {
        var query = Filter(filter);
        var avg = await query.AverageAsync(m => (decimal?)m.Rating) ?? 0;
        return new CatalogResult(await PaginatedList<Movie>.CreateAsync(Order(query, filter.Sort), pageIndex, pageSize, logger), avg);
    }
    public Task<List<Movie>> ExportAsync(CatalogFilter filter) => Order(Filter(filter), filter.Sort).ToListAsync();
    public Task<Movie?> GetMovieAsync(int id) => db.Movies.AsNoTracking().Include(m => m.Genre).FirstOrDefaultAsync(m => m.Id == id);
    public Task<Genre?> GetGenreAsync(int id) => db.Genres.AsNoTracking().Include(g => g.Movies).FirstOrDefaultAsync(g => g.Id == id);
    public Task<bool> MovieExistsAsync(string title, int year, int exceptId) =>
        db.Movies.AnyAsync(m => m.Id != exceptId && m.Title == title && m.Year == year);
    public Task<bool> GenreExistsAsync(string name, int exceptId) =>
        db.Genres.AnyAsync(g => g.Id != exceptId && g.Name == name);

    private static bool Duplicate(DbUpdateException ex) => ex.GetBaseException() is SqlException { Number: 2601 or 2627 };
    private static void Copy(Movie source, Movie target)
    {
        target.Title = source.Title.Trim(); target.GenreId = source.GenreId; target.Year = source.Year;
        target.Duration = source.Duration; target.Director = source.Director; target.Rating = source.Rating;
        target.PremiereDate = source.PremiereDate;
    }

    public async Task<ChangeResult> CreateMovieAsync(Movie input)
    {
        var movie = new Movie();
        Copy(input, movie);
        db.Movies.Add(movie);
        try { await db.SaveChangesAsync(); return ChangeResult.Success; }
        catch (DbUpdateException ex) when (Duplicate(ex)) { return ChangeResult.Duplicate; }
    }
    public async Task<MovieChange> UpdateMovieAsync(int id, Movie input, byte[] version)
    {
        var movie = await db.Movies.FindAsync(id);
        if (movie is null) return new(ChangeResult.NotFound);
        if (movie.RowVersion is null || !version.SequenceEqual(movie.RowVersion))
            return new(ChangeResult.Conflict, movie.RowVersion);
        db.Entry(movie).Property(m => m.RowVersion).OriginalValue = version;
        Copy(input, movie);
        try { await db.SaveChangesAsync(); return new(ChangeResult.Success); }
        catch (DbUpdateConcurrencyException)
        {
            var current = await db.Entry(movie).GetDatabaseValuesAsync();
            return current is null ? new(ChangeResult.NotFound) : new(ChangeResult.Conflict, current.GetValue<byte[]>("RowVersion"));
        }
        catch (DbUpdateException ex) when (Duplicate(ex)) { return new(ChangeResult.Duplicate); }
    }
    public async Task<ChangeResult> DeleteMovieAsync(int id, byte[] version)
    {
        var movie = await db.Movies.FindAsync(id);
        if (movie is null) return ChangeResult.NotFound;
        if (movie.RowVersion is null || !version.SequenceEqual(movie.RowVersion)) return ChangeResult.Conflict;
        db.Entry(movie).Property(m => m.RowVersion).OriginalValue = version;
        db.Movies.Remove(movie);
        try { await db.SaveChangesAsync(); return ChangeResult.Success; }
        catch (DbUpdateConcurrencyException) { return ChangeResult.Conflict; }
    }

    public async Task<ChangeResult> CreateGenreAsync(string name, string description)
    {
        db.Genres.Add(new Genre { Name = name, Description = description });
        try { await db.SaveChangesAsync(); return ChangeResult.Success; }
        catch (DbUpdateException ex) when (Duplicate(ex)) { return ChangeResult.Duplicate; }
    }
    public async Task<ChangeResult> UpdateGenreAsync(int id, string name, string description)
    {
        var genre = await db.Genres.FindAsync(id);
        if (genre is null) return ChangeResult.NotFound;
        genre.Name = name; genre.Description = description;
        try { await db.SaveChangesAsync(); return ChangeResult.Success; }
        catch (DbUpdateException ex) when (Duplicate(ex)) { return ChangeResult.Duplicate; }
    }
    public async Task<ChangeResult> DeleteGenreAsync(int id)
    {
        var genre = await db.Genres.FindAsync(id);
        if (genre is null) return ChangeResult.NotFound;
        if (await db.Movies.AnyAsync(m => m.GenreId == id)) return ChangeResult.InUse;
        db.Genres.Remove(genre);
        try { await db.SaveChangesAsync(); return ChangeResult.Success; }
        catch (DbUpdateException ex) when (ex.GetBaseException() is SqlException { Number: 547 }) { return ChangeResult.InUse; }
        catch (DbUpdateConcurrencyException) { return ChangeResult.NotFound; }
    }

    public async Task<RatingSummary> GetRatingsAsync(int movieId, string? userId)
    {
        var query = db.MovieRatings.AsNoTracking().Where(r => r.MovieId == movieId);
        int? own = userId is null ? null : await query.Where(r => r.UserId == userId).Select(r => (int?)r.Value).SingleOrDefaultAsync();
        var stat = await query.GroupBy(r => r.MovieId).Select(g => new { Average = g.Average(r => (decimal)r.Value), Count = g.Count() }).SingleOrDefaultAsync();
        return new(own, stat?.Average, stat?.Count ?? 0);
    }
    public async Task<bool> SaveRatingAsync(int movieId, string userId, int value)
    {
        if (value is < 1 or > 10) throw new ArgumentOutOfRangeException(nameof(value));
        if (!await db.Movies.AnyAsync(m => m.Id == movieId)) return false;
        var own = db.MovieRatings.Where(r => r.MovieId == movieId && r.UserId == userId);
        if (await own.ExecuteUpdateAsync(s => s.SetProperty(r => r.Value, value)) > 0) return true;
        var rating = new MovieRating { MovieId = movieId, UserId = userId, Value = value };
        db.MovieRatings.Add(rating);
        try { await db.SaveChangesAsync(); return true; }
        catch (DbUpdateException ex) when (Duplicate(ex))
        {
            db.Entry(rating).State = EntityState.Detached;
            return await own.ExecuteUpdateAsync(s => s.SetProperty(r => r.Value, value)) > 0;
        }
        catch (DbUpdateException ex) when (ex.GetBaseException() is SqlException { Number: 547 })
        {
            return false;
        }
    }
}
