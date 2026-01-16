import { test, expect } from '../fixtures/base.fixture';

/**
 * Testes E2E REAIS para o módulo de Livros (integração com API)
 * Testa o fluxo completo de CRUD sem mocks
 */

test.describe('Livros - API Real', () => {
  /**
   * Teste de fluxo completo CRUD
   * Este teste realiza a sequência completa:
   * 1. Cadastrar um livro
   * 2. Ver o livro na listagem
   * 3. Editar o livro
   * 4. Ver o livro editado na listagem
   * 5. Excluir o livro
   */
  test('Fluxo CRUD completo: cadastrar, visualizar, editar e excluir livro', async ({
    livrosListPage,
    livroFormPage,
    layoutPage,
    page,
  }) => {
    // Dados únicos para o teste (com timestamp para evitar conflitos)
    const timestamp = Date.now();
    const livroOriginal = {
      titulo: `Livro E2E Test ${timestamp}`,
      editora: 'Editora E2E',
      edicao: 1,
      anoPublicacao: '2024',
    };

    const livroEditado = {
      titulo: `Livro E2E Editado ${timestamp}`,
      editora: 'Editora E2E Atualizada',
      edicao: 2,
      anoPublicacao: '2025',
    };

    // ==================== PASSO 1: CADASTRAR ====================
    await test.step('1. Cadastrar um novo livro', async () => {
      // Navegar para a lista de livros
      await livrosListPage.goto();
      await livrosListPage.waitForTableLoad();

      // Clicar no botão de novo livro
      await livrosListPage.clickNew();
      await expect(page).toHaveURL('/livros/novo');

      // Aguardar formulário carregar
      await livroFormPage.waitForFormLoad();

      // Verificar título da página
      const pageTitle = await livroFormPage.getPageTitle();
      expect(pageTitle).toBe('Novo livro');

      // Preencher os campos do formulário
      await livroFormPage.fillTitulo(livroOriginal.titulo);
      await livroFormPage.fillEditora(livroOriginal.editora);
      await livroFormPage.fillEdicao(livroOriginal.edicao);
      await livroFormPage.fillAnoPublicacao(livroOriginal.anoPublicacao);

      // Selecionar autor (usando um autor existente no banco)
      await livroFormPage.selectAutores(['Machado de Assis']);

      // Selecionar assunto (usando um assunto existente no banco)
      await livroFormPage.selectAssuntos(['Romance']);

      // Preencher um preço (opcional)
      await livroFormPage.fillPrecoCanal('Internet', 49.9);

      // Salvar o livro
      await livroFormPage.clickSave();

      // Verificar redirecionamento para a lista
      await expect(page).toHaveURL('/livros');

      // Aguardar toast de sucesso
      await layoutPage.waitForToast(/Livro criado/i);
    });

    // ==================== PASSO 2: VISUALIZAR NA LISTAGEM ====================
    await test.step('2. Verificar o livro cadastrado na listagem', async () => {
      // Aguardar tabela carregar
      await livrosListPage.waitForTableLoad();

      // Procurar o livro cadastrado na lista
      const row = await livrosListPage.findRowByTitle(livroOriginal.titulo);
      expect(row).not.toBeNull();

      // Verificar dados da linha
      if (row) {
        await expect(row).toContainText(livroOriginal.titulo);
        await expect(row).toContainText(livroOriginal.editora);
        await expect(row).toContainText(String(livroOriginal.edicao));
        await expect(row).toContainText(livroOriginal.anoPublicacao);
      }
    });

    // ==================== PASSO 3: EDITAR ====================
    await test.step('3. Editar o livro', async () => {
      // Clicar em editar o livro criado
      await livrosListPage.clickEditByTitle(livroOriginal.titulo);

      // Verificar URL de edição
      await expect(page).toHaveURL(/\/livros\/\d+\/editar/);

      // Aguardar formulário carregar
      await livroFormPage.waitForFormLoad();

      // Verificar que é modo de edição
      const isEditMode = await livroFormPage.isEditMode();
      expect(isEditMode).toBe(true);

      // Verificar que os dados originais estão preenchidos
      const tituloAtual = await livroFormPage.getTituloValue();
      expect(tituloAtual).toBe(livroOriginal.titulo);

      // Limpar e preencher novos dados
      await livroFormPage.clearForm();

      await livroFormPage.fillTitulo(livroEditado.titulo);
      await livroFormPage.fillEditora(livroEditado.editora);
      await livroFormPage.fillEdicao(livroEditado.edicao);
      await livroFormPage.fillAnoPublicacao(livroEditado.anoPublicacao);

      // Salvar alterações
      await livroFormPage.clickSave();

      // Verificar redirecionamento para a lista
      await expect(page).toHaveURL('/livros');

      // Aguardar toast de sucesso
      await layoutPage.waitForToast(/Livro atualizado/i);
    });

    // ==================== PASSO 4: VERIFICAR EDIÇÃO ====================
    await test.step('4. Verificar o livro editado na listagem', async () => {
      // Aguardar tabela carregar
      await livrosListPage.waitForTableLoad();

      // Procurar o livro editado na lista
      const row = await livrosListPage.findRowByTitle(livroEditado.titulo);
      expect(row).not.toBeNull();

      // Verificar dados atualizados
      if (row) {
        await expect(row).toContainText(livroEditado.titulo);
        await expect(row).toContainText(livroEditado.editora);
        await expect(row).toContainText(String(livroEditado.edicao));
        await expect(row).toContainText(livroEditado.anoPublicacao);
      }

      // Verificar que o livro original não existe mais (foi atualizado)
      const oldRow = await livrosListPage.findRowByTitle(livroOriginal.titulo);
      expect(oldRow).toBeNull();
    });

    // ==================== PASSO 5: EXCLUIR ====================
    await test.step('5. Excluir o livro', async () => {
      // Clicar em excluir o livro editado
      await livrosListPage.clickDeleteByTitle(livroEditado.titulo);

      // Verificar diálogo de confirmação
      const isDialogVisible = await layoutPage.isConfirmDialogVisible();
      expect(isDialogVisible).toBe(true);

      // Confirmar exclusão
      await layoutPage.confirmDialogAccept();

      // Aguardar toast de sucesso
      await layoutPage.waitForToast(/Livro excluído/i);

      // Aguardar tabela atualizar
      await livrosListPage.waitForTableLoad();

      // Verificar que o livro não está mais na lista
      const row = await livrosListPage.findRowByTitle(livroEditado.titulo);
      expect(row).toBeNull();
    });
  });
});

