using Bookstore.Application.Abstractions.Repositories;
using Bookstore.Application.Common.Models;
using Bookstore.Application.Livros;
using Bookstore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bookstore.Infrastructure.Persistence.Repositories;

public sealed class LivroRepository(BookstoreDbContext db) : ILivroRepository
{
    public async Task<PagedResult<LivroListItemDto>> GetAllAsync(int page, int pageSize, CancellationToken cancellationToken)
    {
        var safePage = page < 1 ? 1 : page;
        var safePageSize = pageSize is < 1 or > 200 ? 20 : pageSize;

        var baseQuery = db.Livros.AsNoTracking().OrderBy(l => l.Titulo).ThenBy(l => l.CodL);
        var total = await baseQuery.CountAsync(cancellationToken);

        var items = await baseQuery
            .Skip((safePage - 1) * safePageSize)
            .Take(safePageSize)
            .Select(l => new LivroListItemDto(l.CodL, l.Titulo, l.Editora, l.Edicao, l.AnoPublicacao))
            .ToListAsync(cancellationToken);

        return new PagedResult<LivroListItemDto>(items, safePage, safePageSize, total);
    }

    public Task<LivroDto?> GetByIdAsync(int codL, CancellationToken cancellationToken)
    {
        return db.Livros
            .AsNoTracking()
            .Where(l => l.CodL == codL)
            .Select(l => new LivroDto(
                l.CodL,
                l.Titulo,
                l.Editora,
                l.Edicao,
                l.AnoPublicacao,
                l.Autores.OrderBy(x => x.Autor.Nome).Select(x => new LivroAutorDto(x.Autor.CodAu, x.Autor.Nome)).ToList(),
                l.Assuntos.OrderBy(x => x.Assunto.Descricao).Select(x => new LivroAssuntoDto(x.Assunto.CodAs, x.Assunto.Descricao)).ToList(),
                l.Precos.OrderBy(x => x.Canal.Nome).Select(x => new LivroPrecoDto(x.Canal.CodCanal, x.Canal.Nome, x.Preco)).ToList()
            ))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<LivroDto> CreateAsync(UpsertLivroModel model, CancellationToken cancellationToken)
    {
        var entity = new Livro
        {
            Titulo = model.Titulo.Trim(),
            Editora = model.Editora.Trim(),
            Edicao = model.Edicao,
            AnoPublicacao = model.AnoPublicacao.Trim()
        };

        foreach (var autorId in model.AutorIds.Distinct())
        {
            entity.Autores.Add(new LivroAutor { Livro = entity, AutorCodAu = autorId });
        }

        foreach (var assuntoId in model.AssuntoIds.Distinct())
        {
            entity.Assuntos.Add(new LivroAssunto { Livro = entity, AssuntoCodAs = assuntoId });
        }

        foreach (var price in model.Precos.GroupBy(p => p.CanalCodCanal).Select(g => g.Last()))
        {
            entity.Precos.Add(new LivroPreco { Livro = entity, CanalCodCanal = price.CanalCodCanal, Preco = price.Preco });
        }

        db.Livros.Add(entity);
        await db.SaveChangesAsync(cancellationToken);

        return await LoadLivroDto(entity.CodL, cancellationToken);
    }

    public async Task<LivroDto?> UpdateAsync(int codL, UpsertLivroModel model, CancellationToken cancellationToken)
    {
        var entity = await db.Livros
            .Include(l => l.Autores)
            .Include(l => l.Assuntos)
            .Include(l => l.Precos)
            .FirstOrDefaultAsync(l => l.CodL == codL, cancellationToken);

        if (entity is null)
        {
            return null;
        }

        entity.Titulo = model.Titulo.Trim();
        entity.Editora = model.Editora.Trim();
        entity.Edicao = model.Edicao;
        entity.AnoPublicacao = model.AnoPublicacao.Trim();

        entity.Autores.Clear();
        foreach (var autorId in model.AutorIds.Distinct())
        {
            entity.Autores.Add(new LivroAutor { LivroCodL = entity.CodL, AutorCodAu = autorId });
        }

        entity.Assuntos.Clear();
        foreach (var assuntoId in model.AssuntoIds.Distinct())
        {
            entity.Assuntos.Add(new LivroAssunto { LivroCodL = entity.CodL, AssuntoCodAs = assuntoId });
        }

        entity.Precos.Clear();
        foreach (var price in model.Precos.GroupBy(p => p.CanalCodCanal).Select(g => g.Last()))
        {
            entity.Precos.Add(new LivroPreco { LivroCodL = entity.CodL, CanalCodCanal = price.CanalCodCanal, Preco = price.Preco });
        }

        await db.SaveChangesAsync(cancellationToken);

        return await LoadLivroDto(entity.CodL, cancellationToken);
    }

    public async Task<bool> DeleteAsync(int codL, CancellationToken cancellationToken)
    {
        var entity = await db.Livros.FirstOrDefaultAsync(l => l.CodL == codL, cancellationToken);
        if (entity is null)
        {
            return false;
        }

        var livroAutores = await db.LivroAutores.Where(x => x.LivroCodL == codL).ToListAsync(cancellationToken);
        if (livroAutores.Count > 0)
        {
            db.LivroAutores.RemoveRange(livroAutores);
        }

        var livroAssuntos = await db.LivroAssuntos.Where(x => x.LivroCodL == codL).ToListAsync(cancellationToken);
        if (livroAssuntos.Count > 0)
        {
            db.LivroAssuntos.RemoveRange(livroAssuntos);
        }

        var livroPrecos = await db.LivroPrecos.Where(x => x.LivroCodL == codL).ToListAsync(cancellationToken);
        if (livroPrecos.Count > 0)
        {
            db.LivroPrecos.RemoveRange(livroPrecos);
        }

        db.Livros.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    private Task<LivroDto> LoadLivroDto(int codL, CancellationToken cancellationToken)
    {
        return db.Livros
            .AsNoTracking()
            .Where(l => l.CodL == codL)
            .Select(l => new LivroDto(
                l.CodL,
                l.Titulo,
                l.Editora,
                l.Edicao,
                l.AnoPublicacao,
                l.Autores.OrderBy(x => x.Autor.Nome).Select(x => new LivroAutorDto(x.Autor.CodAu, x.Autor.Nome)).ToList(),
                l.Assuntos.OrderBy(x => x.Assunto.Descricao).Select(x => new LivroAssuntoDto(x.Assunto.CodAs, x.Assunto.Descricao)).ToList(),
                l.Precos.OrderBy(x => x.Canal.Nome).Select(x => new LivroPrecoDto(x.Canal.CodCanal, x.Canal.Nome, x.Preco)).ToList()
            ))
            .FirstAsync(cancellationToken);
    }
}
