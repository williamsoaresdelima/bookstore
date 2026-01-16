import { Page, Locator, expect } from '@playwright/test';

/**
 * Page Object para o formulário de assunto (novo/editar)
 */
export class AssuntoFormPage {
  readonly page: Page;
  readonly pageTitle: Locator;
  readonly form: Locator;
  readonly descricaoInput: Locator;
  readonly saveButton: Locator;
  readonly cancelButton: Locator;

  constructor(page: Page) {
    this.page = page;
    this.pageTitle = page.locator('h1.app-page-title');
    this.form = page.locator('form');
    this.descricaoInput = page.locator('#descricao');
    this.saveButton = page.getByRole('button', { name: /salvar/i });
    this.cancelButton = page.getByRole('link', { name: /cancelar/i });
  }

  /**
   * Navega para a página de novo assunto
   */
  async gotoNew() {
    await this.page.goto('/assuntos/novo');
  }

  /**
   * Navega para a página de edição de um assunto
   */
  async gotoEdit(codAs: number) {
    await this.page.goto(`/assuntos/${codAs}/editar`);
  }

  /**
   * Aguarda o formulário carregar
   */
  async waitForFormLoad() {
    await expect(this.form).toBeVisible();
  }

  /**
   * Preenche o campo descrição
   */
  async fillDescricao(value: string) {
    await this.descricaoInput.fill(value);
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
   * Retorna o valor atual do campo descrição
   */
  async getDescricaoValue(): Promise<string> {
    return await this.descricaoInput.inputValue();
  }

  /**
   * Verifica se o botão salvar está desabilitado
   */
  async isSaveButtonDisabled(): Promise<boolean> {
    return await this.saveButton.isDisabled();
  }

  /**
   * Limpa o campo descrição
   */
  async clearDescricao() {
    await this.descricaoInput.clear();
  }
}
