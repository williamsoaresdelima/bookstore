import { ChangeDetectionStrategy, Component, effect, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { ConfirmationService } from 'primeng/api';
import { ButtonModule } from 'primeng/button';
import { CardModule } from 'primeng/card';
import { PaginatorModule, type PaginatorState } from 'primeng/paginator';
import { SkeletonModule } from 'primeng/skeleton';
import { TableModule } from 'primeng/table';
import { TooltipModule } from 'primeng/tooltip';
import type { AutorDto } from '../../../../core/models/autor.models';
import { AutoresApi } from '../../../../core/api/resources/autores.api';
import { ToastService } from '../../../../core/ui/toast.service';

@Component({
  selector: 'app-autores-list-page',
  imports: [ButtonModule, CardModule, PaginatorModule, SkeletonModule, TableModule, TooltipModule],
  templateUrl: './autores-list-page.html',
  styleUrl: './autores-list-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class AutoresListPageComponent {
  private readonly api = inject(AutoresApi);
  private readonly router = inject(Router);
  private readonly confirm = inject(ConfirmationService);
  private readonly toast = inject(ToastService);

  protected readonly loading = signal(false);
  protected readonly page = signal(1);
  protected readonly pageSize = signal(20);
  protected readonly totalCount = signal(0);
  protected readonly items = signal<AutorDto[]>([]);
  protected readonly skeletonRows = Array.from({ length: 6 });

  constructor() {
    effect(() => {
      void this.load();
    });
  }

  onPageChange(event: PaginatorState) {
    const pageIndex = event.page ?? 0;
    const rows = event.rows ?? this.pageSize();
    this.page.set(pageIndex + 1);
    this.pageSize.set(rows);
  }

  protected navigateNew() {
    void this.router.navigate(['/autores/novo']);
  }

  protected navigateEdit(codAu: number) {
    void this.router.navigate([`/autores/${codAu}/editar`]);
  }

  confirmDelete(item: AutorDto) {
    this.confirm.confirm({
      header: 'Excluir autor',
      message: `Deseja excluir "${item.nome}"?`,
      acceptLabel: 'Excluir',
      rejectLabel: 'Cancelar',
      acceptButtonStyleClass: 'p-button-danger',
      icon: 'pi pi-exclamation-triangle',
      accept: () => {
        this.api.delete(item.codAu).subscribe({
          next: () => {
            this.toast.success('Autor excluído');
            void this.load();
          }
        });
      }
    });
  }

  private load() {
    this.loading.set(true);
    const page = this.page();
    const pageSize = this.pageSize();

    this.api.list(page, pageSize).subscribe({
      next: (res) => {
        this.items.set(res.items);
        this.totalCount.set(res.totalCount);
        this.loading.set(false);
      },
      error: () => {
        this.loading.set(false);
      }
    });
  }
}
