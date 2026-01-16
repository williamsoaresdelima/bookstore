using Bookstore.Application.CanaisCompra;
using Bookstore.Application.Common.Models;

namespace Bookstore.Application.Abstractions.Repositories;

public interface ICanalCompraRepository
{
    Task<PagedResult<CanalCompraDto>> GetAllAsync(int page, int pageSize, CancellationToken cancellationToken);
    Task<CanalCompraDto?> GetByIdAsync(int codCanal, CancellationToken cancellationToken);

    Task<CanalCompraDto> CreateAsync(string nome, CancellationToken cancellationToken);
    Task<CanalCompraDto?> UpdateAsync(int codCanal, string nome, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int codCanal, CancellationToken cancellationToken);

    Task<bool> NameExistsAsync(string nome, int? excludingCodCanal, CancellationToken cancellationToken);
    Task<int> CountExistingAsync(IReadOnlyCollection<int> codCanalList, CancellationToken cancellationToken);
}
