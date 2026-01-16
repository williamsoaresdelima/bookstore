namespace Bookstore.Domain.Entities;

public sealed class LivroAssunto
{
    public int LivroCodL { get; set; }
    public Livro Livro { get; set; } = null!;

    public int AssuntoCodAs { get; set; }
    public Assunto Assunto { get; set; } = null!;
}
