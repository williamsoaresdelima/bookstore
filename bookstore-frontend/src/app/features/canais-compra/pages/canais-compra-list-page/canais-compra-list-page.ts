import { ChangeDetectionStrategy, Component, effect, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { ConfirmationService } from 'primeng/api';
import { ButtonModule } from 'primeng/button';
import { CardModule } from 'primeng/card';
import { PaginatorModule, type PaginatorState } from 'primeng/paginator';
import { SkeletonModule } from 'primeng/skeleton';
import { TableModule } from 'primeng/table';
import { TooltipModule } from 'primeng/tooltip';
import type { CanalCompraDto } from '../../../../core/models/canal-compra.models';
import { CanaisCompraApi } from '../../../../core/api/resources/canais-compra.api';
import { ToastService } from '../../../../core/ui/toast.service';

@Component({
  selector: 'app-canais-compra-list-page',
  imports: [ButtonModule, CardModule, PaginatorModule, SkeletonModule, TableModule, TooltipModule],
  templateUrl: './canais-compra-list-page.html',
  styleUrl: './canais-compra-list-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class CanaisCompraListPageComponent {
  private readonly api = inject(CanaisCompraApi);
  private readonly router = inject(Router);
  private readonly confirm = inject(ConfirmationService);
  private readonly toast = inject(ToastService);

  protected readonly loading = signal(false);
  protected readonly page = signal(1);
  protected readonly pageSize = signal(20);
  protected readonly totalCount = signal(0);
  protected readonly items = signal<CanalCompraDto[]>([]);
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
    void this.router.navigate(['/canais-compra/novo']);
  }

  protected navigateEdit(codCanal: number) {
    void this.router.navigate([`/canais-compra/${codCanal}/editar`]);
  }

  confirmDelete(item: CanalCompraDto) {
    this.confirm.confirm({
      header: 'Excluir canal de compra',
      message: `Deseja excluir "${item.nome}"?`,
      acceptLabel: 'Excluir',
      rejectLabel: 'Cancelar',
      acceptButtonStyleClass: 'p-button-danger',
      icon: 'pi pi-exclamation-triangle',
      accept: () => {
        this.api.delete(item.codCanal).subscribe({
          next: () => {
            this.toast.success('Canal excluído');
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
