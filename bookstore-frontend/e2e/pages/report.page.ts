import { Page, Locator, expect } from '@playwright/test';

/**
 * Page Object para a página de relatório de livros por autor
 */
export class ReportPage {
  readonly page: Page;
  readonly pageTitle: Locator;
  readonly pageLoading: Locator;
  readonly autorSelect: Locator;
  readonly refreshButton: Locator;
  readonly emptyMessage: Locator;

  // Cards de resumo
  readonly summarySection: Locator;
  readonly authorsCount: Locator;
  readonly booksCount: Locator;
  readonly subjectsCount: Locator;

  // Cards de autor/livros
  readonly authorGroups: Locator;

  constructor(page: Page) {
    this.page = page;
    this.pageTitle = page.locator('h1.app-page-title');
    this.pageLoading = page.locator('app-page-loading');
    this.autorSelect = page.locator('p-select[inputId="autor"]');
    this.refreshButton = page.getByRole('button', { name: /atualizar/i });
    this.emptyMessage = page.getByText('Nenhum dado encontrado');

    // Resumo - usar seletores mais específicos baseados na label
    this.summarySection = page.locator('section.summary');
    this.authorsCount = page.locator('.summary-card').filter({ has: page.locator('.summary-label', { hasText: 'Autores' }) }).locator('.summary-value');
    this.booksCount = page.locator('.summary-card').filter({ has: page.locator('.summary-label', { hasText: 'Livros' }) }).locator('.summary-value');
    this.subjectsCount = page.locator('.summary-card').filter({ has: page.locator('.summary-label', { hasText: 'Assuntos' }) }).locator('.summary-value');

    // Grupos de autores
    this.authorGroups = page.locator('.groups p-card');
  }

  /**
   * Navega para a página de relatório
   */
  async goto() {
    await this.page.goto('/relatorios/books-by-author');
  }

  /**
   * Aguarda o relatório carregar completamente (loading desaparecer e dados aparecerem)
   */
  async waitForReportLoad() {
    await expect(this.pageLoading).not.toBeVisible({ timeout: 10000 });
    // Aguardar o resumo ou mensagem de vazio aparecer
    await expect(this.summarySection.or(this.emptyMessage)).toBeVisible({ timeout: 10000 });
  }

  /**
   * Seleciona um autor no filtro
   */
  async selectAutor(nome: string) {
    await this.autorSelect.click();
    await this.page.getByRole('option', { name: nome }).click();
  }

  /**
   * Clica no botão atualizar
   */
  async clickRefresh() {
    await this.refreshButton.click();
  }

  /**
   * Retorna a quantidade de autores no resumo
   */
  async getAuthorsCount(): Promise<string> {
    return (await this.authorsCount.textContent()) || '0';
  }

  /**
   * Retorna a quantidade de livros no resumo
   */
  async getBooksCount(): Promise<string> {
    return (await this.booksCount.textContent()) || '0';
  }

  /**
   * Retorna a quantidade de assuntos no resumo
   */
  async getSubjectsCount(): Promise<string> {
    return (await this.subjectsCount.textContent()) || '0';
  }

  /**
   * Retorna o número de grupos de autores
   */
  async getAuthorGroupsCount(): Promise<number> {
    return await this.authorGroups.count();
  }

  /**
   * Verifica se o resumo está visível
   */
  async isSummaryVisible(): Promise<boolean> {
    return await this.summarySection.isVisible();
  }

  /**
   * Verifica se a mensagem de vazio está visível
   */
  async isEmptyMessageVisible(): Promise<boolean> {
    return await this.emptyMessage.isVisible();
  }

  /**
   * Retorna o nome do autor de um grupo específico
   */
  async getAuthorNameFromGroup(index: number): Promise<string> {
    const group = this.authorGroups.nth(index);
    const authorName = group.locator('.author-name');
    return (await authorName.textContent()) || '';
  }

  /**
   * Retorna a quantidade de livros de um grupo específico
   */
  async getBooksCountFromGroup(index: number): Promise<string> {
    const group = this.authorGroups.nth(index);
    const tag = group.locator('p-tag');
    return (await tag.textContent()) || '';
  }

  /**
   * Retorna os títulos dos livros de um grupo
   */
  async getBookTitlesFromGroup(index: number): Promise<string[]> {
    const group = this.authorGroups.nth(index);
    const titles = group.locator('.book-title');
    const count = await titles.count();
    const result: string[] = [];
    for (let i = 0; i < count; i++) {
      const text = await titles.nth(i).textContent();
      if (text) result.push(text);
    }
    return result;
  }
}
