import { Routes } from '@angular/router';

export const BOOKS_BY_AUTHOR_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./books-by-author-page').then((m) => m.BooksByAuthorPageComponent)
  }
];
