using Bookstore.Application.Common.Models;
using Bookstore.Application.Livros;

namespace Bookstore.Application.Abstractions.Repositories;

public interface ILivroRepository
{
    Task<PagedResult<LivroListItemDto>> GetAllAsync(int page, int pageSize, CancellationToken cancellationToken);
    Task<LivroDto?> GetByIdAsync(int codL, CancellationToken cancellationToken);

    Task<LivroDto> CreateAsync(UpsertLivroModel model, CancellationToken cancellationToken);
    Task<LivroDto?> UpdateAsync(int codL, UpsertLivroModel model, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int codL, CancellationToken cancellationToken);
}
