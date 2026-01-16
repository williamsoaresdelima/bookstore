namespace Bookstore.Application.Livros;

public sealed record LivroListItemDto(
    int CodL,
    string Titulo,
    string Editora,
    int Edicao,
    string AnoPublicacao
);
