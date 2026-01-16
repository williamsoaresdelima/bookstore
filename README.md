# Bookstore

Monorepo do desafio de cadastro de livros com dois projetos: backend (.NET) e frontend (Angular).

## Backend (.NET 9)

- Solution: `bookstore-backend/Bookstore.sln`
- API: `bookstore-backend/src/Bookstore.Web`
- Banco (Oracle via Docker): `bookstore-backend/docker-compose.yml`
- Descrição breve: API para cadastro e consulta de livros, autores, assuntos e canais de compra.

##### [Backend - Documentação Completa](./bookstore-backend/README.md)

## Documentação de banco

Veja `bookstore-backend/docs/db/README.md`.

## Frontend (Angular 21)

- Angular `bookstore-frontend`
- Descrição breve: SPA para gerenciar e visualizar o catálogo de livros consumindo a API.

##### [Frontend - Documentação Completa](./bookstore-frontend/README.md)