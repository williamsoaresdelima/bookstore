using Bookstore.Application.Abstractions.Repositories;
using Bookstore.Application.Autores;
using Bookstore.Application.Common.Models;
using Bookstore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bookstore.Infrastructure.Persistence.Repositories;

public sealed class AutorRepository(BookstoreDbContext db) : IAutorRepository
{
    public async Task<PagedResult<AutorDto>> GetAllAsync(int page, int pageSize, CancellationToken cancellationToken)
    {
        var safePage = page < 1 ? 1 : page;
        var safePageSize = pageSize is < 1 or > 200 ? 20 : pageSize;

        var baseQuery = db.Autores.AsNoTracking().OrderBy(a => a.Nome).ThenBy(a => a.CodAu);
        var total = await baseQuery.CountAsync(cancellationToken);

        var items = await baseQuery
            .Skip((safePage - 1) * safePageSize)
            .Take(safePageSize)
            .Select(a => new AutorDto(a.CodAu, a.Nome))
            .ToListAsync(cancellationToken);

        return new PagedResult<AutorDto>(items, safePage, safePageSize, total);
    }

    public Task<AutorDto?> GetByIdAsync(int codAu, CancellationToken cancellationToken)
    {
        return db.Autores
            .AsNoTracking()
            .Where(a => a.CodAu == codAu)
            .Select(a => new AutorDto(a.CodAu, a.Nome))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<AutorDto> CreateAsync(string nome, CancellationToken cancellationToken)
    {
        var entity = new Autor { Nome = nome.Trim() };
        db.Autores.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return new AutorDto(entity.CodAu, entity.Nome);
    }

    public async Task<AutorDto?> UpdateAsync(int codAu, string nome, CancellationToken cancellationToken)
    {
        var entity = await db.Autores.FirstOrDefaultAsync(a => a.CodAu == codAu, cancellationToken);
        if (entity is null)
        {
            return null;
        }

        entity.Nome = nome.Trim();
        await db.SaveChangesAsync(cancellationToken);
        return new AutorDto(entity.CodAu, entity.Nome);
    }

    public async Task<bool> DeleteAsync(int codAu, CancellationToken cancellationToken)
    {
        var entity = await db.Autores.FirstOrDefaultAsync(a => a.CodAu == codAu, cancellationToken);
        if (entity is null)
        {
            return false;
        }

        db.Autores.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public Task<int> CountExistingAsync(IReadOnlyCollection<int> codAuList, CancellationToken cancellationToken)
    {
        if (codAuList.Count == 0)
        {
            return Task.FromResult(0);
        }

        return db.Autores.AsNoTracking().CountAsync(a => codAuList.Contains(a.CodAu), cancellationToken);
    }
}
