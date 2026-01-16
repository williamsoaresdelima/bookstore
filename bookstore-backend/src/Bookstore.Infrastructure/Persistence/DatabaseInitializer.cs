using Bookstore.Application.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Bookstore.Infrastructure.Persistence;

public sealed class DatabaseInitializer(
    BookstoreDbContext db,
    IEnumerable<IDbSeeder> seeders,
    IConfiguration configuration,
    ILogger<DatabaseInitializer> logger) : IDatabaseInitializer
{
    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        var applyMigrations = !bool.TryParse(configuration["Database:ApplyMigrationsOnStartup"], out var apply) || apply;
        var runSeeds = !bool.TryParse(configuration["Database:SeedOnStartup"], out var seed) || seed;

        if (applyMigrations)
        {
            logger.LogInformation("Applying EF Core migrations...");
            await db.Database.MigrateAsync(cancellationToken);
        }

        if (runSeeds)
        {
            logger.LogInformation("Seeding database...");
            await SeedAsync(seeders, cancellationToken);
        }
    }

    private async Task SeedAsync(IEnumerable<IDbSeeder> allSeeders, CancellationToken cancellationToken)
    {
        foreach (var seeder in allSeeders.OrderBy(s => s.Order))
        {
            try
            {
                await seeder.SeedAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                logger.LogWarning(ex, "Seeder {Seeder} encountered a DbUpdateException; continuing.", seeder.GetType().Name);
            }
        }
    }
}
