import { Page, Locator, expect } from '@playwright/test';

/**
 * Page Object para o formulário de livro (novo/editar)
 */
export class LivroFormPage {
  readonly page: Page;
  readonly pageTitle: Locator;
  readonly pageLoading: Locator;
  readonly form: Locator;

  // Campos do formulário
  readonly tituloInput: Locator;
  readonly editoraInput: Locator;
  readonly edicaoInput: Locator;
  readonly anoPublicacaoInput: Locator;
  readonly autoresSelect: Locator;
  readonly assuntosSelect: Locator;

  // Botões
  readonly saveButton: Locator;
  readonly cancelButton: Locator;

  constructor(page: Page) {
    this.page = page;
    this.pageTitle = page.getByRole('heading', { level: 1 });
    this.pageLoading = page.locator('app-page-loading');
    this.form = page.locator('form');

    // Campos - usando labels acessíveis
    this.tituloInput = page.getByRole('textbox', { name: 'Título' });
    this.editoraInput = page.getByRole('textbox', { name: 'Editora' });
    this.edicaoInput = page.getByRole('spinbutton', { name: 'Edição' });
    this.anoPublicacaoInput = page.getByRole('textbox', { name: 'Ano de publicação' });
    // PrimeNG MultiSelect: o combobox interno é hidden, usar o componente p-multiselect
    this.autoresSelect = page.locator('p-multiselect[inputId="autores"]');
    this.assuntosSelect = page.locator('p-multiselect[inputId="assuntos"]');

    // Botões
    this.saveButton = page.getByRole('button', { name: /salvar/i });
    this.cancelButton = page.getByRole('link', { name: /cancelar/i });
  }

  /**
   * Navega para a página de novo livro
   */
  async gotoNew() {
    await this.page.goto('/livros/novo');
  }

  /**
   * Navega para a página de edição de um livro
   */
  async gotoEdit(codL: number) {
    await this.page.goto(`/livros/${codL}/editar`);
  }

  /**
   * Aguarda o formulário carregar
   */
  async waitForFormLoad() {
    // Aguarda o loading desaparecer e o título aparecer
    await expect(this.pageLoading).not.toBeVisible({ timeout: 10000 });
    await expect(this.pageTitle).toBeVisible({ timeout: 10000 });
    await expect(this.tituloInput).toBeVisible({ timeout: 5000 });
  }

  /**
   * Preenche o campo título
   */
  async fillTitulo(value: string) {
    await this.tituloInput.fill(value);
  }

  /**
   * Preenche o campo editora
   */
  async fillEditora(value: string) {
    await this.editoraInput.fill(value);
  }

  /**
   * Preenche o campo edição
   */
  async fillEdicao(value: number) {
    await this.edicaoInput.fill(String(value));
  }

  /**
   * Preenche o campo ano de publicação
   */
  async fillAnoPublicacao(value: string) {
    await this.anoPublicacaoInput.fill(value);
  }

  /**
   * Seleciona autores no multiselect
   */
  async selectAutores(nomes: string[]) {
    await this.autoresSelect.click();
    for (const nome of nomes) {
      await this.page.getByRole('option', { name: nome }).click();
    }
    // Fecha o dropdown clicando fora
    await this.pageTitle.click();
  }

  /**
   * Seleciona assuntos no multiselect
   */
  async selectAssuntos(descricoes: string[]) {
    await this.assuntosSelect.click();
    for (const descricao of descricoes) {
      await this.page.getByRole('option', { name: descricao }).click();
    }
    // Fecha o dropdown clicando fora
    await this.pageTitle.click();
  }

  /**
   * Preenche o preço de um canal
   */
  async fillPrecoCanal(canalNome: string, preco: number) {
    const priceRow = this.page.locator('.price-row').filter({ hasText: canalNome });
    const input = priceRow.locator('input');
    await input.fill(String(preco));
  }

  /**
   * Preenche todos os campos do formulário
   */
  async fillForm(data: {
    titulo: string;
    editora: string;
    edicao: number;
    anoPublicacao: string;
    autores?: string[];
    assuntos?: string[];
    precos?: { canal: string; preco: number }[];
  }) {
    await this.fillTitulo(data.titulo);
    await this.fillEditora(data.editora);
    await this.fillEdicao(data.edicao);
    await this.fillAnoPublicacao(data.anoPublicacao);

    if (data.autores && data.autores.length > 0) {
      await this.selectAutores(data.autores);
    }

    if (data.assuntos && data.assuntos.length > 0) {
      await this.selectAssuntos(data.assuntos);
    }

    if (data.precos) {
      for (const { canal, preco } of data.precos) {
        await this.fillPrecoCanal(canal, preco);
      }
    }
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
   * Verifica se o campo título tem erro
   */
  async hasTituloError(): Promise<boolean> {
    const errorElement = this.tituloInput.locator('~ app-field-errors .field-error');
    return await errorElement.isVisible();
  }

  /**
   * Retorna a mensagem de erro do campo título
   */
  async getTituloErrorMessage(): Promise<string | null> {
    const errorElement = this.page.locator('#titulo ~ app-field-errors .field-error');
    if (await errorElement.isVisible()) {
      return await errorElement.textContent();
    }
    return null;
  }

  /**
   * Verifica se o formulário está em modo de edição
   */
  async isEditMode(): Promise<boolean> {
    const title = await this.getPageTitle();
    return title.toLowerCase().includes('editar');
  }

  /**
   * Retorna o valor atual do campo título
   */
  async getTituloValue(): Promise<string> {
    return await this.tituloInput.inputValue();
  }

  /**
   * Retorna o valor atual do campo editora
   */
  async getEditoraValue(): Promise<string> {
    return await this.editoraInput.inputValue();
  }

  /**
   * Verifica se o botão salvar está desabilitado
   */
  async isSaveButtonDisabled(): Promise<boolean> {
    return await this.saveButton.isDisabled();
  }

  /**
   * Limpa todos os campos do formulário
   */
  async clearForm() {
    await this.tituloInput.clear();
    await this.editoraInput.clear();
    await this.edicaoInput.clear();
    await this.anoPublicacaoInput.clear();
  }
}
