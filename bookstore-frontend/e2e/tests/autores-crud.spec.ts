import { test, expect } from '../fixtures/base.fixture';

/**
 * Testes E2E REAIS para o módulo de Autores (integração com API)
 * Testa o fluxo completo de CRUD sem mocks
 */

test.describe('Autores - API Real', () => {
  /**
   * Teste de fluxo completo CRUD
   * Este teste realiza a sequência completa:
   * 1. Cadastrar um autor
   * 2. Ver o autor na listagem
   * 3. Editar o autor
   * 4. Ver o autor editado na listagem
   * 5. Excluir o autor
   */
  test('Fluxo CRUD completo: cadastrar, visualizar, editar e excluir autor', async ({
    autoresListPage,
    autorFormPage,
    layoutPage,
    page,
  }) => {
    // Dados únicos para o teste (com timestamp para evitar conflitos)
    const timestamp = Date.now();
    const autorOriginal = {
      nome: `Autor E2E Test ${timestamp}`,
    };

    const autorEditado = {
      nome: `Autor E2E Editado ${timestamp}`,
    };

    // ==================== PASSO 1: CADASTRAR ====================
    await test.step('1. Cadastrar um novo autor', async () => {
      // Navegar para a lista de autores
      await autoresListPage.goto();
      await autoresListPage.waitForTableLoad();

      // Clicar no botão de novo autor
      await autoresListPage.clickNew();
      await expect(page).toHaveURL('/autores/novo');

      // Aguardar formulário carregar
      await autorFormPage.waitForFormLoad();

      // Verificar título da página
      const pageTitle = await autorFormPage.getPageTitle();
      expect(pageTitle).toBe('Novo autor');

      // Preencher o campo nome
      await autorFormPage.fillNome(autorOriginal.nome);

      // Salvar o autor
      await autorFormPage.clickSave();

      // Verificar redirecionamento para a lista
      await expect(page).toHaveURL('/autores');

      // Aguardar toast de sucesso
      await layoutPage.waitForToast(/Autor criado/i);
    });

    // ==================== PASSO 2: VISUALIZAR NA LISTAGEM ====================
    await test.step('2. Verificar o autor cadastrado na listagem', async () => {
      // Aguardar tabela carregar
      await autoresListPage.waitForTableLoad();

      // Procurar o autor cadastrado na lista
      const row = await autoresListPage.findRowByNome(autorOriginal.nome);
      expect(row).not.toBeNull();

      // Verificar dados da linha
      if (row) {
        await expect(row).toContainText(autorOriginal.nome);
      }
    });

    // ==================== PASSO 3: EDITAR ====================
    await test.step('3. Editar o autor', async () => {
      // Clicar em editar o autor criado
      await autoresListPage.clickEditByNome(autorOriginal.nome);

      // Verificar URL de edição
      await expect(page).toHaveURL(/\/autores\/\d+\/editar/);

      // Aguardar formulário carregar
      await autorFormPage.waitForFormLoad();

      // Verificar que é modo de edição
      const isEditMode = await autorFormPage.isEditMode();
      expect(isEditMode).toBe(true);

      // Aguardar que os dados originais sejam preenchidos no campo
      await expect(page.locator('#nome')).toHaveValue(autorOriginal.nome);

      // Limpar e preencher novos dados
      await autorFormPage.clearNome();
      await autorFormPage.fillNome(autorEditado.nome);

      // Salvar alterações
      await autorFormPage.clickSave();

      // Verificar redirecionamento para a lista
      await expect(page).toHaveURL('/autores');

      // Aguardar toast de sucesso
      await layoutPage.waitForToast(/Autor atualizado/i);
    });

    // ==================== PASSO 4: VERIFICAR EDIÇÃO ====================
    await test.step('4. Verificar o autor editado na listagem', async () => {
      // Aguardar tabela carregar
      await autoresListPage.waitForTableLoad();

      // Procurar o autor editado na lista
      const row = await autoresListPage.findRowByNome(autorEditado.nome);
      expect(row).not.toBeNull();

      // Verificar dados atualizados
      if (row) {
        await expect(row).toContainText(autorEditado.nome);
      }

      // Verificar que o autor original não existe mais (foi atualizado)
      const oldRow = await autoresListPage.findRowByNome(autorOriginal.nome);
      expect(oldRow).toBeNull();
    });

    // ==================== PASSO 5: EXCLUIR ====================
    await test.step('5. Excluir o autor', async () => {
      // Clicar em excluir o autor editado
      await autoresListPage.clickDeleteByNome(autorEditado.nome);

      // Verificar diálogo de confirmação
      const isDialogVisible = await layoutPage.isConfirmDialogVisible();
      expect(isDialogVisible).toBe(true);

      // Confirmar exclusão
      await layoutPage.confirmDialogAccept();

      // Aguardar toast de sucesso
      await layoutPage.waitForToast(/Autor excluído/i);

      // Aguardar tabela atualizar
      await autoresListPage.waitForTableLoad();

      // Verificar que o autor não está mais na lista
      const row = await autoresListPage.findRowByNome(autorEditado.nome);
      expect(row).toBeNull();
    });
  });
});

/**
 * Testes de validação do formulário (API Real)
 * Testa mensagens de erro e validações
 */
test.describe('Autores - Validação de Formulário', () => {
  test('deve permanecer na página ao tentar salvar formulário vazio', async ({
    autorFormPage,
    page,
  }) => {
    await autorFormPage.gotoNew();
    await autorFormPage.waitForFormLoad();

    // Tentar salvar sem preencher o nome
    await autorFormPage.clickSave();

    // Verificar que ainda está na página de criação (não navegou)
    await expect(page).toHaveURL('/autores/novo');
  });

  test('deve exibir erro ao tocar no campo nome e sair sem preencher', async ({
    autorFormPage,
    page,
  }) => {
    await autorFormPage.gotoNew();
    await autorFormPage.waitForFormLoad();

    // Tocar no campo nome e sair para disparar validação
    await autorFormPage.fillNome('');
    await page.locator('body').click(); // Clicar fora para perder foco

    // Verificar que há erro visível no formulário (campo tem classe de erro)
    const nomeHasError = await page.locator('#nome').evaluate((el) =>
      el.classList.contains('ng-invalid') && el.classList.contains('ng-touched')
    );
    expect(nomeHasError).toBe(true);
  });

  test('deve permitir salvar após preencher o campo nome', async ({
    autorFormPage,
  }) => {
    await autorFormPage.gotoNew();
    await autorFormPage.waitForFormLoad();

    // Preencher o campo nome
    await autorFormPage.fillNome('Autor Teste Validação');

    // Verificar que o botão está habilitado
    const isDisabled = await autorFormPage.isSaveButtonDisabled();
    expect(isDisabled).toBe(false);
  });
});
