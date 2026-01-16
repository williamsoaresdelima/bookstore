import { Routes } from '@angular/router';

export const LIVROS_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./pages/livros-list-page/livros-list-page').then((m) => m.LivrosListPageComponent)
  },
  {
    path: 'novo',
    loadComponent: () =>
      import('./pages/livro-form-page/livro-form-page.component').then((m) => m.LivroFormPageComponent)
  },
  {
    path: ':codL/editar',
    loadComponent: () =>
      import('./pages/livro-form-page/livro-form-page.component').then((m) => m.LivroFormPageComponent)
  }
];
