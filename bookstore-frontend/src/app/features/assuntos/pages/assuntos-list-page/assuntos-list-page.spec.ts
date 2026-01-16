import { vi, type MockedObject } from "vitest";
import { TestBed } from '@angular/core/testing';
import { By } from '@angular/platform-browser';
import { NoopAnimationsModule } from '@angular/platform-browser/animations';
import { Router } from '@angular/router';
import { RouterTestingModule } from '@angular/router/testing';
import { ConfirmationService } from 'primeng/api';
import { of } from 'rxjs';
import { AssuntosApi } from '../../../../core/api/resources/assuntos.api';
import type { AssuntoDto } from '../../../../core/models/assunto.models';
import type { PagedResult } from '../../../../core/models/paged-result';
import { ToastService } from '../../../../core/ui/toast.service';
import { AssuntosListPageComponent } from './assuntos-list-page';

describe('AssuntosListPageComponent', () => {
    let api: MockedObject<AssuntosApi>;
    let confirm: MockedObject<ConfirmationService>;
    let toast: MockedObject<ToastService>;
    let router: Router;

    const sampleItem: AssuntoDto = { codAs: 1, descricao: 'Romance' };
    const samplePage: PagedResult<AssuntoDto> = {
        items: [sampleItem],
        page: 1,
        pageSize: 20,
        totalCount: 1
    };

    beforeEach(async () => {
        api = {
            list: vi.fn().mockName("AssuntosApi.list"),
            delete: vi.fn().mockName("AssuntosApi.delete")
        } as MockedObject<AssuntosApi>;
        api.list.mockReturnValue(of(samplePage));
        api.delete.mockReturnValue(of(void 0));

        confirm = {
            confirm: vi.fn().mockName("ConfirmationService.confirm")
        } as MockedObject<ConfirmationService>;
        toast = {
            success: vi.fn().mockName("ToastService.success")
        } as MockedObject<ToastService>;

        await TestBed.configureTestingModule({
            imports: [AssuntosListPageComponent, RouterTestingModule, NoopAnimationsModule],
            providers: [
                { provide: AssuntosApi, useValue: api },
                { provide: ConfirmationService, useValue: confirm },
                { provide: ToastService, useValue: toast }
            ]
        }).compileComponents();

        router = TestBed.inject(Router);
        vi.spyOn(router, 'navigate').mockResolvedValue(true);
    });

    it('should load assuntos on init and render rows', () => {
        const fixture = TestBed.createComponent(AssuntosListPageComponent);
        fixture.detectChanges();

        expect(api.list).toHaveBeenCalledWith(1, 20);
        expect(fixture.nativeElement.textContent).toContain('Romance');
    });

    it('should navigate to new assunto when clicking the header button', () => {
        const fixture = TestBed.createComponent(AssuntosListPageComponent);
        fixture.detectChanges();

        const buttons = fixture.debugElement.queryAll(By.css('p-button'));
        buttons[0].triggerEventHandler('onClick');

        expect(router.navigate).toHaveBeenCalledWith(['/assuntos/novo']);
    });

    it('should update paging signals on paginator change', () => {
        const fixture = TestBed.createComponent(AssuntosListPageComponent);
        const component = fixture.componentInstance as AssuntosListPageComponent & {
            page: () => number;
            pageSize: () => number;
        };

        component.onPageChange({ page: 1, rows: 50 });

        expect(component.page()).toBe(2);
        expect(component.pageSize()).toBe(50);
    });

    it('should show empty message when no assuntos are returned', () => {
        api.list.mockReturnValue(of({
            items: [],
            page: 1,
            pageSize: 20,
            totalCount: 0
        }));

        const fixture = TestBed.createComponent(AssuntosListPageComponent);
        fixture.detectChanges();

        expect(fixture.nativeElement.textContent).toContain('Nenhum assunto encontrado.');
    });

    it('should confirm deletion and reload the list on accept', () => {
        const fixture = TestBed.createComponent(AssuntosListPageComponent);
        const component = fixture.componentInstance as AssuntosListPageComponent;
        fixture.detectChanges();

        api.list.mockClear();

        const item: AssuntoDto = { codAs: 7, descricao: 'História' };
        component.confirmDelete(item);

        expect(confirm.confirm).toHaveBeenCalled();
        const confirmConfig = vi.mocked(confirm.confirm).mock.lastCall?.[0];
        expect(confirmConfig).toBeDefined();
        confirmConfig!.accept?.();

        expect(api.delete).toHaveBeenCalledWith(7);
        expect(toast.success).toHaveBeenCalledWith('Assunto excluído');
        expect(api.list).toHaveBeenCalled();
    });
});
