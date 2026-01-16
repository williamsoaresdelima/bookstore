using Bookstore.Application.Abstractions.Repositories;
using Bookstore.Application.Assuntos;
using Bookstore.Application.Common.Models;
using Bookstore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bookstore.Infrastructure.Persistence.Repositories;

public sealed class AssuntoRepository(BookstoreDbContext db) : IAssuntoRepository
{
    public async Task<PagedResult<AssuntoDto>> GetAllAsync(int page, int pageSize, CancellationToken cancellationToken)
    {
        var safePage = page < 1 ? 1 : page;
        var safePageSize = pageSize is < 1 or > 200 ? 20 : pageSize;

        var baseQuery = db.Assuntos.AsNoTracking().OrderBy(a => a.Descricao).ThenBy(a => a.CodAs);
        var total = await baseQuery.CountAsync(cancellationToken);

        var items = await baseQuery
            .Skip((safePage - 1) * safePageSize)
            .Take(safePageSize)
            .Select(a => new AssuntoDto(a.CodAs, a.Descricao))
            .ToListAsync(cancellationToken);

        return new PagedResult<AssuntoDto>(items, safePage, safePageSize, total);
    }

    public Task<AssuntoDto?> GetByIdAsync(int codAs, CancellationToken cancellationToken)
    {
        return db.Assuntos
            .AsNoTracking()
            .Where(a => a.CodAs == codAs)
            .Select(a => new AssuntoDto(a.CodAs, a.Descricao))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<AssuntoDto> CreateAsync(string descricao, CancellationToken cancellationToken)
    {
        var entity = new Assunto { Descricao = descricao.Trim() };
        db.Assuntos.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return new AssuntoDto(entity.CodAs, entity.Descricao);
    }

    public async Task<AssuntoDto?> UpdateAsync(int codAs, string descricao, CancellationToken cancellationToken)
    {
        var entity = await db.Assuntos.FirstOrDefaultAsync(a => a.CodAs == codAs, cancellationToken);
        if (entity is null)
        {
            return null;
        }

        entity.Descricao = descricao.Trim();
        await db.SaveChangesAsync(cancellationToken);
        return new AssuntoDto(entity.CodAs, entity.Descricao);
    }

    public async Task<bool> DeleteAsync(int codAs, CancellationToken cancellationToken)
    {
        var entity = await db.Assuntos.FirstOrDefaultAsync(a => a.CodAs == codAs, cancellationToken);
        if (entity is null)
        {
            return false;
        }

        db.Assuntos.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public Task<int> CountExistingAsync(IReadOnlyCollection<int> codAsList, CancellationToken cancellationToken)
    {
        if (codAsList.Count == 0)
        {
            return Task.FromResult(0);
        }

        return db.Assuntos.AsNoTracking().CountAsync(a => codAsList.Contains(a.CodAs), cancellationToken);
    }
}
