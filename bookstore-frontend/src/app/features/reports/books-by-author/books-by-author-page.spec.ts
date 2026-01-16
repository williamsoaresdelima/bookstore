import { vi, type MockedObject } from "vitest";
import { TestBed } from '@angular/core/testing';
import { NoopAnimationsModule } from '@angular/platform-browser/animations';
import { of } from 'rxjs';
import { AutoresApi } from '../../../core/api/resources/autores.api';
import { ReportsApi } from '../../../core/api/resources/reports.api';
import type { BookReportAuthorDto } from '../../../core/models/report.models';
import { BooksByAuthorPageComponent } from './books-by-author-page';

describe('BooksByAuthorPageComponent', () => {
    let autoresApi: MockedObject<AutoresApi>;
    let reportsApi: MockedObject<ReportsApi>;

    const reportData: BookReportAuthorDto[] = [
        {
            autorId: 1,
            autorNome: 'Autor 1',
            livros: [
                {
                    livroId: 10,
                    livroTitulo: 'Livro 1',
                    livroEditora: 'Editora',
                    livroEdicao: 2,
                    livroAnoPublicacao: '2020',
                    assuntos: [
                        { assuntoId: 5, assuntoDescricao: 'Assunto' },
                        { assuntoId: 6, assuntoDescricao: 'Outro' }
                    ]
                }
            ]
        }
    ];

    beforeEach(async () => {
        autoresApi = {
            list: vi.fn().mockName("AutoresApi.list")
        } as MockedObject<AutoresApi>;
        reportsApi = {
            booksByAuthor: vi.fn().mockName("ReportsApi.booksByAuthor")
        } as MockedObject<ReportsApi>;

        autoresApi.list.mockReturnValue(of({ items: [{ codAu: 1, nome: 'Autor 1' }], page: 1, pageSize: 1000, totalCount: 1 }));
        reportsApi.booksByAuthor.mockReturnValue(of(reportData));

        await TestBed.configureTestingModule({
            imports: [BooksByAuthorPageComponent, NoopAnimationsModule],
            providers: [
                { provide: AutoresApi, useValue: autoresApi },
                { provide: ReportsApi, useValue: reportsApi }
            ]
        }).compileComponents();
    });

    it('should load authors and report data on init', () => {
        const fixture = TestBed.createComponent(BooksByAuthorPageComponent);
        fixture.detectChanges();

        expect(autoresApi.list).toHaveBeenCalledWith(1, 1000);
        expect(reportsApi.booksByAuthor).toHaveBeenCalled();
        expect(fixture.nativeElement.textContent).toContain('Autor 1');
        expect(fixture.nativeElement.textContent).toContain('Livro 1');
    });

    it('should compute summary totals when data is present', () => {
        const fixture = TestBed.createComponent(BooksByAuthorPageComponent);
        const component = fixture.componentInstance as BooksByAuthorPageComponent & {
            totals: any;
        };
        fixture.detectChanges();

        expect(component.totals()).toEqual({ authors: 1, books: 1, subjects: 2 });
    });

    it('should show empty message when no data is returned', () => {
        reportsApi.booksByAuthor.mockReturnValue(of([]));

        const fixture = TestBed.createComponent(BooksByAuthorPageComponent);
        fixture.detectChanges();

        expect(fixture.nativeElement.textContent).toContain('Nenhum dado encontrado.');
    });

    it('should refresh the report when action is triggered', () => {
        const fixture = TestBed.createComponent(BooksByAuthorPageComponent);
        const component = fixture.componentInstance as BooksByAuthorPageComponent;
        fixture.detectChanges();

        reportsApi.booksByAuthor.mockClear();
        (component as unknown as {
            refresh: () => void;
        }).refresh();

        expect(reportsApi.booksByAuthor).toHaveBeenCalled();
    });
});
