using Bookstore.Application.Assuntos;
using Bookstore.Application.Common.Models;

namespace Bookstore.Application.Abstractions.Repositories;

public interface IAssuntoRepository
{
    Task<PagedResult<AssuntoDto>> GetAllAsync(int page, int pageSize, CancellationToken cancellationToken);
    Task<AssuntoDto?> GetByIdAsync(int codAs, CancellationToken cancellationToken);

    Task<AssuntoDto> CreateAsync(string descricao, CancellationToken cancellationToken);
    Task<AssuntoDto?> UpdateAsync(int codAs, string descricao, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int codAs, CancellationToken cancellationToken);

    Task<int> CountExistingAsync(IReadOnlyCollection<int> codAsList, CancellationToken cancellationToken);
}
