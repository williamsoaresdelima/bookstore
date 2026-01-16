import { test, expect } from '../fixtures/base.fixture';
import { mockAllApis } from '../utils/api-mock.util';
import AxeBuilder from '@axe-core/playwright';

test.describe('Navegação', () => {
  test.beforeEach(async ({ page }) => {
    await mockAllApis(page);
    await page.goto('/');
  });

  test('deve redirecionar / para /livros', async ({ page }) => {
    await expect(page).toHaveURL('/livros');
  });

  test('deve mostrar o título da página de livros', async ({ livrosListPage }) => {
    await livrosListPage.waitForTableLoad();
    const title = await livrosListPage.getPageTitle();
    expect(title).toBe('Livros');
  });

  test('deve navegar para Autores', async ({ layoutPage, page }) => {
    await layoutPage.navigateToAutores();
    await expect(page).toHaveURL('/autores');
    await expect(page.getByRole('heading', { level: 1 })).toHaveText('Autores');
  });

  test('deve navegar para Assuntos', async ({ layoutPage, page }) => {
    await layoutPage.navigateToAssuntos();
    await expect(page).toHaveURL('/assuntos');
    await expect(page.getByRole('heading', { level: 1 })).toHaveText('Assuntos');
  });

  test('deve navegar para Canais', async ({ layoutPage, page }) => {
    await layoutPage.navigateToCanais();
    await expect(page).toHaveURL('/canais-compra');
    await expect(page.getByRole('heading', { level: 1 })).toHaveText('Canais de Compra');
  });

  test('deve navegar para Relatório', async ({ layoutPage, page }) => {
    await layoutPage.navigateToRelatorio();
    await expect(page).toHaveURL('/relatorios/books-by-author');
    await expect(page.getByRole('heading', { level: 1 })).toContainText('Relatório');
  });

  test('deve navegar para home ao clicar no logo', async ({ layoutPage, page }) => {
    // Primeiro navega para outra página
    await layoutPage.navigateToAutores();
    await expect(page).toHaveURL('/autores');

    // Depois clica no logo
    await layoutPage.clickBrand();
    await expect(page).toHaveURL('/livros');
  });

  test('deve ter o menubar visível', async ({ layoutPage }) => {
    await expect(layoutPage.menubar).toBeVisible();
  });

  test('deve ter os itens do menu', async ({ page }) => {
    const menuItems = ['Livros', 'Autores', 'Assuntos', 'Canais', 'Relatório'];

    for (const item of menuItems) {
      await expect(page.getByRole('menuitem', { name: item })).toBeVisible();
    }
  });
});

test.describe('Acessibilidade - Navegação', () => {
  test('página inicial não deve ter violações críticas de acessibilidade', async ({ page, livrosListPage }) => {
    await page.goto('/livros');
    await livrosListPage.waitForTableLoad();
    
    const accessibilityScanResults = await new AxeBuilder({ page })
      .withTags(['wcag2a', 'wcag2aa'])
      .exclude('.p-paginator') // Paginator pode ter issues conhecidos
      .exclude('.p-button') // Excluir botões PrimeNG com issues de contraste conhecidos
      .analyze();

    // Filtra apenas violações críticas
    const criticalViolations = accessibilityScanResults.violations.filter(
      v => v.impact === 'critical'
    );

    expect(criticalViolations).toEqual([]);
  });

  test('skip link deve estar presente', async ({ page }) => {
    await page.goto('/');
    const skipLink = page.getByRole('link', { name: 'Pular para o conteúdo principal' });
    await expect(skipLink).toBeAttached();
  });
});
