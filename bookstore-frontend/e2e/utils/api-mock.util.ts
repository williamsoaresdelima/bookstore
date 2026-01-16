import { Page } from '@playwright/test';

/**
 * Paginação padrão para respostas da API
 */
export interface PaginatedResponse<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
}

/**
 * Interface de Livro para mocks
 */
export interface LivroMock {
  codL: number;
  titulo: string;
  editora: string;
  edicao: number;
  anoPublicacao: string;
  autores: { codAu: number; nome: string }[];
  assuntos: { codAs: number; descricao: string }[];
  precos: { codCanal: number; nomeCanal: string; preco: number }[];
}

/**
 * Interface de Autor para mocks
 */
export interface AutorMock {
  codAu: number;
  nome: string;
}

/**
 * Interface de Assunto para mocks
 */
export interface AssuntoMock {
  codAs: number;
  descricao: string;
}

/**
 * Interface de Canal de Compra para mocks
 */
export interface CanalCompraMock {
  codCanal: number;
  nome: string;
}

/**
 * Fixtures de dados para testes
 */
export const mockData = {
  livros: [
    {
      codL: 1,
      titulo: 'Clean Code',
      editora: 'Prentice Hall',
      edicao: 1,
      anoPublicacao: '2008',
      autores: [{ codAu: 1, nome: 'Robert C. Martin' }],
      assuntos: [{ codAs: 1, descricao: 'Programação' }],
      precos: [{ codCanal: 1, nomeCanal: 'Amazon', preco: 89.9 }],
    },
    {
      codL: 2,
      titulo: 'Domain-Driven Design',
      editora: 'Addison-Wesley',
      edicao: 1,
      anoPublicacao: '2003',
      autores: [{ codAu: 2, nome: 'Eric Evans' }],
      assuntos: [{ codAs: 2, descricao: 'Arquitetura' }],
      precos: [{ codCanal: 2, nomeCanal: 'Livraria Cultura', preco: 120.0 }],
    },
  ] as LivroMock[],

  autores: [
    { codAu: 1, nome: 'Robert C. Martin' },
    { codAu: 2, nome: 'Eric Evans' },
    { codAu: 3, nome: 'Martin Fowler' },
  ] as AutorMock[],

  assuntos: [
    { codAs: 1, descricao: 'Programação' },
    { codAs: 2, descricao: 'Arquitetura' },
    { codAs: 3, descricao: 'Design Patterns' },
  ] as AssuntoMock[],

  canaisCompra: [
    { codCanal: 1, nome: 'Amazon' },
    { codCanal: 2, nome: 'Livraria Cultura' },
    { codCanal: 3, nome: 'Saraiva' },
  ] as CanalCompraMock[],
};

/**
 * Cria resposta paginada
 */
function createPaginatedResponse<T>(
  items: T[],
  page = 1,
  pageSize = 20
): PaginatedResponse<T> {
  return {
    items,
    page,
    pageSize,
    totalCount: items.length,
  };
}

/**
 * Mock da API de Livros
 */
export async function mockLivrosApi(
  page: Page,
  livros: LivroMock[] = mockData.livros
) {
  // GET /api/livros (lista)
  await page.route('**/api/livros?*', async (route) => {
    await route.fulfill({
      status: 200,
      contentType: 'application/json',
      body: JSON.stringify(createPaginatedResponse(livros)),
    });
  });

  // GET /api/livros/:id (detalhe)
  await page.route(/\/api\/livros\/\d+$/, async (route) => {
    const url = route.request().url();
    const id = parseInt(url.split('/').pop() || '0');
    const livro = livros.find((l) => l.codL === id);

    if (livro) {
      await route.fulfill({
        status: 200,
        contentType: 'application/json',
        body: JSON.stringify(livro),
      });
    } else {
      await route.fulfill({ status: 404 });
    }
  });

  // POST /api/livros
  await page.route('**/api/livros', async (route) => {
    if (route.request().method() === 'POST') {
      const body = route.request().postDataJSON();
      const newLivro = { ...body, codL: livros.length + 1 };
      await route.fulfill({
        status: 201,
        contentType: 'application/json',
        body: JSON.stringify(newLivro),
      });
    } else {
      await route.continue();
    }
  });

  // PUT /api/livros/:id
  await page.route(/\/api\/livros\/\d+$/, async (route) => {
    if (route.request().method() === 'PUT') {
      const body = route.request().postDataJSON();
      await route.fulfill({
        status: 200,
        contentType: 'application/json',
        body: JSON.stringify(body),
      });
    } else {
      await route.continue();
    }
  });

  // DELETE /api/livros/:id
  await page.route(/\/api\/livros\/\d+$/, async (route) => {
    if (route.request().method() === 'DELETE') {
      await route.fulfill({ status: 204 });
    } else {
      await route.continue();
    }
  });
}

/**
 * Mock da API de Autores
 */
