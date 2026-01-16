import { test, expect } from '../fixtures/base.fixture';

/**
 * Testes E2E REAIS para o módulo de Canais de Compra (integração com API)
 * Testa o fluxo completo de CRUD sem mocks
 */

test.describe('Canais de Compra - API Real', () => {
  /**
   * Teste de fluxo completo CRUD
   * Este teste realiza a sequência completa:
   * 1. Cadastrar um canal
   * 2. Ver o canal na listagem
   * 3. Editar o canal
   * 4. Ver o canal editado na listagem
   * 5. Excluir o canal
   */
  test('Fluxo CRUD completo: cadastrar, visualizar, editar e excluir canal', async ({
    canaisListPage,
    canalFormPage,
    layoutPage,
    page,
  }) => {
    // Dados únicos para o teste (com timestamp para evitar conflitos)
    const timestamp = Date.now();
    const canalOriginal = {
      nome: `Canal E2E Test ${timestamp}`,
    };

    const canalEditado = {
      nome: `Canal E2E Editado ${timestamp}`,
    };

    // ==================== PASSO 1: CADASTRAR ====================
    await test.step('1. Cadastrar um novo canal', async () => {
      // Navegar para a lista de canais
      await canaisListPage.goto();
      await canaisListPage.waitForTableLoad();

      // Clicar no botão de novo canal
      await canaisListPage.clickNew();
      await expect(page).toHaveURL('/canais-compra/novo');

      // Aguardar formulário carregar
      await canalFormPage.waitForFormLoad();

      // Verificar título da página
      const pageTitle = await canalFormPage.getPageTitle();
      expect(pageTitle).toBe('Novo canal');

      // Preencher o campo nome
      await canalFormPage.fillNome(canalOriginal.nome);

      // Salvar o canal
      await canalFormPage.clickSave();

      // Verificar redirecionamento para a lista
      await expect(page).toHaveURL('/canais-compra');

      // Aguardar toast de sucesso
      await layoutPage.waitForToast(/Canal criado/i);
    });

    // ==================== PASSO 2: VISUALIZAR NA LISTAGEM ====================
    await test.step('2. Verificar o canal cadastrado na listagem', async () => {
      // Aguardar tabela carregar
      await canaisListPage.waitForTableLoad();

      // Procurar o canal cadastrado na lista
      const row = await canaisListPage.findRowByNome(canalOriginal.nome);
      expect(row).not.toBeNull();

      // Verificar dados da linha
      if (row) {
        await expect(row).toContainText(canalOriginal.nome);
      }
    });

    // ==================== PASSO 3: EDITAR ====================
    await test.step('3. Editar o canal', async () => {
      // Clicar em editar o canal criado
      await canaisListPage.clickEditByNome(canalOriginal.nome);

      // Verificar URL de edição
      await expect(page).toHaveURL(/\/canais-compra\/\d+\/editar/);

      // Aguardar formulário carregar
      await canalFormPage.waitForFormLoad();

      // Verificar que é modo de edição
      const isEditMode = await canalFormPage.isEditMode();
      expect(isEditMode).toBe(true);

      // Aguardar dados carregarem no campo nome (API pode demorar)
      await expect(canalFormPage.nomeInput).toHaveValue(canalOriginal.nome, { timeout: 10000 });

      // Limpar e preencher novo nome
      await canalFormPage.clearNome();
      await canalFormPage.fillNome(canalEditado.nome);

      // Salvar alterações
      await canalFormPage.clickSave();

      // Verificar redirecionamento para a lista
      await expect(page).toHaveURL('/canais-compra');

      // Aguardar toast de sucesso
      await layoutPage.waitForToast(/Canal atualizado/i);
    });

    // ==================== PASSO 4: VERIFICAR EDIÇÃO ====================
    await test.step('4. Verificar o canal editado na listagem', async () => {
      // Aguardar tabela carregar
      await canaisListPage.waitForTableLoad();

      // Procurar o canal editado na lista
      const row = await canaisListPage.findRowByNome(canalEditado.nome);
      expect(row).not.toBeNull();

      // Verificar dados atualizados
      if (row) {
        await expect(row).toContainText(canalEditado.nome);
      }

      // Verificar que o canal original não existe mais (foi atualizado)
      const oldRow = await canaisListPage.findRowByNome(canalOriginal.nome);
      expect(oldRow).toBeNull();
    });

    // ==================== PASSO 5: EXCLUIR ====================
    await test.step('5. Excluir o canal', async () => {
      // Clicar em excluir o canal editado
      await canaisListPage.clickDeleteByNome(canalEditado.nome);

      // Verificar diálogo de confirmação
      const isDialogVisible = await layoutPage.isConfirmDialogVisible();
      expect(isDialogVisible).toBe(true);

      // Confirmar exclusão
      await layoutPage.confirmDialogAccept();

      // Aguardar toast de sucesso
      await layoutPage.waitForToast(/Canal excluído/i);

      // Aguardar tabela atualizar
      await canaisListPage.waitForTableLoad();

      // Verificar que o canal não está mais na lista
      const row = await canaisListPage.findRowByNome(canalEditado.nome);
      expect(row).toBeNull();
    });
  });
});

/**
 * Testes de validação do formulário (API Real)
 * Testa comportamento do formulário com validações
 */
test.describe('Canais de Compra - Validação de Formulário', () => {
  test('deve permanecer na página ao tentar salvar formulário vazio', async ({
    canalFormPage,
    page,
  }) => {
    await canalFormPage.gotoNew();
    await canalFormPage.waitForFormLoad();

    // Tentar salvar sem preencher o campo nome
    await canalFormPage.clickSave();

    // Verificar que ainda está na página de criação (não navegou)
    await expect(page).toHaveURL('/canais-compra/novo');
  });

  test('deve exibir erro ao tocar no campo nome e sair sem preencher', async ({
    canalFormPage,
    page,
  }) => {
    await canalFormPage.gotoNew();
    await canalFormPage.waitForFormLoad();

    // Tocar no campo nome e sair para disparar validação
    await canalFormPage.nomeInput.click();
    await canalFormPage.nomeInput.blur();

    // Verificar que há erro visível no formulário (campo tem classe de erro)
    const nomeHasError = await page.locator('#nome').evaluate((el) =>
      el.classList.contains('ng-invalid') && el.classList.contains('ng-touched')
    );
    expect(nomeHasError).toBe(true);
  });

  test('deve habilitar botão salvar após preencher nome', async ({
    canalFormPage,
  }) => {
    await canalFormPage.gotoNew();
    await canalFormPage.waitForFormLoad();

    // Verificar que o botão está desabilitado inicialmente (se implementado)
    // Preencher o campo nome
    await canalFormPage.fillNome('Canal Teste Validação');

    // Verificar que o botão está habilitado
    const isDisabled = await canalFormPage.isSaveButtonDisabled();
    expect(isDisabled).toBe(false);
  });

  test('deve navegar para lista ao clicar em cancelar', async ({
    canalFormPage,
    page,
  }) => {
    await canalFormPage.gotoNew();
    await canalFormPage.waitForFormLoad();

    // Preencher algo no formulário
    await canalFormPage.fillNome('Canal que será cancelado');

    // Clicar em cancelar
    await canalFormPage.clickCancel();

    // Verificar redirecionamento para a lista
    await expect(page).toHaveURL('/canais-compra');
  });
});
