import { test, expect } from '../fixtures/base.fixture';

/**
 * Testes E2E REAIS para o módulo de Relatórios (integração com API)
 * Testa a visualização do relatório de livros por autor
 */

test.describe('Relatórios - Livros por Autor', () => {
  /**
   * Teste de carregamento do relatório
   */
  test('deve carregar o relatório com dados', async ({
    reportPage,
    page,
  }) => {
    // Navegar para a página de relatório
    await reportPage.goto();
    await expect(page).toHaveURL('/relatorios/books-by-author');

    // Aguardar o relatório carregar
    await reportPage.waitForReportLoad();

    // Verificar que o resumo está visível
    const isSummaryVisible = await reportPage.isSummaryVisible();
    expect(isSummaryVisible).toBe(true);

    // Verificar que há dados no resumo
    const authorsCount = await reportPage.getAuthorsCount();
    expect(parseInt(authorsCount)).toBeGreaterThan(0);

    const booksCount = await reportPage.getBooksCount();
    expect(parseInt(booksCount)).toBeGreaterThan(0);
  });

  test('deve exibir grupos de autores com livros', async ({
    reportPage,
  }) => {
    await reportPage.goto();
    await reportPage.waitForReportLoad();

    // Verificar que há grupos de autores
    const groupsCount = await reportPage.getAuthorGroupsCount();
    expect(groupsCount).toBeGreaterThan(0);
  });

  test('deve filtrar por autor específico', async ({
    reportPage,
    page,
  }) => {
    await reportPage.goto();
    await reportPage.waitForReportLoad();

    // Obter contagem inicial de autores
    const initialAuthorsCount = await reportPage.getAuthorsCount();
    expect(parseInt(initialAuthorsCount)).toBeGreaterThan(1);

    // Selecionar um autor específico (usando um autor que sabemos existir)
    await reportPage.selectAutor('Machado de Assis');

    // Clicar em atualizar
    await reportPage.clickRefresh();

    // Aguardar relatório recarregar
    await reportPage.waitForReportLoad();

    // Verificar que agora mostra apenas 1 autor
    const filteredAuthorsCount = await reportPage.getAuthorsCount();
    expect(filteredAuthorsCount).toBe('1');

    // Verificar que o grupo exibido é do autor selecionado
    const groupsCount = await reportPage.getAuthorGroupsCount();
    expect(groupsCount).toBe(1);
  });

  test('deve exibir título da página corretamente', async ({
    reportPage,
    page,
  }) => {
    await reportPage.goto();
    await reportPage.waitForReportLoad();

    // Verificar o título da página
    const heading = page.getByRole('heading', { level: 1 });
    await expect(heading).toContainText('Relatório');
    await expect(heading).toContainText('Livros por Autor');
  });

  test('deve exibir contadores de resumo', async ({
    reportPage,
  }) => {
    await reportPage.goto();
    await reportPage.waitForReportLoad();

    // Verificar que os três contadores estão presentes
    const authorsCount = await reportPage.getAuthorsCount();
    const booksCount = await reportPage.getBooksCount();
    const subjectsCount = await reportPage.getSubjectsCount();

    // Todos devem ser números válidos
    expect(parseInt(authorsCount)).toBeGreaterThanOrEqual(0);
    expect(parseInt(booksCount)).toBeGreaterThanOrEqual(0);
    expect(parseInt(subjectsCount)).toBeGreaterThanOrEqual(0);
  });

  test('deve navegar para relatório via menu', async ({
    layoutPage,
    reportPage,
    page,
  }) => {
    // Começar da home
    await page.goto('/');

    // Navegar para relatório pelo menu
    await layoutPage.navigateToRelatorio();

    // Verificar URL
    await expect(page).toHaveURL('/relatorios/books-by-author');

    // Aguardar carregar
    await reportPage.waitForReportLoad();

    // Verificar que o resumo está visível
    const isSummaryVisible = await reportPage.isSummaryVisible();
    expect(isSummaryVisible).toBe(true);
  });
});
