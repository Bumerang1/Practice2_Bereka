using MovieCatalog.Models;

namespace MovieCatalog.Services;

public record CatalogFilter(string? Search, int? GenreId, int? FromYear, int? ToYear, string Sort, bool Empty = false);
public record CatalogResult(PaginatedList<Movie> Movies, decimal AverageRating);
public record GenreRow(int Id, string Name, string Description, int Count);
public record GenreStat(string Genre, int Count, decimal AverageRating, int TotalDuration);
public record RatingSummary(int? Own, decimal? Average, int Count);
public enum ChangeResult { Success, NotFound, Duplicate, Conflict, InUse }
public record MovieChange(ChangeResult Result, byte[]? CurrentVersion = null);

public interface ICatalogService
{
    Task<List<Genre>> GetGenresAsync();
    Task<List<GenreRow>> GetGenreRowsAsync(string? name);
    Task<List<GenreStat>> GetStatsAsync();
    Task<CatalogResult> SearchAsync(CatalogFilter filter, int pageIndex, int pageSize);
    Task<List<Movie>> ExportAsync(CatalogFilter filter);
    Task<Movie?> GetMovieAsync(int id);
    Task<Genre?> GetGenreAsync(int id);
    Task<bool> MovieExistsAsync(string title, int year, int exceptId);
    Task<bool> GenreExistsAsync(string name, int exceptId);
    Task<ChangeResult> CreateMovieAsync(Movie input);
    Task<MovieChange> UpdateMovieAsync(int id, Movie input, byte[] version);
    Task<ChangeResult> DeleteMovieAsync(int id, byte[] version);
    Task<ChangeResult> CreateGenreAsync(string name, string description);
    Task<ChangeResult> UpdateGenreAsync(int id, string name, string description);
    Task<ChangeResult> DeleteGenreAsync(int id);
    Task<RatingSummary> GetRatingsAsync(int movieId, string? userId);
    Task<bool> SaveRatingAsync(int movieId, string userId, int value);
}
