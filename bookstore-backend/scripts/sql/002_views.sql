-- 002_views.sql

BEGIN
  EXECUTE IMMEDIATE 'DROP VIEW VW_BOOKREPORTBYAUTHOR';
EXCEPTION WHEN OTHERS THEN NULL;
END;
/

CREATE OR REPLACE VIEW VW_BOOKREPORTBYAUTHOR AS
SELECT
  a."CodAu"         AS AUTORID,
  a."Nome"          AS AUTORNOME,
  l."CodL"          AS LIVROID,
  l."Titulo"        AS LIVROTITULO,
  l."Editora"       AS LIVROEDITORA,
  l."Edicao"        AS LIVROEDICAO,
  l."AnoPublicacao" AS LIVROANOPUBLICACAO,
  s."codAs"         AS ASSUNTOID,
  s."Descricao"     AS ASSUNTODESCRICAO
FROM "Autor" a
JOIN "Livro_Autor" la
  ON la."Autor_CodAu" = a."CodAu"
JOIN "Livro" l
  ON l."CodL" = la."Livro_CodL"
LEFT JOIN "Livro_Assunto" ls
  ON ls."Livro_CodL" = l."CodL"
LEFT JOIN "Assunto" s
  ON s."codAs" = ls."Assunto_codAs";
