import { Page, Locator } from '@playwright/test';

/**
 * Page Object para o layout principal da aplicação
 * Contém a navegação do menu e elementos comuns
 */
export class LayoutPage {
  readonly page: Page;
  readonly menubar: Locator;
  readonly brandLink: Locator;
  readonly toast: Locator;
  readonly confirmDialog: Locator;
  readonly mainContent: Locator;

  constructor(page: Page) {
    this.page = page;
    this.menubar = page.getByRole('menubar');
    this.brandLink = page.getByRole('link', { name: 'Ir para Livros' });
    this.toast = page.locator('p-toast');
    this.confirmDialog = page.locator('p-confirmdialog');
    this.mainContent = page.locator('#main');
  }

  /**
   * Navega para a página inicial (Livros)
   */
  async goto() {
    await this.page.goto('/');
  }

  /**
   * Clica em um item do menu pelo label
   */
  async clickMenuItem(label: string) {
    // Primeiro tenta clicar diretamente no menuitem
    const menuitem = this.page.getByRole('menuitem', { name: label });
    if (await menuitem.isVisible()) {
      await menuitem.click();
    } else {
      // Se não está visível, abre o menu hamburguer primeiro
      const navButton = this.page.getByRole('button', { name: 'Navigation' });
      if (await navButton.isVisible()) {
        await navButton.click();
        await menuitem.click();
      }
    }
  }

  /**
   * Navega para a página de Livros
   */
  async navigateToLivros() {
    await this.clickMenuItem('Livros');
  }

  /**
   * Navega para a página de Autores
   */
  async navigateToAutores() {
    await this.clickMenuItem('Autores');
  }

  /**
   * Navega para a página de Assuntos
   */
  async navigateToAssuntos() {
    await this.clickMenuItem('Assuntos');
  }

  /**
   * Navega para a página de Canais de Compra
   */
  async navigateToCanais() {
    await this.clickMenuItem('Canais');
  }

  /**
   * Navega para a página de Relatórios
   */
  async navigateToRelatorio() {
    await this.clickMenuItem('Relatório');
  }

  /**
   * Clica no logo para ir para a home
   */
  async clickBrand() {
    await this.brandLink.click();
  }

  /**
   * Verifica se há um toast visível com a mensagem
   */
  async getToastMessage(): Promise<string | null> {
    const toastMessage = this.toast.locator('.p-toast-message-text');
    if (await toastMessage.isVisible()) {
      return await toastMessage.textContent();
    }
    return null;
  }

  /**
   * Aguarda um toast aparecer com determinada mensagem
   */
  async waitForToast(message: string | RegExp) {
    await this.toast.getByText(message).waitFor({ state: 'visible' });
  }

  /**
   * Confirma um diálogo de confirmação
   */
  async confirmDialogAccept() {
    await this.page.getByRole('alertdialog', { name: /excluir/i }).getByRole('button', { name: 'Excluir' }).click();
  }

  /**
   * Rejeita um diálogo de confirmação
   */
  async confirmDialogReject() {
    await this.page.getByRole('alertdialog', { name: /excluir/i }).getByRole('button', { name: 'Cancelar' }).click();
  }

  /**
   * Verifica se o diálogo de confirmação está visível
   */
  async isConfirmDialogVisible(): Promise<boolean> {
    const dialog = this.page.getByRole('alertdialog', { name: /excluir/i });
    return await dialog.isVisible();
  }
}
