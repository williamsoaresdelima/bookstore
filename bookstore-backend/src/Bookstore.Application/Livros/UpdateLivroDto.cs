namespace Bookstore.Application.Livros;

public sealed record UpdateLivroDto(
    string Titulo,
    string Editora,
    int Edicao,
    string AnoPublicacao,
    IReadOnlyList<int> AutorIds,
    IReadOnlyList<int> AssuntoIds,
    IReadOnlyList<LivroPrecoInput> Precos
);