export async function mockAutoresApi(
  page: Page,
  autores: AutorMock[] = mockData.autores
) {
  await page.route('**/api/autores?*', async (route) => {
    await route.fulfill({
      status: 200,
      contentType: 'application/json',
      body: JSON.stringify(createPaginatedResponse(autores)),
    });
  });

  await page.route('**/api/autores/all', async (route) => {
    await route.fulfill({
      status: 200,
      contentType: 'application/json',
      body: JSON.stringify(autores),
    });
  });

  await page.route(/\/api\/autores\/\d+$/, async (route) => {
    const url = route.request().url();
    const id = parseInt(url.split('/').pop() || '0');
    const autor = autores.find((a) => a.codAu === id);

    if (route.request().method() === 'GET') {
      if (autor) {
        await route.fulfill({
          status: 200,
          contentType: 'application/json',
          body: JSON.stringify(autor),
        });
      } else {
        await route.fulfill({ status: 404 });
      }
    } else if (route.request().method() === 'PUT') {
      await route.fulfill({
        status: 200,
        contentType: 'application/json',
        body: JSON.stringify(route.request().postDataJSON()),
      });
    } else if (route.request().method() === 'DELETE') {
      await route.fulfill({ status: 204 });
    } else {
      await route.continue();
    }
  });

  await page.route('**/api/autores', async (route) => {
    if (route.request().method() === 'POST') {
      const body = route.request().postDataJSON();
      await route.fulfill({
        status: 201,
        contentType: 'application/json',
        body: JSON.stringify({ ...body, codAu: autores.length + 1 }),
      });
    } else {
      await route.continue();
    }
  });
}

/**
 * Mock da API de Assuntos
 */
export async function mockAssuntosApi(
  page: Page,
  assuntos: AssuntoMock[] = mockData.assuntos
) {
  await page.route('**/api/assuntos?*', async (route) => {
    await route.fulfill({
      status: 200,
      contentType: 'application/json',
      body: JSON.stringify(createPaginatedResponse(assuntos)),
    });
  });

  await page.route('**/api/assuntos/all', async (route) => {
    await route.fulfill({
      status: 200,
      contentType: 'application/json',
      body: JSON.stringify(assuntos),
    });
  });

  await page.route(/\/api\/assuntos\/\d+$/, async (route) => {
    const url = route.request().url();
    const id = parseInt(url.split('/').pop() || '0');
    const assunto = assuntos.find((a) => a.codAs === id);

    if (route.request().method() === 'GET') {
      if (assunto) {
        await route.fulfill({
          status: 200,
          contentType: 'application/json',
          body: JSON.stringify(assunto),
        });
      } else {
        await route.fulfill({ status: 404 });
      }
    } else if (route.request().method() === 'PUT') {
      await route.fulfill({
        status: 200,
        contentType: 'application/json',
        body: JSON.stringify(route.request().postDataJSON()),
      });
    } else if (route.request().method() === 'DELETE') {
      await route.fulfill({ status: 204 });
    } else {
      await route.continue();
    }
  });

  await page.route('**/api/assuntos', async (route) => {
    if (route.request().method() === 'POST') {
      const body = route.request().postDataJSON();
      await route.fulfill({
        status: 201,
        contentType: 'application/json',
        body: JSON.stringify({ ...body, codAs: assuntos.length + 1 }),
      });
    } else {
      await route.continue();
    }
  });
}

/**
 * Mock da API de Canais de Compra
 */
export async function mockCanaisCompraApi(
  page: Page,
  canais: CanalCompraMock[] = mockData.canaisCompra
) {
  await page.route('**/api/canais-compra?*', async (route) => {
    await route.fulfill({
      status: 200,
      contentType: 'application/json',
      body: JSON.stringify(createPaginatedResponse(canais)),
    });
  });

  await page.route('**/api/canais-compra/all', async (route) => {
    await route.fulfill({
      status: 200,
      contentType: 'application/json',
      body: JSON.stringify(canais),
    });
  });

  await page.route(/\/api\/canais-compra\/\d+$/, async (route) => {
    const url = route.request().url();
    const id = parseInt(url.split('/').pop() || '0');
    const canal = canais.find((c) => c.codCanal === id);

    if (route.request().method() === 'GET') {
      if (canal) {
        await route.fulfill({
          status: 200,
          contentType: 'application/json',
          body: JSON.stringify(canal),
        });
      } else {
        await route.fulfill({ status: 404 });
      }
    } else if (route.request().method() === 'PUT') {
      await route.fulfill({
        status: 200,
        contentType: 'application/json',
        body: JSON.stringify(route.request().postDataJSON()),
      });
    } else if (route.request().method() === 'DELETE') {
      await route.fulfill({ status: 204 });
    } else {
      await route.continue();
    }
  });

  await page.route('**/api/canais-compra', async (route) => {
    if (route.request().method() === 'POST') {
      const body = route.request().postDataJSON();
      await route.fulfill({
        status: 201,
        contentType: 'application/json',
        body: JSON.stringify({ ...body, codCanal: canais.length + 1 }),
      });
    } else {
      await route.continue();
    }
  });
}

/**
 * Mock de todas as APIs
 */
export async function mockAllApis(page: Page) {
  await mockLivrosApi(page);
  await mockAutoresApi(page);
  await mockAssuntosApi(page);
  await mockCanaisCompraApi(page);
}
