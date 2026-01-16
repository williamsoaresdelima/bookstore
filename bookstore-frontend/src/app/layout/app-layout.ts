import { ChangeDetectionStrategy, Component } from '@angular/core';
import { RouterLink, RouterOutlet } from '@angular/router';
import { ConfirmDialogModule } from 'primeng/confirmdialog';
import { MenubarModule } from 'primeng/menubar';
import { ToastModule } from 'primeng/toast';
import type { MenuItem } from 'primeng/api';

@Component({
  selector: 'app-layout',
  imports: [RouterOutlet, RouterLink, MenubarModule, ToastModule, ConfirmDialogModule],
  templateUrl: './app-layout.html',
  styleUrl: './app-layout.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class AppLayoutComponent {
  protected readonly items: MenuItem[] = [
    { label: 'Livros', icon: 'pi pi-book', routerLink: '/livros' },
    { label: 'Autores', icon: 'pi pi-users', routerLink: '/autores' },
    { label: 'Assuntos', icon: 'pi pi-tags', routerLink: '/assuntos' },
    { label: 'Canais', icon: 'pi pi-shopping-cart', routerLink: '/canais-compra' },
    { label: 'Relatório', icon: 'pi pi-chart-bar', routerLink: '/relatorios/books-by-author' }
  ];
}
