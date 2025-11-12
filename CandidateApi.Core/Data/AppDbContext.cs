using CandidateApi.Core.Domain;
using Microsoft.EntityFrameworkCore;

namespace CandidateApi.Core.Data;

public class AppDbContext : DbContext
{
    public DbSet<Country> Countries => Set<Country>();
    public DbSet<User> Users => Set<User>();
    public DbSet<LogEntry> Logs => Set<LogEntry>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
}

public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        if (!db.Users.Any())
        {
            db.Users.AddRange(new User { Username = "admin", Password = "123456", Role = "Admin" },
                              new User { Username = "user", Password = "userpass", Role = "User" });
            db.SaveChanges();
        }

        if (!db.Countries.Any())
        {
            var brazil = new CandidateApi.Core.Domain.Country { Name = "Brazil", IsoCode = "BR" };

            var usa = new CandidateApi.Core.Domain.Country { Name = "United States", IsoCode = "US" };

            db.Countries.AddRange(brazil, usa);
            db.SaveChanges();
        }
    }
}