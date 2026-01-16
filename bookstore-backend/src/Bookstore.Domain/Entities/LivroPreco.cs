namespace Bookstore.Domain.Entities;

public sealed class LivroPreco
{
    public int LivroCodL { get; set; }
    public Livro Livro { get; set; } = null!;

    public int CanalCodCanal { get; set; }
    public CanalCompra Canal { get; set; } = null!;

    public decimal Preco { get; set; }
}
