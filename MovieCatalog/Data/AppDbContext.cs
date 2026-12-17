using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using MovieCatalog.Models;

namespace MovieCatalog.Data;
public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<IdentityUser>(options)
{
    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<MovieRating> MovieRatings => Set<MovieRating>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);
        b.Entity<MovieRating>().HasKey(r => new { r.MovieId, r.UserId });
        b.Entity<MovieRating>().HasOne(r => r.Movie).WithMany().HasForeignKey(r => r.MovieId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<MovieRating>().HasOne(r => r.User).WithMany().HasForeignKey(r => r.UserId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<MovieRating>().ToTable(t => t.HasCheckConstraint("CK_MovieRatings_Value", "[Value] >= 1 AND [Value] <= 10"));
        b.Entity<Movie>().HasIndex(m => new { m.Title, m.Year }).IsUnique();
        b.Entity<Movie>().Property(m => m.Rating).HasPrecision(4, 2);
        b.Entity<Movie>().HasOne(m => m.Genre).WithMany(g => g.Movies)
            .HasForeignKey(m => m.GenreId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Genre>().HasIndex(g => g.Name).IsUnique();
        b.Entity<Genre>().HasData(DemoMovies.Genres().Select(g => new { g.Id, g.Name, g.Description }));
        b.Entity<Movie>().HasData(DemoMovies.Create().Select(m => new
        {
            m.Id, m.Title, m.Year, m.Duration, m.Director, m.GenreId, m.Rating, m.PremiereDate
        }));
        b.Entity<Movie>().Property(m => m.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
    }
}
