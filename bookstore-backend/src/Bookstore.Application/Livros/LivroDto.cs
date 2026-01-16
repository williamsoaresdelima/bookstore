namespace Bookstore.Application.Livros;

public sealed record LivroDto(
    int CodL,
    string Titulo,
    string Editora,
    int Edicao,
    string AnoPublicacao,
    IReadOnlyList<LivroAutorDto> Autores,
    IReadOnlyList<LivroAssuntoDto> Assuntos,
    IReadOnlyList<LivroPrecoDto> Precos
);

public sealed record LivroAutorDto(int CodAu, string Nome);
public sealed record LivroAssuntoDto(int CodAs, string Descricao);
public sealed record LivroPrecoDto(int CodCanal, string CanalNome, decimal Preco);
