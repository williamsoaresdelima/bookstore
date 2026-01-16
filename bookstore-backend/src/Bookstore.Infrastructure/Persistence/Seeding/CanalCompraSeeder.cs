using Bookstore.Application.Abstractions;
using Bookstore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Bookstore.Infrastructure.Persistence.Seeding;

internal sealed class CanalCompraSeeder(BookstoreDbContext db, ILogger<CanalCompraSeeder> logger) : IDbSeeder
{
    public int Order => 10;

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        var existingNames = await db.CanaisCompra
            .AsNoTracking()
            .Select(x => x.Nome)
            .ToListAsync(cancellationToken);

        var existing = existingNames.ToHashSet(StringComparer.OrdinalIgnoreCase);

        var toAdd = SeedData.CanalCompraNames
            .Where(n => !existing.Contains(n))
            .Select(n => new CanalCompra { Nome = n })
            .ToList();

        if (toAdd.Count == 0)
        {
            logger.LogInformation("Seed skipped: Canal_Compra already contains default rows.");
            return;
        }

        await db.CanaisCompra.AddRangeAsync(toAdd, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Seeded {Count} rows into Canal_Compra.", toAdd.Count);
    }
}
