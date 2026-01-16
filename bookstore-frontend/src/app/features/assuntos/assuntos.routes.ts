import { Routes } from '@angular/router';

export const ASSUNTOS_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./pages/assuntos-list-page/assuntos-list-page').then((m) => m.AssuntosListPageComponent)
  },
  {
    path: 'novo',
    loadComponent: () =>
      import('./pages/assunto-form-page/assunto-form-page').then((m) => m.AssuntoFormPageComponent)
  },
  {
    path: ':codAs/editar',
    loadComponent: () =>
      import('./pages/assunto-form-page/assunto-form-page').then((m) => m.AssuntoFormPageComponent)
  }
];
