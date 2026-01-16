import { test as base } from '@playwright/test';
import { LayoutPage } from '../pages/layout.page';
import { LivrosListPage } from '../pages/livros-list.page';
import { LivroFormPage } from '../pages/livro-form.page';
import { AutoresListPage } from '../pages/autores-list.page';
import { AutorFormPage } from '../pages/autor-form.page';
import { AssuntosListPage } from '../pages/assuntos-list.page';
import { AssuntoFormPage } from '../pages/assunto-form.page';
import { CanaisListPage } from '../pages/canais-list.page';
import { CanalFormPage } from '../pages/canal-form.page';
import { ReportPage } from '../pages/report.page';

/**
 * Custom fixture type extending Playwright's test with Page Objects
 */
type BookstoreFixtures = {
  layoutPage: LayoutPage;
  livrosListPage: LivrosListPage;
  livroFormPage: LivroFormPage;
  autoresListPage: AutoresListPage;
  autorFormPage: AutorFormPage;
  assuntosListPage: AssuntosListPage;
  assuntoFormPage: AssuntoFormPage;
  canaisListPage: CanaisListPage;
  canalFormPage: CanalFormPage;
  reportPage: ReportPage;
};

/**
 * Extended test with all Page Objects pre-configured
 */
export const test = base.extend<BookstoreFixtures>({
  layoutPage: async ({ page }, use) => {
    await use(new LayoutPage(page));
  },
  livrosListPage: async ({ page }, use) => {
    await use(new LivrosListPage(page));
  },
  livroFormPage: async ({ page }, use) => {
    await use(new LivroFormPage(page));
  },
  autoresListPage: async ({ page }, use) => {
    await use(new AutoresListPage(page));
  },
  autorFormPage: async ({ page }, use) => {
    await use(new AutorFormPage(page));
  },
  assuntosListPage: async ({ page }, use) => {
    await use(new AssuntosListPage(page));
  },
  assuntoFormPage: async ({ page }, use) => {
    await use(new AssuntoFormPage(page));
  },
  canaisListPage: async ({ page }, use) => {
    await use(new CanaisListPage(page));
  },
  canalFormPage: async ({ page }, use) => {
    await use(new CanalFormPage(page));
  },
  reportPage: async ({ page }, use) => {
    await use(new ReportPage(page));
  },
});

export { expect } from '@playwright/test';
