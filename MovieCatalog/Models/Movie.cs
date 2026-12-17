namespace MovieCatalog.Models;

public class Movie
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string GenreName { get; set; } = "";
    public int Year { get; set; }
    public int Duration { get; set; }
    public string Director { get; set; } = "";
    public decimal Rating { get; set; }
}
