import { ChangeDetectionStrategy, Component, computed, effect, inject, signal } from '@angular/core';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { SelectModule } from 'primeng/select';
import { CardModule } from 'primeng/card';
import { ButtonModule } from 'primeng/button';
import { TagModule } from 'primeng/tag';
import { PageLoadingComponent } from '../../../shared/components/page-loading/page-loading';
import { ReportsApi } from '../../../core/api/resources/reports.api';
import { AutoresApi } from '../../../core/api/resources/autores.api';
import type { BookReportAuthorDto } from '../../../core/models/report.models';

type Option = { label: string; value: number | null };

@Component({
  selector: 'app-books-by-author-page',
  imports: [ReactiveFormsModule, SelectModule, CardModule, ButtonModule, TagModule, PageLoadingComponent],
  templateUrl: './books-by-author-page.html',
  styleUrl: './books-by-author-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class BooksByAuthorPageComponent {
  private readonly reportsApi = inject(ReportsApi);
  private readonly autoresApi = inject(AutoresApi);

  protected readonly loading = signal(false);
  protected readonly data = signal<BookReportAuthorDto[]>([]);

  protected readonly autorId = new FormControl<number | null>(null, { nonNullable: false });

  protected readonly autorOptions = signal<Option[]>([{ label: 'Todos', value: null }]);

  protected readonly hasData = computed(() => this.data().length > 0);
  protected readonly totals = computed(() => {
    const authors = this.data().length;
    let books = 0;
    const subjectIds = new Set<number>();

    this.data().forEach((author) => {
      books += author.livros.length;
      author.livros.forEach((book) => {
        book.assuntos.forEach((subject) => subjectIds.add(subject.assuntoId));
      });
    });

    return { authors, books, subjects: subjectIds.size };
  });

  constructor() {
    effect(() => {
      this.loadAutores();
      void this.loadReport();
    });
  }

  protected refresh() {
    void this.loadReport();
  }

  private loadAutores() {
    // Best-effort: fetch a large page for filter.
    this.autoresApi.list(1, 1000).subscribe({
      next: (res) => {
        const opts: Option[] = [{ label: 'Todos', value: null }];
        opts.push(...res.items.map((a) => ({ label: a.nome, value: a.codAu })));
        this.autorOptions.set(opts);
      }
    });
  }

  private async loadReport() {
    this.loading.set(true);
    const autorId = this.autorId.value;

    this.reportsApi.booksByAuthor(autorId).subscribe({
      next: (rows) => {
        this.data.set(rows);
        this.loading.set(false);
      },
      error: () => {
        this.loading.set(false);
      }
    });
  }
}
