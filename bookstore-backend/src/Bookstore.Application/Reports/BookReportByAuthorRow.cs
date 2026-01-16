namespace Bookstore.Application.Reports;

public sealed class BookReportByAuthorRow
{
    public int AutorId { get; set; }
    public string AutorNome { get; set; } = string.Empty;

    public int LivroId { get; set; }
    public string LivroTitulo { get; set; } = string.Empty;
    public string LivroEditora { get; set; } = string.Empty;
    public int LivroEdicao { get; set; }
    public string LivroAnoPublicacao { get; set; } = string.Empty;

    public int? AssuntoId { get; set; }
    public string? AssuntoDescricao { get; set; }
}
