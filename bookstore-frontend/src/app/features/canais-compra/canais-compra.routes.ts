import { Routes } from '@angular/router';

export const CANAIS_COMPRA_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./pages/canais-compra-list-page/canais-compra-list-page').then(
        (m) => m.CanaisCompraListPageComponent
      )
  },
  {
    path: 'novo',
    loadComponent: () =>
      import('./pages/canal-compra-form-page/canal-compra-form-page').then(
        (m) => m.CanalCompraFormPageComponent
      )
  },
  {
    path: ':codCanal/editar',
    loadComponent: () =>
      import('./pages/canal-compra-form-page/canal-compra-form-page').then(
        (m) => m.CanalCompraFormPageComponent
      )
  }
];
