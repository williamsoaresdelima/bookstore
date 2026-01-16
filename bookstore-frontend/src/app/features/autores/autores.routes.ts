import { Routes } from '@angular/router';

export const AUTORES_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./pages/autores-list-page/autores-list-page').then((m) => m.AutoresListPageComponent)
  },
  {
    path: 'novo',
    loadComponent: () =>
      import('./pages/autor-form-page/autor-form-page').then((m) => m.AutorFormPageComponent)
  },
  {
    path: ':codAu/editar',
    loadComponent: () =>
      import('./pages/autor-form-page/autor-form-page').then((m) => m.AutorFormPageComponent)
  }
];
