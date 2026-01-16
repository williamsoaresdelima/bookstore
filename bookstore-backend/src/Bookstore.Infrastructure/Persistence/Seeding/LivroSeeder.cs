using Bookstore.Application.Abstractions;
using Bookstore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Bookstore.Infrastructure.Persistence.Seeding;

internal sealed class LivroSeeder(BookstoreDbContext db, ILogger<LivroSeeder> logger) : IDbSeeder
{
    public int Order => 40;

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        var existing = await db.Livros
            .AsNoTracking()
            .Select(l => new { l.Titulo, l.Editora, l.Edicao, l.AnoPublicacao })
            .ToListAsync(cancellationToken);

        var keys = existing
            .Select(x => LivroKey.Create(x.Titulo, x.Editora, x.Edicao, x.AnoPublicacao))
            .ToHashSet();

        var toAdd = SeedData.Livros
            .Where(s => !keys.Contains(LivroKey.Create(s.Titulo, s.Editora, s.Edicao, s.AnoPublicacao)))
            .Select(s => new Livro
            {
                Titulo = s.Titulo,
                Editora = s.Editora,
                Edicao = s.Edicao,
                AnoPublicacao = s.AnoPublicacao,
            })
            .ToList();

        if (toAdd.Count == 0)
        {
            logger.LogInformation("Seed skipped: Livro already contains default rows.");
            return;
        }

        await db.Livros.AddRangeAsync(toAdd, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Seeded {Count} rows into Livro.", toAdd.Count);
    }

    private readonly record struct LivroKey(string Titulo, string Editora, int Edicao, string AnoPublicacao)
    {
        public static LivroKey Create(string titulo, string editora, int edicao, string anoPublicacao)
            => new(titulo.Trim(), editora.Trim(), edicao, anoPublicacao.Trim());
    }
}
