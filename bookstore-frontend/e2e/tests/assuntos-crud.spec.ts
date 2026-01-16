import { test, expect } from '../fixtures/base.fixture';

/**
 * Testes E2E REAIS para o módulo de Assuntos (integração com API)
 * Testa o fluxo completo de CRUD sem mocks
 */

test.describe('Assuntos - API Real', () => {
  /**
   * Teste de fluxo completo CRUD
   * Este teste realiza a sequência completa:
   * 1. Cadastrar um assunto
   * 2. Ver o assunto na listagem
   * 3. Editar o assunto
   * 4. Ver o assunto editado na listagem
   * 5. Excluir o assunto
   */
  test('Fluxo CRUD completo: cadastrar, visualizar, editar e excluir assunto', async ({
    assuntosListPage,
    assuntoFormPage,
    layoutPage,
    page,
  }) => {
    // Dados únicos para o teste (com timestamp curto para evitar validação de tamanho)
    const timestamp = Date.now().toString().slice(-6);
    const assuntoOriginal = {
      descricao: `Assunto ${timestamp}`,
    };

    const assuntoEditado = {
      descricao: `AssEdit ${timestamp}`,
    };

    // ==================== PASSO 1: CADASTRAR ====================
    await test.step('1. Cadastrar um novo assunto', async () => {
      // Navegar para a lista de assuntos
      await assuntosListPage.goto();
      await assuntosListPage.waitForTableLoad();

      // Clicar no botão de novo assunto
      await assuntosListPage.clickNew();
      await expect(page).toHaveURL('/assuntos/novo');

      // Aguardar formulário carregar
      await assuntoFormPage.waitForFormLoad();

      // Verificar título da página
      const pageTitle = await assuntoFormPage.getPageTitle();
      expect(pageTitle).toBe('Novo assunto');

      // Preencher o campo descrição
      await assuntoFormPage.fillDescricao(assuntoOriginal.descricao);

      // Salvar o assunto
      await assuntoFormPage.clickSave();

      // Verificar redirecionamento para a lista
      await expect(page).toHaveURL('/assuntos');

      // Aguardar toast de sucesso
      await layoutPage.waitForToast(/Assunto criado/i);
    });

    // ==================== PASSO 2: VISUALIZAR NA LISTAGEM ====================
    await test.step('2. Verificar o assunto cadastrado na listagem', async () => {
      // Aguardar tabela carregar
      await assuntosListPage.waitForTableLoad();

      // Procurar o assunto cadastrado na lista
      const row = await assuntosListPage.findRowByDescricao(assuntoOriginal.descricao);
      expect(row).not.toBeNull();

      // Verificar dados da linha
      if (row) {
        await expect(row).toContainText(assuntoOriginal.descricao);
      }
    });

    // ==================== PASSO 3: EDITAR ====================
    await test.step('3. Editar o assunto', async () => {
      // Clicar em editar o assunto criado
      await assuntosListPage.clickEditByDescricao(assuntoOriginal.descricao);

      // Verificar URL de edição
      await expect(page).toHaveURL(/\/assuntos\/\d+\/editar/);

      // Aguardar formulário carregar
      await assuntoFormPage.waitForFormLoad();

      // Verificar que é modo de edição
      const isEditMode = await assuntoFormPage.isEditMode();
      expect(isEditMode).toBe(true);

      // Verificar que os dados originais estão preenchidos
      const descricaoAtual = await assuntoFormPage.getDescricaoValue();
      expect(descricaoAtual).toBe(assuntoOriginal.descricao);

      // Limpar e preencher novos dados
      await assuntoFormPage.clearDescricao();
      await assuntoFormPage.fillDescricao(assuntoEditado.descricao);

      // Salvar alterações
      await assuntoFormPage.clickSave();

      // Verificar redirecionamento para a lista
      await expect(page).toHaveURL('/assuntos');

      // Aguardar toast de sucesso
      await layoutPage.waitForToast(/Assunto atualizado/i);
    });

    // ==================== PASSO 4: VERIFICAR EDIÇÃO ====================
    await test.step('4. Verificar o assunto editado na listagem', async () => {
      // Aguardar tabela carregar
      await assuntosListPage.waitForTableLoad();

      // Procurar o assunto editado na lista
      const row = await assuntosListPage.findRowByDescricao(assuntoEditado.descricao);
      expect(row).not.toBeNull();

      // Verificar que o assunto original não existe mais
      const oldRow = await assuntosListPage.findRowByDescricao(assuntoOriginal.descricao);
      expect(oldRow).toBeNull();
    });

    // ==================== PASSO 5: EXCLUIR ====================
    await test.step('5. Excluir o assunto', async () => {
      // Clicar em excluir o assunto editado
      await assuntosListPage.clickDeleteByDescricao(assuntoEditado.descricao);

      // Verificar diálogo de confirmação
      expect(await layoutPage.isConfirmDialogVisible()).toBe(true);

      // Confirmar exclusão
      await layoutPage.confirmDialogAccept();

      // Aguardar toast de sucesso
      await layoutPage.waitForToast(/Assunto excluído/i);

      // Aguardar tabela carregar
      await assuntosListPage.waitForTableLoad();

      // Verificar que o assunto foi removido
      const row = await assuntosListPage.findRowByDescricao(assuntoEditado.descricao);
      expect(row).toBeNull();
    });
  });
});

test.describe('Assuntos - Validação de Formulário', () => {
  test('deve permanecer na página ao tentar salvar formulário vazio', async ({
    assuntoFormPage,
    page,
  }) => {
    // Navegar para o formulário de novo assunto
    await assuntoFormPage.gotoNew();
    await assuntoFormPage.waitForFormLoad();

    // Tentar salvar sem preencher
    await assuntoFormPage.clickSave();

    // Verificar que permanece na mesma página
    await expect(page).toHaveURL('/assuntos/novo');
  });

  test('deve exibir erro ao tentar salvar descrição vazia', async ({
    assuntoFormPage,
    page,
  }) => {
    // Navegar para o formulário de novo assunto
    await assuntoFormPage.gotoNew();
    await assuntoFormPage.waitForFormLoad();

    // Preencher e limpar para ativar validação
    await assuntoFormPage.fillDescricao('Teste');
    await assuntoFormPage.clearDescricao();

    // Tentar salvar
    await assuntoFormPage.clickSave();

    // Verificar que permanece na mesma página
    await expect(page).toHaveURL('/assuntos/novo');
  });

  test('botão cancelar deve voltar para a listagem', async ({
    assuntoFormPage,
    page,
  }) => {
    // Navegar para o formulário de novo assunto
    await assuntoFormPage.gotoNew();
    await assuntoFormPage.waitForFormLoad();

    // Clicar em cancelar
    await assuntoFormPage.clickCancel();

    // Verificar redirecionamento para a lista
    await expect(page).toHaveURL('/assuntos');
  });
});
