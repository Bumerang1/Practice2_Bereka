using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MovieCatalog.Data;
public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var folder = Directory.GetCurrentDirectory();
        if (!File.Exists(Path.Combine(folder, "appsettings.json")))
            folder = Path.Combine(folder, "MovieCatalog");
        var config = new ConfigurationBuilder().SetBasePath(folder)
            .AddJsonFile("appsettings.json").AddEnvironmentVariables().Build();
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer(config.GetConnectionString("Catalog")).Options;
        return new AppDbContext(options);
    }
}
