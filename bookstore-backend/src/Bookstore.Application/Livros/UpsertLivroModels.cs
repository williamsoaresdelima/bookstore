namespace Bookstore.Application.Livros;

public sealed record LivroPrecoInput(int CanalCodCanal, decimal Preco);

public sealed record UpsertLivroModel(
    string Titulo,
    string Editora,
    int Edicao,
    string AnoPublicacao,
    IReadOnlyList<int> AutorIds,
    IReadOnlyList<int> AssuntoIds,
    IReadOnlyList<LivroPrecoInput> Precos
);
