using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bookstore.Infrastructure.Persistence.Migrations;

[DbContextAttribute(typeof(BookstoreDbContext))]
[MigrationAttribute("202601150900_UppercaseReportView")]
public partial class UppercaseReportView : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(@"
BEGIN
    EXECUTE IMMEDIATE 'DROP VIEW ""VW_BOOKREPORTBYAUTHOR""';
EXCEPTION
    WHEN OTHERS THEN
        IF SQLCODE = -942 THEN NULL; ELSE RAISE; END IF;
END;");

        migrationBuilder.Sql(@"
CREATE OR REPLACE VIEW VW_BOOKREPORTBYAUTHOR AS
SELECT
    a.""CodAu""         AS AUTORID,
    a.""Nome""          AS AUTORNOME,
    l.""CodL""          AS LIVROID,
    l.""Titulo""        AS LIVROTITULO,
    l.""Editora""       AS LIVROEDITORA,
    l.""Edicao""        AS LIVROEDICAO,
    l.""AnoPublicacao"" AS LIVROANOPUBLICACAO,
    s.""codAs""         AS ASSUNTOID,
    s.""Descricao""     AS ASSUNTODESCRICAO
FROM ""Autor"" a
JOIN ""Livro_Autor"" la
    ON la.""Autor_CodAu"" = a.""CodAu""
JOIN ""Livro"" l
    ON l.""CodL"" = la.""Livro_CodL""
LEFT JOIN ""Livro_Assunto"" ls
    ON ls.""Livro_CodL"" = l.""CodL""
LEFT JOIN ""Assunto"" s
    ON s.""codAs"" = ls.""Assunto_codAs""");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(@"DROP VIEW VW_BOOKREPORTBYAUTHOR");

        migrationBuilder.Sql(@"
CREATE OR REPLACE VIEW ""vw_BookReportByAuthor"" AS
SELECT
    a.""CodAu""         AS ""AutorId"",
    a.""Nome""          AS ""AutorNome"",
    l.""CodL""          AS ""LivroId"",
    l.""Titulo""        AS ""LivroTitulo"",
    l.""Editora""       AS ""LivroEditora"",
    l.""Edicao""        AS ""LivroEdicao"",
    l.""AnoPublicacao"" AS ""LivroAnoPublicacao"",
    s.""codAs""         AS ""AssuntoId"",
    s.""Descricao""     AS ""AssuntoDescricao""
FROM ""Autor"" a
JOIN ""Livro_Autor"" la
    ON la.""Autor_CodAu"" = a.""CodAu""
JOIN ""Livro"" l
    ON l.""CodL"" = la.""Livro_CodL""
LEFT JOIN ""Livro_Assunto"" ls
    ON ls.""Livro_CodL"" = l.""CodL""
LEFT JOIN ""Assunto"" s
    ON s.""codAs"" = ls.""Assunto_codAs""");
    }
}
