using Microsoft.EntityFrameworkCore;
using SMS.Infrastructure.Data;

namespace SMS.Api.Extensions;

/// <summary>
/// Extension methods for configuring database
/// </summary>
public static class DatabaseExtensions
{
    /// <summary>
    /// Adds database context with SQL Server
    /// </summary>
    public static IServiceCollection AddDatabaseConfiguration(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        return services;
    }

    /// <summary>
    /// Initializes the database with seed data
    /// </summary>
    public static async Task InitializeDatabaseAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        
        try
        {
            await DbInitializer.InitializeAsync(scope.ServiceProvider);
        }
        catch (Exception ex)
        {
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            logger.LogError(ex, "An error occurred while initializing the database");
        }
    }
}
