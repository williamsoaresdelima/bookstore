using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bookstore.Infrastructure.Persistence.Migrations;

[DbContextAttribute(typeof(BookstoreDbContext))]
[MigrationAttribute("202601130001_InitialSchemaAndView")]
public partial class InitialSchemaAndView : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
                migrationBuilder.Sql(@"
BEGIN
    EXECUTE IMMEDIATE 'CREATE SEQUENCE SEQ_LIVRO_CODL START WITH 1 INCREMENT BY 1 NOCACHE NOCYCLE';
EXCEPTION
    WHEN OTHERS THEN
        IF SQLCODE = -955 THEN NULL; ELSE RAISE; END IF;
END;");

                migrationBuilder.Sql(@"
BEGIN
    EXECUTE IMMEDIATE 'CREATE SEQUENCE SEQ_AUTOR_CODAU START WITH 1 INCREMENT BY 1 NOCACHE NOCYCLE';
EXCEPTION
    WHEN OTHERS THEN
        IF SQLCODE = -955 THEN NULL; ELSE RAISE; END IF;
END;");

                migrationBuilder.Sql(@"
BEGIN
    EXECUTE IMMEDIATE 'CREATE SEQUENCE SEQ_ASSUNTO_CODAS START WITH 1 INCREMENT BY 1 NOCACHE NOCYCLE';
EXCEPTION
    WHEN OTHERS THEN
        IF SQLCODE = -955 THEN NULL; ELSE RAISE; END IF;
END;");

                migrationBuilder.Sql(@"
BEGIN
    EXECUTE IMMEDIATE 'CREATE SEQUENCE SEQ_CANAL_COMPRA_CODCANAL START WITH 1 INCREMENT BY 1 NOCACHE NOCYCLE';
EXCEPTION
    WHEN OTHERS THEN
        IF SQLCODE = -955 THEN NULL; ELSE RAISE; END IF;
END;");

        migrationBuilder.CreateTable(
            name: "Livro",
            columns: table => new
            {
                CodL = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValueSql: "SEQ_LIVRO_CODL.NEXTVAL"),
                Titulo = table.Column<string>(type: "VARCHAR2(40)", maxLength: 40, nullable: false),
                Editora = table.Column<string>(type: "VARCHAR2(40)", maxLength: 40, nullable: false),
                Edicao = table.Column<int>(type: "NUMBER(10)", nullable: false),
                AnoPublicacao = table.Column<string>(type: "VARCHAR2(4)", maxLength: 4, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Livro", x => x.CodL);
            });

        migrationBuilder.CreateTable(
            name: "Autor",
            columns: table => new
            {
                CodAu = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValueSql: "SEQ_AUTOR_CODAU.NEXTVAL"),
                Nome = table.Column<string>(type: "VARCHAR2(40)", maxLength: 40, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Autor", x => x.CodAu);
            });

        migrationBuilder.CreateTable(
            name: "Assunto",
            columns: table => new
            {
                codAs = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValueSql: "SEQ_ASSUNTO_CODAS.NEXTVAL"),
                Descricao = table.Column<string>(type: "VARCHAR2(20)", maxLength: 20, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Assunto", x => x.codAs);
            });

        migrationBuilder.CreateTable(
            name: "Canal_Compra",
            columns: table => new
            {
                CodCanal = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValueSql: "SEQ_CANAL_COMPRA_CODCANAL.NEXTVAL"),
                Nome = table.Column<string>(type: "VARCHAR2(40)", maxLength: 40, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Canal_Compra", x => x.CodCanal);
            });

        migrationBuilder.CreateIndex(
            name: "UQ_Canal_Compra_Nome",
            table: "Canal_Compra",
            column: "Nome",
            unique: true);

        migrationBuilder.CreateTable(
            name: "Livro_Autor",
            columns: table => new
            {
                Livro_CodL = table.Column<int>(type: "NUMBER(10)", nullable: false),
                Autor_CodAu = table.Column<int>(type: "NUMBER(10)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Livro_Autor", x => new { x.Livro_CodL, x.Autor_CodAu });
                table.ForeignKey(
                    name: "FK_Livro_Autor_Autor",
                    column: x => x.Autor_CodAu,
                    principalTable: "Autor",
                    principalColumn: "CodAu",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Livro_Autor_Livro",
                    column: x => x.Livro_CodL,
                    principalTable: "Livro",
                    principalColumn: "CodL",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Livro_Autor_Autor",
            table: "Livro_Autor",
            column: "Autor_CodAu");

        migrationBuilder.CreateIndex(
            name: "IX_Livro_Autor_Livro",
            table: "Livro_Autor",
            column: "Livro_CodL");

        migrationBuilder.CreateTable(
            name: "Livro_Assunto",
            columns: table => new
            {
                Livro_CodL = table.Column<int>(type: "NUMBER(10)", nullable: false),
                Assunto_codAs = table.Column<int>(type: "NUMBER(10)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Livro_Assunto", x => new { x.Livro_CodL, x.Assunto_codAs });
                table.ForeignKey(
                    name: "FK_Livro_Assunto_Assunto",
                    column: x => x.Assunto_codAs,
                    principalTable: "Assunto",
                    principalColumn: "codAs",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Livro_Assunto_Livro",
                    column: x => x.Livro_CodL,
                    principalTable: "Livro",
                    principalColumn: "CodL",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Livro_Assunto_Assunto",
            table: "Livro_Assunto",
            column: "Assunto_codAs");

        migrationBuilder.CreateIndex(
            name: "IX_Livro_Assunto_Livro",
            table: "Livro_Assunto",
            column: "Livro_CodL");

        migrationBuilder.CreateTable(
            name: "Livro_Preco",
            columns: table => new
            {
                Livro_CodL = table.Column<int>(type: "NUMBER(10)", nullable: false),
                Canal_CodCanal = table.Column<int>(type: "NUMBER(10)", nullable: false),
                Preco = table.Column<decimal>(type: "NUMBER(18,2)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Livro_Preco", x => new { x.Livro_CodL, x.Canal_CodCanal });
                table.ForeignKey(
                    name: "FK_Livro_Preco_Canal",
                    column: x => x.Canal_CodCanal,
                    principalTable: "Canal_Compra",
                    principalColumn: "CodCanal",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Livro_Preco_Livro",
                    column: x => x.Livro_CodL,
                    principalTable: "Livro",
                    principalColumn: "CodL",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Livro_Preco_Canal",
            table: "Livro_Preco",
            column: "Canal_CodCanal");

        migrationBuilder.CreateIndex(
            name: "IX_Livro_Preco_Livro",
            table: "Livro_Preco",
            column: "Livro_CodL");

        // CHECK constraint for price (Oracle)
        migrationBuilder.Sql("ALTER TABLE \"Livro_Preco\" ADD CONSTRAINT \"CK_Livro_Preco_Preco\" CHECK (\"Preco\" >= 0)");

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

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("DROP VIEW \"vw_BookReportByAuthor\"");

        migrationBuilder.DropTable(name: "Livro_Preco");
        migrationBuilder.DropTable(name: "Livro_Assunto");
        migrationBuilder.DropTable(name: "Livro_Autor");
        migrationBuilder.DropTable(name: "Canal_Compra");
        migrationBuilder.DropTable(name: "Assunto");
        migrationBuilder.DropTable(name: "Autor");
        migrationBuilder.DropTable(name: "Livro");

                migrationBuilder.Sql(@"
BEGIN
    EXECUTE IMMEDIATE 'DROP SEQUENCE SEQ_CANAL_COMPRA_CODCANAL';
EXCEPTION
    WHEN OTHERS THEN
        IF SQLCODE = -2289 THEN NULL; ELSE RAISE; END IF;
END;");

                migrationBuilder.Sql(@"
BEGIN
    EXECUTE IMMEDIATE 'DROP SEQUENCE SEQ_ASSUNTO_CODAS';
EXCEPTION
    WHEN OTHERS THEN
        IF SQLCODE = -2289 THEN NULL; ELSE RAISE; END IF;
END;");

                migrationBuilder.Sql(@"
BEGIN
    EXECUTE IMMEDIATE 'DROP SEQUENCE SEQ_AUTOR_CODAU';
EXCEPTION
    WHEN OTHERS THEN
        IF SQLCODE = -2289 THEN NULL; ELSE RAISE; END IF;
END;");

                migrationBuilder.Sql(@"
BEGIN
    EXECUTE IMMEDIATE 'DROP SEQUENCE SEQ_LIVRO_CODL';
EXCEPTION
    WHEN OTHERS THEN
        IF SQLCODE = -2289 THEN NULL; ELSE RAISE; END IF;
END;");
    }
}
