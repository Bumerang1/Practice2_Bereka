using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace MovieCatalog.Models;
public sealed class MovieRating
{
    public int MovieId { get; set; }
    public Movie Movie { get; set; } = null!;
    public string UserId { get; set; } = "";
    public IdentityUser User { get; set; } = null!;
    [Range(1, 10)]
    public int Value { get; set; }
}
