using Bookstore.Application.Abstractions.Repositories;
using Bookstore.Application.CanaisCompra;
using Bookstore.Application.Common.Models;
using Bookstore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bookstore.Infrastructure.Persistence.Repositories;

public sealed class CanalCompraRepository(BookstoreDbContext db) : ICanalCompraRepository
{
    public async Task<PagedResult<CanalCompraDto>> GetAllAsync(int page, int pageSize, CancellationToken cancellationToken)
    {
        var safePage = page < 1 ? 1 : page;
        var safePageSize = pageSize is < 1 or > 200 ? 20 : pageSize;

        var baseQuery = db.CanaisCompra.AsNoTracking().OrderBy(x => x.Nome).ThenBy(x => x.CodCanal);
        var total = await baseQuery.CountAsync(cancellationToken);

        var items = await baseQuery
            .Skip((safePage - 1) * safePageSize)
            .Take(safePageSize)
            .Select(x => new CanalCompraDto(x.CodCanal, x.Nome))
            .ToListAsync(cancellationToken);

        return new PagedResult<CanalCompraDto>(items, safePage, safePageSize, total);
    }

    public Task<CanalCompraDto?> GetByIdAsync(int codCanal, CancellationToken cancellationToken)
    {
        return db.CanaisCompra
            .AsNoTracking()
            .Where(x => x.CodCanal == codCanal)
            .Select(x => new CanalCompraDto(x.CodCanal, x.Nome))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<CanalCompraDto> CreateAsync(string nome, CancellationToken cancellationToken)
    {
        var entity = new CanalCompra { Nome = nome.Trim() };
        db.CanaisCompra.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return new CanalCompraDto(entity.CodCanal, entity.Nome);
    }

    public async Task<CanalCompraDto?> UpdateAsync(int codCanal, string nome, CancellationToken cancellationToken)
    {
        var entity = await db.CanaisCompra.FirstOrDefaultAsync(x => x.CodCanal == codCanal, cancellationToken);
        if (entity is null)
        {
            return null;
        }

        entity.Nome = nome.Trim();
        await db.SaveChangesAsync(cancellationToken);
        return new CanalCompraDto(entity.CodCanal, entity.Nome);
    }

    public async Task<bool> DeleteAsync(int codCanal, CancellationToken cancellationToken)
    {
        var entity = await db.CanaisCompra.FirstOrDefaultAsync(x => x.CodCanal == codCanal, cancellationToken);
        if (entity is null)
        {
            return false;
        }

        db.CanaisCompra.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public Task<bool> NameExistsAsync(string nome, int? excludingCodCanal, CancellationToken cancellationToken)
    {
        var name = nome.Trim();
        return db.CanaisCompra.AsNoTracking().AnyAsync(
            x => x.Nome == name && (excludingCodCanal == null || x.CodCanal != excludingCodCanal.Value),
            cancellationToken);
    }

    public Task<int> CountExistingAsync(IReadOnlyCollection<int> codCanalList, CancellationToken cancellationToken)
    {
        if (codCanalList.Count == 0)
        {
            return Task.FromResult(0);
        }

        return db.CanaisCompra.AsNoTracking().CountAsync(x => codCanalList.Contains(x.CodCanal), cancellationToken);
    }
}
