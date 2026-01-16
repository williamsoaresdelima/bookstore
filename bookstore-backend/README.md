# Backend (.NET 9) — Documentação

Este diretório cobre o backend do desafio, incluindo API, infraestrutura, domínio, aplicação e o banco Oracle via Docker.

## Estrutura da solução

- Solution: `bookstore-backend/Bookstore.sln`
- API: `bookstore-backend/src/Bookstore.Web`
- Application: `bookstore-backend/src/Bookstore.Application`
- Domain: `bookstore-backend/src/Bookstore.Domain`
- Infrastructure: `bookstore-backend/src/Bookstore.Infrastructure`
- Reports (WinForms): `bookstore-backend/src/Bookstore.Reports`

## Pré-requisitos

- .NET SDK conforme `bookstore-backend/global.json`
- Docker Desktop (para Oracle local)
- Windows (somente para `Bookstore.Reports`)

## Banco de dados (Oracle via Docker)

### Subir o Oracle local

Na raiz do repositório:

- `docker compose up -d`
- Aguarde o healthcheck do container `bookstore-oracle` ficar `healthy`.

### Conexão

- Host: `localhost`
- Porta: `1521`
- Service name (PDB): `FREEPDB1`
- Usuário: `bookstore`
- Senha: `Bookstore123!`

Exemplo de connection string:

- `User Id=bookstore;Password=Bookstore123!;Data Source=localhost:1521/FREEPDB1;`

## Configuração

### Connection string

A API lê a configuração via `ConnectionStrings:Oracle` (appsettings) ou variável de ambiente:

- `ConnectionStrings__Oracle`

### Ambiente

Use `ASPNETCORE_ENVIRONMENT` para selecionar o appsettings.

## Migrations (Fonte da Verdade)

Ao realizar o build a aplicação já roda as migrations e atualiza o banco com a estrutura correta. A API usa EF Core migrations para criar o banco do zero (incluindo a VIEW do relatório).

#### Atualizar o Banco Manualmente (Opcional)

Na pasta `bookstore-backend`:

1) Restore/build (se necessário):

- `dotnet restore`
- `dotnet build`

2) Verificar migrations:

- `dotnet ef migrations list --project src/Bookstore.Infrastructure --startup-project src/Bookstore.Web`

3) Aplicar migrations:

- `dotnet ef database update --project src/Bookstore.Infrastructure --startup-project src/Bookstore.Web`

Se preferir rodar sem o projeto Web, defina `ConnectionStrings__Oracle` no ambiente e use:

- `dotnet ef database update --project src/Bookstore.Infrastructure`

### Troubleshooting rápido

- Se `dotnet ef` não existir: `dotnet tool install --global dotnet-ef --version 9.*`
- Se “não aplicou nada”: confirme o output de `dotnet ef migrations list` e verifique se a tabela `__EFMigrationsHistory` foi criada no schema `BOOKSTORE`.
- Se conectar mas não criar objetos: confirme se a connection string está apontando para `FREEPDB1` e para o usuário `bookstore`.

## Rodar a Web API

Na pasta `bookstore-backend`:

- `dotnet run --project src/Bookstore.Web`

Por padrão, a API sobe em portas nas portas **56783** e **56782** (HTTP/HTTPS). O console mostrará a URL.

Swagger:

- `https://localhost:<porta>/swagger` ou `http://localhost:<porta>/swagger`

## Testes

Na pasta `bookstore-backend`:

- `dotnet test`

Os testes estão em `bookstore-backend/tests/Bookstore.UnitTests`.

## Rodar o Reports (WinForms)

Pré-requisitos:

- Windows
- Oracle no Docker (`docker compose up -d`)
- Migrations aplicadas (a VIEW `VW_BOOKREPORTBYAUTHOR` precisa existir)

Passo a passo:

1) Inicie o Oracle local:

- `docker compose up -d`

2) Aplique as migrations:

- `dotnet ef database update --project src/Bookstore.Infrastructure --startup-project src/Bookstore.Web`

3) Confirme/ajuste a connection string do relatório, se necessário:

- `bookstore-backend/src/Bookstore.Reports/frmReport.cs`

4) Execute o projeto de reports:

- `dotnet run --project src/Bookstore.Reports`

## Scripts SQL (alternativa)

Os scripts equivalentes estão em:

- `bookstore-backend/scripts/sql/001_init_schema.sql`
- `bookstore-backend/scripts/sql/002_views.sql`
- `bookstore-backend/scripts/sql/003_seed_optional.sql`

Ordem sugerida:

1. `001_init_schema.sql`
2. `002_views.sql`
3. `003_seed_optional.sql`
