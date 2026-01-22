using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
 
namespace SMS.Infrastructure.Data;
 
/// <summary>
/// Design-time DbContext factory for EF Core tooling (migrations, etc.).
/// This avoids relying on the API project/host during migration scaffolding.
/// </summary>
public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var apiSettingsDir = TryFindApiSettingsDirectory();
 
        IConfigurationRoot configuration = new ConfigurationBuilder()
            .SetBasePath(apiSettingsDir ?? Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddEnvironmentVariables()
            .Build();
 
        var connectionString =
            configuration.GetConnectionString("DefaultConnection")
            ?? "Server=(localdb)\\MSSQLLocalDB;Database=Schooling;Trusted_Connection=True;MultipleActiveResultSets=True;TrustServerCertificate=True";
 
        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
        optionsBuilder.UseSqlServer(connectionString);
 
        return new ApplicationDbContext(optionsBuilder.Options);
    }
 
    private static string? TryFindApiSettingsDirectory()
    {
        // Walk up a few levels and try common locations for the API project.
        var current = new DirectoryInfo(Directory.GetCurrentDirectory());
        for (var i = 0; i < 8 && current != null; i++)
        {
            var candidate1 = Path.Combine(current.FullName, "src", "SMS.Api");
            if (File.Exists(Path.Combine(candidate1, "appsettings.json")))
                return candidate1;
 
            var candidate2 = Path.Combine(current.FullName, "SMS.Api");
            if (File.Exists(Path.Combine(candidate2, "appsettings.json")))
                return candidate2;
 
            current = current.Parent;
        }
 
        return null;
    }
}

