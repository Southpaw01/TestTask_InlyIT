using Microsoft.EntityFrameworkCore;
using System.IO;
using TestTask_InlyIT_WPF.Data;

public class AppDbContext : DbContext
{
    public DbSet<MovieEntity> Movies { get; set; }
    public DbSet<GenreEntity> Genres { get; set; }
    public DbSet<CountryEntity> Countries { get; set; }

    private static string GetDatabasePath()
    {
        string folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "TestTask_InlyIT");

        if (!Directory.Exists(folder))
            Directory.CreateDirectory(folder);

        return Path.Combine(folder, "movies.db");
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        var dbPath = GetDatabasePath();
        optionsBuilder.UseSqlite($"Data Source={dbPath}");
    }

    public void EnsureDatabaseCreated()
    {
        Database.EnsureCreated();
    }

    public void EnsureDatabaseMigrated()
    {
        Database.Migrate();
    }
}
