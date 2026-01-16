using Bookstore.Application.Autores;
using Bookstore.Application.Common.Models;

namespace Bookstore.Application.Abstractions.Repositories;

public interface IAutorRepository
{
    Task<PagedResult<AutorDto>> GetAllAsync(int page, int pageSize, CancellationToken cancellationToken);
    Task<AutorDto?> GetByIdAsync(int codAu, CancellationToken cancellationToken);

    Task<AutorDto> CreateAsync(string nome, CancellationToken cancellationToken);
    Task<AutorDto?> UpdateAsync(int codAu, string nome, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int codAu, CancellationToken cancellationToken);

    Task<int> CountExistingAsync(IReadOnlyCollection<int> codAuList, CancellationToken cancellationToken);
}
