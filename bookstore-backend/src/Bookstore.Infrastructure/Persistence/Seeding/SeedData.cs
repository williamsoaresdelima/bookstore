namespace Bookstore.Infrastructure.Persistence.Seeding;

internal static class SeedData
{
    public static readonly string[] CanalCompraNames = ["Balcao", "Self-service", "Internet", "Evento"];
    public static readonly string[] AutorNames = ["Machado de Assis", "Clarice Lispector", "George Orwell"];
    public static readonly string[] AssuntoDescriptions = ["Romance", "Ficção", "Política"];

    public sealed record SeedLivro(
        string Titulo,
        string Editora,
        int Edicao,
        string AnoPublicacao,
        string[] Autores,
        string[] Assuntos,
        IReadOnlyDictionary<string, decimal> PrecosPorCanal);

    public static readonly SeedLivro[] Livros =
    [
        new SeedLivro(
            Titulo: "Dom Casmurro",
            Editora: "Editora A",
            Edicao: 1,
            AnoPublicacao: "1899",
            Autores: ["Machado de Assis"],
            Assuntos: ["Romance"],
            PrecosPorCanal: new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
            {
                ["Balcao"] = 39.90m,
                ["Internet"] = 34.90m,
            }),

        new SeedLivro(
            Titulo: "1984",
            Editora: "Editora B",
            Edicao: 1,
            AnoPublicacao: "1949",
            Autores: ["George Orwell"],
            Assuntos: ["Ficção", "Política"],
            PrecosPorCanal: new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
            {
                ["Balcao"] = 49.90m,
                ["Self-service"] = 44.90m,
                ["Internet"] = 39.90m,
            }),

        new SeedLivro(
            Titulo: "A Hora da Estrela",
            Editora: "Editora C",
            Edicao: 1,
            AnoPublicacao: "1977",
            Autores: ["Clarice Lispector"],
            Assuntos: ["Romance"],
            PrecosPorCanal: new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
            {
                ["Balcao"] = 42.00m,
                ["Internet"] = 36.50m,
            }),
    ];
}
