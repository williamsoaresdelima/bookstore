import { Page, Locator, expect } from '@playwright/test';

/**
 * Page Object para o formulário de canal de compra (novo/editar)
 */
export class CanalFormPage {
  readonly page: Page;
  readonly pageTitle: Locator;
  readonly form: Locator;
  readonly nomeInput: Locator;
  readonly saveButton: Locator;
  readonly cancelButton: Locator;

  constructor(page: Page) {
    this.page = page;
    this.pageTitle = page.locator('h1.app-page-title');
    this.form = page.locator('form');
    this.nomeInput = page.locator('#nome');
    this.saveButton = page.getByRole('button', { name: /salvar/i });
    this.cancelButton = page.getByRole('link', { name: /cancelar/i });
  }

  /**
   * Navega para a página de novo canal
   */
  async gotoNew() {
    await this.page.goto('/canais-compra/novo');
  }

  /**
   * Navega para a página de edição de um canal
   */
  async gotoEdit(codCanal: number) {
    await this.page.goto(`/canais-compra/${codCanal}/editar`);
  }

  /**
   * Aguarda o formulário carregar
   */
  async waitForFormLoad() {
    await expect(this.form).toBeVisible();
  }

  /**
   * Preenche o campo nome
   */
  async fillNome(value: string) {
    await this.nomeInput.fill(value);
  }

  /**
   * Clica no botão salvar
   */
  async clickSave() {
    await this.saveButton.click();
  }

  /**
   * Clica no botão cancelar
   */
  async clickCancel() {
    await this.cancelButton.click();
  }

  /**
   * Submete o formulário
   */
  async submit() {
    await this.clickSave();
  }

  /**
   * Retorna o título da página
   */
  async getPageTitle(): Promise<string> {
    return (await this.pageTitle.textContent()) || '';
  }

  /**
   * Verifica se o formulário está em modo de edição
   */
  async isEditMode(): Promise<boolean> {
    const title = await this.getPageTitle();
    return title.toLowerCase().includes('editar');
  }

  /**
   * Retorna o valor atual do campo nome
   */
  async getNomeValue(): Promise<string> {
    return await this.nomeInput.inputValue();
  }

  /**
   * Verifica se o botão salvar está desabilitado
   */
  async isSaveButtonDisabled(): Promise<boolean> {
    return await this.saveButton.isDisabled();
  }

  /**
   * Limpa o campo nome
   */
  async clearNome() {
    await this.nomeInput.clear();
  }
}
