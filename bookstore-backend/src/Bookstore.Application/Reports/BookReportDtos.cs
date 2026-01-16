namespace Bookstore.Application.Reports;

public sealed record BookReportAuthorDto(
    int AutorId,
    string AutorNome,
    IReadOnlyList<BookReportBookDto> Livros
);

public sealed record BookReportBookDto(
    int LivroId,
    string LivroTitulo,
    string LivroEditora,
    int LivroEdicao,
    string LivroAnoPublicacao,
    IReadOnlyList<BookReportSubjectDto> Assuntos
);

public sealed record BookReportSubjectDto(int AssuntoId, string AssuntoDescricao);
