namespace Bookstore.Domain.Entities;

public sealed class CanalCompra
{
    public int CodCanal { get; set; }
    public string Nome { get; set; } = string.Empty;

    public ICollection<LivroPreco> Precos { get; set; } = new List<LivroPreco>();
}
