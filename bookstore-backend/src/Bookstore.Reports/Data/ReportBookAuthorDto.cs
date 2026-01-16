namespace Bookstore.Reports.Reports
{
    public class ReportBookAuthorDto
    {
        public int AutorId { get; set; }
        public string AutorNome { get; set; }
        public int LivroId { get; set; }
        public string LivroTitulo { get; set; }
        public string LivroEditora { get; set; }
        public int? LivroAnoPublicacao { get; set; }
        public int? AssuntoId { get; set; }
        public string AssuntoDescricao { get; set; }
    }
}
