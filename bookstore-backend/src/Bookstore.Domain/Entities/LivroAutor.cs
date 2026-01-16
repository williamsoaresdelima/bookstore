namespace Bookstore.Domain.Entities;

public sealed class LivroAutor
{
    public int LivroCodL { get; set; }
    public Livro Livro { get; set; } = null!;

    public int AutorCodAu { get; set; }
    public Autor Autor { get; set; } = null!;
}
