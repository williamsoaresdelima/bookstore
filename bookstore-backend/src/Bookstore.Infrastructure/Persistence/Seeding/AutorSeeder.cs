using Bookstore.Application.Abstractions;
using Bookstore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Bookstore.Infrastructure.Persistence.Seeding;

internal sealed class AutorSeeder(BookstoreDbContext db, ILogger<AutorSeeder> logger) : IDbSeeder
{
    public int Order => 20;

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        var existingNames = await db.Autores
            .AsNoTracking()
            .Select(x => x.Nome)
            .ToListAsync(cancellationToken);

        var existing = existingNames.ToHashSet(StringComparer.OrdinalIgnoreCase);

        var toAdd = SeedData.AutorNames
            .Where(n => !existing.Contains(n))
            .Select(n => new Autor { Nome = n })
            .ToList();

        if (toAdd.Count == 0)
        {
            logger.LogInformation("Seed skipped: Autor already contains default rows.");
            return;
        }

        await db.Autores.AddRangeAsync(toAdd, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Seeded {Count} rows into Autor.", toAdd.Count);
    }
}
