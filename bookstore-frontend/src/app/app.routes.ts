import { Routes } from '@angular/router';

export const routes: Routes = [
	{ path: '', pathMatch: 'full', redirectTo: 'livros' },
	{
		path: 'livros',
		loadChildren: () => import('./features/livros/livros.routes').then((m) => m.LIVROS_ROUTES)
	},
	{
		path: 'autores',
		loadChildren: () => import('./features/autores/autores.routes').then((m) => m.AUTORES_ROUTES)
	},
	{
		path: 'assuntos',
		loadChildren: () => import('./features/assuntos/assuntos.routes').then((m) => m.ASSUNTOS_ROUTES)
	},
	{
		path: 'canais-compra',
		loadChildren: () =>
			import('./features/canais-compra/canais-compra.routes').then((m) => m.CANAIS_COMPRA_ROUTES)
	},
	{
		path: 'relatorios',
		children: [
			{
				path: 'books-by-author',
				loadChildren: () =>
					import('./features/reports/books-by-author/books-by-author.routes').then(
						(m) => m.BOOKS_BY_AUTHOR_ROUTES
					)
			}
		]
	},
	{ path: '**', redirectTo: 'livros' }
];
