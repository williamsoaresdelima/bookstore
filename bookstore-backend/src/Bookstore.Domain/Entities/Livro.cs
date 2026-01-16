namespace Bookstore.Domain.Entities;

public sealed class Livro
{
    public int CodL { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Editora { get; set; } = string.Empty;
    public int Edicao { get; set; }
    public string AnoPublicacao { get; set; } = string.Empty;

    public ICollection<LivroAutor> Autores { get; set; } = new List<LivroAutor>();
    public ICollection<LivroAssunto> Assuntos { get; set; } = new List<LivroAssunto>();
    public ICollection<LivroPreco> Precos { get; set; } = new List<LivroPreco>();
}
