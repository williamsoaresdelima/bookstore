import { vi, type MockedObject } from "vitest";
import { TestBed } from '@angular/core/testing';
import { By } from '@angular/platform-browser';
import { NoopAnimationsModule } from '@angular/platform-browser/animations';
import { Router } from '@angular/router';
import { RouterTestingModule } from '@angular/router/testing';
import { ConfirmationService } from 'primeng/api';
import { of } from 'rxjs';
import { AutoresApi } from '../../../../core/api/resources/autores.api';
import type { AutorDto } from '../../../../core/models/autor.models';
import type { PagedResult } from '../../../../core/models/paged-result';
import { ToastService } from '../../../../core/ui/toast.service';
import { AutoresListPageComponent } from './autores-list-page';

describe('AutoresListPageComponent', () => {
    let api: MockedObject<AutoresApi>;
    let confirm: MockedObject<ConfirmationService>;
    let toast: MockedObject<ToastService>;
    let router: Router;

    const sampleItem: AutorDto = { codAu: 1, nome: 'Autor 1' };
    const samplePage: PagedResult<AutorDto> = {
        items: [sampleItem],
        page: 1,
        pageSize: 20,
        totalCount: 1
    };

    beforeEach(async () => {
        api = {
            list: vi.fn().mockName("AutoresApi.list"),
            delete: vi.fn().mockName("AutoresApi.delete")
        } as MockedObject<AutoresApi>;
        api.list.mockReturnValue(of(samplePage));
        api.delete.mockReturnValue(of(void 0));

        confirm = {
            confirm: vi.fn().mockName("ConfirmationService.confirm")
        } as MockedObject<ConfirmationService>;
        toast = {
            success: vi.fn().mockName("ToastService.success")
        } as MockedObject<ToastService>;

        await TestBed.configureTestingModule({
            imports: [AutoresListPageComponent, RouterTestingModule, NoopAnimationsModule],
            providers: [
                { provide: AutoresApi, useValue: api },
                { provide: ConfirmationService, useValue: confirm },
                { provide: ToastService, useValue: toast }
            ]
        }).compileComponents();

        router = TestBed.inject(Router);
        vi.spyOn(router, 'navigate').mockResolvedValue(true);
    });

    it('should load authors on init and render rows', () => {
        const fixture = TestBed.createComponent(AutoresListPageComponent);
        fixture.detectChanges();

        expect(api.list).toHaveBeenCalledWith(1, 20);
        expect(fixture.nativeElement.textContent).toContain('Autor 1');
    });

    it('should navigate to new author when clicking the header button', () => {
        const fixture = TestBed.createComponent(AutoresListPageComponent);
        fixture.detectChanges();

        const buttons = fixture.debugElement.queryAll(By.css('p-button'));
        // The first button is the "Novo autor" header action.
        buttons[0].triggerEventHandler('onClick');

        expect(router.navigate).toHaveBeenCalledWith(['/autores/novo']);
    });

    it('should update paging signals on paginator change', () => {
        const fixture = TestBed.createComponent(AutoresListPageComponent);
        const component = fixture.componentInstance as AutoresListPageComponent & {
            page: () => number;
            pageSize: () => number;
        };

        component.onPageChange({ page: 2, rows: 50 });

        expect(component.page()).toBe(3);
        expect(component.pageSize()).toBe(50);
    });

    it('should show empty message when no authors are returned', () => {
        api.list.mockReturnValue(of({
            items: [],
            page: 1,
            pageSize: 20,
            totalCount: 0
        }));

        const fixture = TestBed.createComponent(AutoresListPageComponent);
        fixture.detectChanges();

        expect(fixture.nativeElement.textContent).toContain('Nenhum autor encontrado.');
    });

    it('should confirm deletion and reload the list on accept', () => {
        const fixture = TestBed.createComponent(AutoresListPageComponent);
        const component = fixture.componentInstance as AutoresListPageComponent;
        fixture.detectChanges();

        api.list.mockClear();

        const item: AutorDto = { codAu: 7, nome: 'Autor 7' };
        component.confirmDelete(item);

        expect(confirm.confirm).toHaveBeenCalled();
        const confirmConfig = vi.mocked(confirm.confirm).mock.lastCall?.[0];
        expect(confirmConfig).toBeDefined();

        // Execute the confirmation callback to simulate user acceptance.
        confirmConfig!.accept?.();

        expect(api.delete).toHaveBeenCalledWith(7);
        expect(toast.success).toHaveBeenCalledWith('Autor excluído');
        expect(api.list).toHaveBeenCalled();
    });
});
