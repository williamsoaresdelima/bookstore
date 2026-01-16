using Bookstore.Application.Abstractions;
using Bookstore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Bookstore.Infrastructure.Persistence.Seeding;

internal sealed class LivroRelacionamentosEPrecosSeeder(
    BookstoreDbContext db,
    ILogger<LivroRelacionamentosEPrecosSeeder> logger) : IDbSeeder
{
    public int Order => 50;

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        // lookups
        var canais = await db.CanaisCompra.AsNoTracking().ToListAsync(cancellationToken);
        var autores = await db.Autores.AsNoTracking().ToListAsync(cancellationToken);
        var assuntos = await db.Assuntos.AsNoTracking().ToListAsync(cancellationToken);
        var livros = await db.Livros.AsNoTracking().ToListAsync(cancellationToken);

        var canalByName = canais
            .GroupBy(x => x.Nome, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        var autorByName = autores
            .GroupBy(x => x.Nome, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        var assuntoByDescricao = assuntos
            .GroupBy(x => x.Descricao, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        var livroByKey = livros
            .GroupBy(x => LivroKey.Create(x.Titulo, x.Editora, x.Edicao, x.AnoPublicacao))
            .ToDictionary(g => g.Key, g => g.First());

        // existing join keys
        var existingLivroAutores = await db.LivroAutores
            .AsNoTracking()
            .Select(x => new { x.LivroCodL, x.AutorCodAu })
            .ToListAsync(cancellationToken);
        var livroAutorKeys = existingLivroAutores
            .Select(x => (x.LivroCodL, x.AutorCodAu))
            .ToHashSet();

        var existingLivroAssuntos = await db.LivroAssuntos
            .AsNoTracking()
            .Select(x => new { x.LivroCodL, x.AssuntoCodAs })
            .ToListAsync(cancellationToken);
        var livroAssuntoKeys = existingLivroAssuntos
            .Select(x => (x.LivroCodL, x.AssuntoCodAs))
            .ToHashSet();

        var existingLivroPrecos = await db.LivroPrecos
            .AsNoTracking()
            .Select(x => new { x.LivroCodL, x.CanalCodCanal, x.Preco })
            .ToListAsync(cancellationToken);
        var livroPrecoByKey = existingLivroPrecos
            .GroupBy(x => (x.LivroCodL, x.CanalCodCanal))
            .ToDictionary(g => g.Key, g => g.First().Preco);

        var livroAutoresToAdd = new List<LivroAutor>();
        var livroAssuntosToAdd = new List<LivroAssunto>();
        var livroPrecosToAdd = new List<LivroPreco>();

        var anyPriceUpdates = false;

        foreach (var seed in SeedData.Livros)
        {
            var key = LivroKey.Create(seed.Titulo, seed.Editora, seed.Edicao, seed.AnoPublicacao);
            if (!livroByKey.TryGetValue(key, out var livro))
            {
                logger.LogWarning("Seed missing Livro in lookup: {Titulo} ({Editora}, {Edicao}, {Ano}).", seed.Titulo, seed.Editora, seed.Edicao, seed.AnoPublicacao);
                continue;
            }

            foreach (var autorNome in seed.Autores)
            {
                if (!autorByName.TryGetValue(autorNome, out var autor))
                {
                    logger.LogWarning("Seed missing Autor in lookup: {Nome}.", autorNome);
                    continue;
                }

                var joinKey = (livro.CodL, autor.CodAu);
                if (!livroAutorKeys.Contains(joinKey))
                {
                    livroAutorKeys.Add(joinKey);
                    livroAutoresToAdd.Add(new LivroAutor { LivroCodL = livro.CodL, AutorCodAu = autor.CodAu });
                }
            }

            foreach (var assuntoDescricao in seed.Assuntos)
            {
                if (!assuntoByDescricao.TryGetValue(assuntoDescricao, out var assunto))
                {
                    logger.LogWarning("Seed missing Assunto in lookup: {Descricao}.", assuntoDescricao);
                    continue;
                }

                var joinKey = (livro.CodL, assunto.CodAs);
                if (!livroAssuntoKeys.Contains(joinKey))
                {
                    livroAssuntoKeys.Add(joinKey);
                    livroAssuntosToAdd.Add(new LivroAssunto { LivroCodL = livro.CodL, AssuntoCodAs = assunto.CodAs });
                }
            }

            foreach (var kvp in seed.PrecosPorCanal)
            {
                if (!canalByName.TryGetValue(kvp.Key, out var canal))
                {
                    logger.LogWarning("Seed missing Canal_Compra in lookup: {Nome}.", kvp.Key);
                    continue;
                }

                if (kvp.Value < 0)
                {
                    logger.LogWarning("Seed skipped negative price for Livro {Titulo} / Canal {Canal}: {Preco}.", seed.Titulo, kvp.Key, kvp.Value);
                    continue;
                }

                var priceKey = (livro.CodL, canal.CodCanal);
                if (!livroPrecoByKey.TryGetValue(priceKey, out var existingPreco))
                {
                    livroPrecoByKey[priceKey] = kvp.Value;
                    livroPrecosToAdd.Add(new LivroPreco
                    {
                        LivroCodL = livro.CodL,
                        CanalCodCanal = canal.CodCanal,
                        Preco = kvp.Value,
                    });
                }
                else if (existingPreco != kvp.Value)
                {
                    // Update existing price to the seed value
                    var tracked = await db.LivroPrecos
                        .FirstOrDefaultAsync(x => x.LivroCodL == livro.CodL && x.CanalCodCanal == canal.CodCanal, cancellationToken);
                    if (tracked is not null)
                    {
                        tracked.Preco = kvp.Value;
                        anyPriceUpdates = true;
                    }
                }
            }
        }

        if (livroAutoresToAdd.Count > 0)
        {
            await db.LivroAutores.AddRangeAsync(livroAutoresToAdd, cancellationToken);
            logger.LogInformation("Seeded {Count} rows into Livro_Autor.", livroAutoresToAdd.Count);
        }
        else
        {
            logger.LogInformation("Seed skipped: Livro_Autor already contains default rows.");
        }

        if (livroAssuntosToAdd.Count > 0)
        {
            await db.LivroAssuntos.AddRangeAsync(livroAssuntosToAdd, cancellationToken);
            logger.LogInformation("Seeded {Count} rows into Livro_Assunto.", livroAssuntosToAdd.Count);
        }
        else
        {
            logger.LogInformation("Seed skipped: Livro_Assunto already contains default rows.");
        }

        if (livroPrecosToAdd.Count > 0)
        {
            await db.LivroPrecos.AddRangeAsync(livroPrecosToAdd, cancellationToken);
            logger.LogInformation("Seeded {Count} rows into Livro_Preco.", livroPrecosToAdd.Count);
        }
        else
        {
            logger.LogInformation("Seed skipped: Livro_Preco already contains default rows.");
        }

        if (livroAutoresToAdd.Count == 0 && livroAssuntosToAdd.Count == 0 && livroPrecosToAdd.Count == 0 && !anyPriceUpdates)
        {
            return;
        }

        await db.SaveChangesAsync(cancellationToken);
    }

    private readonly record struct LivroKey(string Titulo, string Editora, int Edicao, string AnoPublicacao)
    {
        public static LivroKey Create(string titulo, string editora, int edicao, string anoPublicacao)
            => new(titulo.Trim(), editora.Trim(), edicao, anoPublicacao.Trim());
    }
}
