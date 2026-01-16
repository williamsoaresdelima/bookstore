import { Page, Locator, expect } from '@playwright/test';

/**
 * Page Object para a página de listagem de assuntos
 */
export class AssuntosListPage {
  readonly page: Page;
  readonly pageTitle: Locator;
  readonly newButton: Locator;
  readonly table: Locator;
  readonly tableRows: Locator;
  readonly emptyMessage: Locator;
  readonly paginator: Locator;
  readonly loadingSkeletons: Locator;

  constructor(page: Page) {
    this.page = page;
    this.pageTitle = page.locator('h1.app-page-title');
    this.newButton = page.getByRole('button', { name: /novo assunto/i });
    this.table = page.locator('p-table');
    this.tableRows = page.locator('p-table tbody tr');
    this.emptyMessage = page.getByText('Nenhum assunto encontrado');
    this.paginator = page.locator('p-paginator');
    this.loadingSkeletons = page.locator('p-skeleton');
  }

  /**
   * Navega para a página de listagem de assuntos
   */
  async goto() {
    await this.page.goto('/assuntos');
  }

  /**
   * Aguarda a tabela carregar
   */
  async waitForTableLoad() {
    await expect(this.loadingSkeletons.first()).not.toBeVisible({ timeout: 10000 });
  }

  /**
   * Clica no botão de novo assunto
   */
  async clickNew() {
    await this.newButton.click();
  }

  /**
   * Retorna o número de linhas na tabela
   */
  async getRowCount(): Promise<number> {
    await this.waitForTableLoad();
    if (await this.emptyMessage.isVisible()) {
      return 0;
    }
    return await this.tableRows.count();
  }

  /**
   * Retorna os dados de uma linha específica
   */
  async getRowData(index: number): Promise<{ descricao: string }> {
    const row = this.tableRows.nth(index);
    const cells = row.locator('td');
    return {
      descricao: (await cells.nth(0).textContent()) || '',
    };
  }

  /**
   * Clica no botão de editar de uma linha
   */
  async clickEdit(index: number) {
    const row = this.tableRows.nth(index);
    await row.getByRole('button', { name: /editar/i }).click();
  }

  /**
   * Clica no botão de excluir de uma linha
   */
  async clickDelete(index: number) {
    const row = this.tableRows.nth(index);
    await row.getByRole('button', { name: /excluir/i }).click();
  }

  /**
   * Busca uma linha pela descrição do assunto
   */
  async findRowByDescricao(descricao: string): Promise<Locator | null> {
    const rows = await this.tableRows.all();
    for (const row of rows) {
      const descCell = await row.locator('td').first().textContent();
      if (descCell?.includes(descricao)) {
        return row;
      }
    }
    return null;
  }

  /**
   * Clica em editar pela descrição do assunto
   */
  async clickEditByDescricao(descricao: string) {
    const row = await this.findRowByDescricao(descricao);
    if (row) {
      await row.getByRole('button', { name: /editar/i }).click();
    } else {
      throw new Error(`Assunto com descrição "${descricao}" não encontrado`);
    }
  }

  /**
   * Clica em excluir pela descrição do assunto
   */
  async clickDeleteByDescricao(descricao: string) {
    const row = await this.findRowByDescricao(descricao);
    if (row) {
      await row.getByRole('button', { name: /excluir/i }).click();
    } else {
      throw new Error(`Assunto com descrição "${descricao}" não encontrado`);
    }
  }
}