/**
 * Testes de validação do formulário (API Real)
 * Testa mensagens de erro e validações
 */
test.describe('Livros - Validação de Formulário (API Real)', () => {
  test('deve permanecer na página ao tentar salvar formulário incompleto', async ({
    livroFormPage,
    page,
  }) => {
    await livroFormPage.gotoNew();
    await livroFormPage.waitForFormLoad();

    // Preencher apenas título (faltam outros campos obrigatórios)
    await livroFormPage.fillTitulo('Teste Incompleto');

    // Tentar salvar sem preencher todos os campos
    await livroFormPage.clickSave();

    // Verificar que ainda está na página de criação (não navegou)
    await expect(page).toHaveURL('/livros/novo');
  });

  test('deve exibir mensagens de erro ao tocar campos e sair sem preencher', async ({
    livroFormPage,
    page,
  }) => {
    await livroFormPage.gotoNew();
    await livroFormPage.waitForFormLoad();

    // Tocar no campo título e sair para disparar validação
    await livroFormPage.tituloInput.click();
    await livroFormPage.editoraInput.click();

    // Verificar que há erro visível no formulário (campo tem classe de erro)
    const tituloHasError = await page.locator('#titulo').evaluate((el) =>
      el.classList.contains('ng-invalid') && el.classList.contains('ng-touched')
    );
    expect(tituloHasError).toBe(true);
  });

  test('deve permitir salvar após preencher todos os campos obrigatórios', async ({
    livroFormPage,
  }) => {
    await livroFormPage.gotoNew();
    await livroFormPage.waitForFormLoad();

    // Preencher campos obrigatórios
    await livroFormPage.fillTitulo('Teste Validação Completo');
    await livroFormPage.fillEditora('Editora Teste');
    await livroFormPage.fillAnoPublicacao('2024');
    await livroFormPage.selectAutores(['Machado de Assis']);
    await livroFormPage.selectAssuntos(['Romance']);

    // Verificar que o botão está habilitado
    const isDisabled = await livroFormPage.isSaveButtonDisabled();
    expect(isDisabled).toBe(false);
  });
});
