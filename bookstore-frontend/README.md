# Bookstore Frontend

Frontend da aplicação Bookstore, construído em Angular.

## Especificações e tecnologias

- **Angular** 21.x (framework principal)
- **TypeScript** 5.9 (configuração strict)
- **RxJS** 7.8
- **PrimeNG** 21 + **PrimeIcons** 7 (componentes de UI)
- **Tailwind CSS** 3.4 (utilitários de estilo)
- **PostCSS** + **Autoprefixer**
- **JavaScript Obfuscator** (obfuscação opcional do build)
- **Testes**: Angular build test + Jasmine + Vitest (dependências instaladas)

Arquivos de configuração relevantes:

- Angular CLI: [angular.json](angular.json)
- TypeScript: [tsconfig.json](tsconfig.json)
- Proxy local: [proxy.conf.json](proxy.conf.json)
- Tailwind: [tailwind.config.js](tailwind.config.js)

## Requisitos

- **Node.js** 22 ou superior
- **npm** (ou outro gerenciador compatível)
- **Angular CLI** compatível com Angular 21

## Como rodar (desenvolvimento)

1) Instale as dependências:

```
npm install
```

2) Inicie o servidor de desenvolvimento:

```
npm run start
```

3) Acesse no navegador:

```
http://localhost:4200/
```

O app recarrega automaticamente a cada alteração.

### Proxy para o backend

Durante o desenvolvimento, as chamadas para `/api` são redirecionadas para o backend HTTPS em `https://localhost:56782` (configuração em [proxy.conf.json](proxy.conf.json)).

Se a API estiver com certificado local, aceite o certificado no navegador ou configure o trust local.

## Como rodar (build)

Build de produção:

```
npm run build
```

Saída em `dist/`. O build de produção usa `src/environments/environment.production.ts`.

Build de desenvolvimento com watch:

```
npm run watch
```

## Obfuscação do build

Após gerar o build, é possível obfuscar os arquivos:

```
npm run obfuscator
```

A saída fica em `dist-obfuscated/`.

## Testes Unitários

Executar testes em headless:

```
npm run test
```

Executar testes no navegador:

```
npm run test:browser
```

## Testes E2E (Playwright)

Os testes E2E utilizam **Playwright** e testam fluxos completos de CRUD com a API real.

### Pré-requisitos

Para executar os testes E2E, é necessário que **backend e frontend estejam rodando**:

1. Inicie o backend (.NET):
   ```
   cd ../bookstore-backend/src/Bookstore.Web
   dotnet run
   ```

2. Inicie o frontend (em outro terminal):
   ```
   npm run start
   ```

3. Execute os testes E2E.

### Scripts de testes E2E

Executar todos os testes E2E:

```
npm run e2e
```

Executar testes E2E com interface visual (UI mode):

```
npm run e2e:ui
```

### Testes individuais

Executar testes de um módulo específico (modo headed):

```bash
# Livros
npx playwright test livros-crud.spec.ts --project=chromium --headed

# Autores
npx playwright test autores-crud.spec.ts --project=chromium --headed

# Assuntos
npx playwright test assuntos-crud.spec.ts --project=chromium --headed

# Canais de Compra
npx playwright test canais-compra-crud.spec.ts --project=chromium --headed
```

### Modo debug

Para debugar um teste específico:

```
npx playwright test livros-crud.spec.ts --debug
```

### Relatório de testes

Após a execução, visualize o relatório HTML:

```
npx playwright show-report
```

## Scripts disponíveis

- `npm run start`: inicia o dev server
- `npm run build`: build de produção
- `npm run watch`: build contínuo (development)
- `npm run test`: testes unitários headless (Chromium)
- `npm run test:browser`: testes unitários no navegador
- `npm run e2e`: executa todos os testes E2E
- `npm run e2e:ui`: executa testes E2E com interface visual
- `npm run obfuscator`: obfuscação do build

## Observações

- A aplicação usa assets públicos em `public/` e estilos globais em `src/styles.css`.
- O modo de build padrão é **production** (ver [angular.json](angular.json)).

## Recursos adicionais

Documentação do Angular CLI: https://angular.dev/tools/cli
