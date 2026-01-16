import { Page, Locator, expect } from '@playwright/test';

/**
 * Page Object para a página de listagem de livros
 */
export class LivrosListPage {
  readonly page: Page;
  readonly pageTitle: Locator;
  readonly pageSubtitle: Locator;
  readonly newButton: Locator;
  readonly table: Locator;
  readonly tableRows: Locator;
  readonly emptyMessage: Locator;
  readonly paginator: Locator;
  readonly loadingSkeletons: Locator;

  constructor(page: Page) {
    this.page = page;
    this.pageTitle = page.getByRole('heading', { level: 1 });
    this.pageSubtitle = page.locator('.app-page-subtitle');
    this.newButton = page.getByRole('button', { name: /novo livro/i });
    this.table = page.locator('table');
    this.tableRows = page.locator('table tbody tr');
    this.emptyMessage = page.getByText('Nenhum livro encontrado.');
    this.paginator = page.locator('p-paginator');
    this.loadingSkeletons = page.locator('p-skeleton');
  }

  /**
   * Navega para a página de listagem de livros
   */
  async goto() {
    await this.page.goto('/livros');
  }

  /**
   * Aguarda a tabela carregar (skeletons desaparecerem)
   */
  async waitForTableLoad() {
    await expect(this.loadingSkeletons.first()).not.toBeVisible({ timeout: 10000 });
  }

  /**
   * Clica no botão de novo livro
   */
  async clickNew() {
    await this.newButton.click();
  }

  /**
   * Retorna o número de linhas na tabela
   */
  async getRowCount(): Promise<number> {
    // Aguarda a tabela carregar
    await this.waitForTableLoad();
    // Se a mensagem de vazio estiver visível, retorna 0
    if (await this.emptyMessage.isVisible()) {
      return 0;
    }
    return await this.tableRows.count();
  }

  /**
   * Retorna os dados de uma linha específica
   */
  async getRowData(index: number): Promise<{
    titulo: string;
    editora: string;
    edicao: string;
    anoPublicacao: string;
  }> {
    const row = this.tableRows.nth(index);
    const cells = row.locator('td');
    return {
      titulo: (await cells.nth(0).textContent()) || '',
      editora: (await cells.nth(1).textContent()) || '',
      edicao: (await cells.nth(2).textContent()) || '',
      anoPublicacao: (await cells.nth(3).textContent()) || '',
    };
  }

  /**
   * Clica no botão de editar de uma linha
   */
  async clickEdit(index: number) {
    const row = this.tableRows.nth(index);
    await row.getByRole('button', { name: 'Editar livro' }).click();
  }

  /**
   * Clica no botão de excluir de uma linha
   */
  async clickDelete(index: number) {
    const row = this.tableRows.nth(index);
    await row.getByRole('button', { name: 'Excluir livro' }).click();
  }

  /**
   * Verifica se a mensagem de lista vazia está visível
   */
  async isEmptyMessageVisible(): Promise<boolean> {
    return await this.emptyMessage.isVisible();
  }

  /**
   * Muda para uma página específica no paginator
   */
  async goToPage(pageNumber: number) {
    await this.paginator.getByRole('button', { name: String(pageNumber) }).click();
  }

  /**
   * Muda o tamanho da página
   */
  async changePageSize(size: number) {
    const dropdown = this.paginator.locator('p-dropdown');
    await dropdown.click();
    await this.page.getByRole('option', { name: String(size) }).click();
  }

  /**
   * Retorna o título da página
   */
  async getPageTitle(): Promise<string> {
    return (await this.pageTitle.textContent()) || '';
  }

  /**
   * Busca uma linha pelo título do livro
   */
  async findRowByTitle(title: string): Promise<Locator | null> {
    const rows = await this.tableRows.all();
    for (const row of rows) {
      const titleCell = await row.locator('td').first().textContent();
      if (titleCell?.includes(title)) {
        return row;
      }
    }
    return null;
  }

  /**
   * Clica em editar pelo título do livro
   */
  async clickEditByTitle(title: string) {
    const row = await this.findRowByTitle(title);
    if (row) {
      await row.getByRole('button', { name: 'Editar livro' }).click();
    } else {
      throw new Error(`Livro com título "${title}" não encontrado`);
    }
  }

  /**
   * Clica em excluir pelo título do livro
   */
  async clickDeleteByTitle(title: string) {
    const row = await this.findRowByTitle(title);
    if (row) {
      await row.getByRole('button', { name: 'Excluir livro' }).click();
    } else {
      throw new Error(`Livro com título "${title}" não encontrado`);
    }
  }
}
