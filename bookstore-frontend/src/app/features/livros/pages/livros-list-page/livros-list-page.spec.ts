import { vi, type MockedObject } from "vitest";
import { TestBed } from '@angular/core/testing';
import { By } from '@angular/platform-browser';
import { NoopAnimationsModule } from '@angular/platform-browser/animations';
import { Router } from '@angular/router';
import { RouterTestingModule } from '@angular/router/testing';
import { ConfirmationService } from 'primeng/api';
import { of } from 'rxjs';
import { LivrosApi } from '../../../../core/api/resources/livros.api';
import type { LivroListItemDto } from '../../../../core/models/livro.models';
import type { PagedResult } from '../../../../core/models/paged-result';
import { ToastService } from '../../../../core/ui/toast.service';
import { LivrosListPageComponent } from './livros-list-page';

describe('LivrosListPageComponent', () => {
    let api: MockedObject<LivrosApi>;
    let confirm: MockedObject<ConfirmationService>;
    let toast: MockedObject<ToastService>;
    let router: Router;

    const sampleItem: LivroListItemDto = {
        codL: 1,
        titulo: 'Livro 1',
        editora: 'Editora',
        edicao: 1,
        anoPublicacao: '2020'
    };
    const samplePage: PagedResult<LivroListItemDto> = {
        items: [sampleItem],
        page: 1,
        pageSize: 20,
        totalCount: 1
    };

    beforeEach(async () => {
        api = {
            list: vi.fn().mockName("LivrosApi.list"),
            delete: vi.fn().mockName("LivrosApi.delete")
        } as MockedObject<LivrosApi>;
        api.list.mockReturnValue(of(samplePage));
        api.delete.mockReturnValue(of(void 0));

        confirm = {
            confirm: vi.fn().mockName("ConfirmationService.confirm")
        } as MockedObject<ConfirmationService>;
        toast = {
            success: vi.fn().mockName("ToastService.success")
        } as MockedObject<ToastService>;

        await TestBed.configureTestingModule({
            imports: [LivrosListPageComponent, RouterTestingModule, NoopAnimationsModule],
            providers: [
                { provide: LivrosApi, useValue: api },
                { provide: ConfirmationService, useValue: confirm },
                { provide: ToastService, useValue: toast }
            ]
        }).compileComponents();

        router = TestBed.inject(Router);
        vi.spyOn(router, 'navigate').mockResolvedValue(true);
    });

    it('should load livros on init and render rows', () => {
        const fixture = TestBed.createComponent(LivrosListPageComponent);
        fixture.detectChanges();

        expect(api.list).toHaveBeenCalledWith(1, 20);
        expect(fixture.nativeElement.textContent).toContain('Livro 1');
    });

    it('should navigate to new livro when clicking the header button', () => {
        const fixture = TestBed.createComponent(LivrosListPageComponent);
        fixture.detectChanges();

        const buttons = fixture.debugElement.queryAll(By.css('p-button'));
        buttons[0].triggerEventHandler('onClick');

        expect(router.navigate).toHaveBeenCalledWith(['/livros/novo']);
    });

    it('should update paging signals on paginator change', () => {
        const fixture = TestBed.createComponent(LivrosListPageComponent);
        const component = fixture.componentInstance as LivrosListPageComponent & {
            page: () => number;
            pageSize: () => number;
            onPageChange: (event: {
                page: number;
                rows: number;
            }) => void;
        };

        component.onPageChange({ page: 2, rows: 50 });

        expect(component.page()).toBe(3);
        expect(component.pageSize()).toBe(50);
    });

    it('should show empty message when no livros are returned', () => {
        api.list.mockReturnValue(of({
            items: [],
            page: 1,
            pageSize: 20,
            totalCount: 0
        }));

        const fixture = TestBed.createComponent(LivrosListPageComponent);
        fixture.detectChanges();

        expect(fixture.nativeElement.textContent).toContain('Nenhum livro encontrado.');
    });

    it('should confirm deletion and reload the list on accept', () => {
        const fixture = TestBed.createComponent(LivrosListPageComponent);
        const component = fixture.componentInstance as LivrosListPageComponent;
        fixture.detectChanges();

        api.list.mockClear();

        const item: LivroListItemDto = {
            codL: 7,
            titulo: 'Livro 7',
            editora: 'Editora',
            edicao: 1,
            anoPublicacao: '2024'
        };
        (component as unknown as {
            confirmDelete(livro: LivroListItemDto): void;
        }).confirmDelete(item);

        expect(confirm.confirm).toHaveBeenCalled();
        const confirmConfig = vi.mocked(confirm.confirm).mock.lastCall?.[0];
        expect(confirmConfig).toBeDefined();
        confirmConfig!.accept?.();

        expect(api.delete).toHaveBeenCalledWith(7);
        expect(toast.success).toHaveBeenCalledWith('Livro excluído');
        expect(api.list).toHaveBeenCalled();
    });
});
