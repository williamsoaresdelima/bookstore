using Bookstore.Application.Abstractions;
using Bookstore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Bookstore.Infrastructure.Persistence.Seeding;

internal sealed class AssuntoSeeder(BookstoreDbContext db, ILogger<AssuntoSeeder> logger) : IDbSeeder
{
    public int Order => 30;

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        var existingDescriptions = await db.Assuntos
            .AsNoTracking()
            .Select(x => x.Descricao)
            .ToListAsync(cancellationToken);

        var existing = existingDescriptions.ToHashSet(StringComparer.OrdinalIgnoreCase);

        var toAdd = SeedData.AssuntoDescriptions
            .Where(d => !existing.Contains(d))
            .Select(d => new Assunto { Descricao = d })
            .ToList();

        if (toAdd.Count == 0)
        {
            logger.LogInformation("Seed skipped: Assunto already contains default rows.");
            return;
        }

        await db.Assuntos.AddRangeAsync(toAdd, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Seeded {Count} rows into Assunto.", toAdd.Count);
    }
}
