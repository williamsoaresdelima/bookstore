import { vi, type MockedObject } from "vitest";
import { TestBed } from '@angular/core/testing';
import { By } from '@angular/platform-browser';
import { NoopAnimationsModule } from '@angular/platform-browser/animations';
import { Router } from '@angular/router';
import { RouterTestingModule } from '@angular/router/testing';
import { ConfirmationService } from 'primeng/api';
import { of } from 'rxjs';
import { CanaisCompraApi } from '../../../../core/api/resources/canais-compra.api';
import type { CanalCompraDto } from '../../../../core/models/canal-compra.models';
import type { PagedResult } from '../../../../core/models/paged-result';
import { ToastService } from '../../../../core/ui/toast.service';
import { CanaisCompraListPageComponent } from './canais-compra-list-page';

describe('CanaisCompraListPageComponent', () => {
    let api: MockedObject<CanaisCompraApi>;
    let confirm: MockedObject<ConfirmationService>;
    let toast: MockedObject<ToastService>;
    let router: Router;

    const sampleItem: CanalCompraDto = { codCanal: 1, nome: 'Loja' };
    const samplePage: PagedResult<CanalCompraDto> = {
        items: [sampleItem],
        page: 1,
        pageSize: 20,
        totalCount: 1
    };

    beforeEach(async () => {
        api = {
            list: vi.fn().mockName("CanaisCompraApi.list"),
            delete: vi.fn().mockName("CanaisCompraApi.delete")
        } as MockedObject<CanaisCompraApi>;
        api.list.mockReturnValue(of(samplePage));
        api.delete.mockReturnValue(of(void 0));

        confirm = {
            confirm: vi.fn().mockName("ConfirmationService.confirm")
        } as MockedObject<ConfirmationService>;
        toast = {
            success: vi.fn().mockName("ToastService.success")
        } as MockedObject<ToastService>;

        await TestBed.configureTestingModule({
            imports: [CanaisCompraListPageComponent, RouterTestingModule, NoopAnimationsModule],
            providers: [
                { provide: CanaisCompraApi, useValue: api },
                { provide: ConfirmationService, useValue: confirm },
                { provide: ToastService, useValue: toast }
            ]
        }).compileComponents();

        router = TestBed.inject(Router);
        vi.spyOn(router, 'navigate').mockResolvedValue(true);
    });

    it('should load canais on init and render rows', () => {
        const fixture = TestBed.createComponent(CanaisCompraListPageComponent);
        fixture.detectChanges();

        expect(api.list).toHaveBeenCalledWith(1, 20);
        expect(fixture.nativeElement.textContent).toContain('Loja');
    });

    it('should navigate to new canal when clicking the header button', () => {
        const fixture = TestBed.createComponent(CanaisCompraListPageComponent);
        fixture.detectChanges();

        const buttons = fixture.debugElement.queryAll(By.css('p-button'));
        buttons[0].triggerEventHandler('onClick');

        expect(router.navigate).toHaveBeenCalledWith(['/canais-compra/novo']);
    });

    it('should update paging signals on paginator change', () => {
        const fixture = TestBed.createComponent(CanaisCompraListPageComponent);
        const component = fixture.componentInstance as CanaisCompraListPageComponent & {
            page: () => number;
            pageSize: () => number;
        };

        component.onPageChange({ page: 0, rows: 10 });

        expect(component.page()).toBe(1);
        expect(component.pageSize()).toBe(10);
    });

    it('should show empty message when no canais are returned', () => {
        api.list.mockReturnValue(of({
            items: [],
            page: 1,
            pageSize: 20,
            totalCount: 0
        }));

        const fixture = TestBed.createComponent(CanaisCompraListPageComponent);
        fixture.detectChanges();

        expect(fixture.nativeElement.textContent).toContain('Nenhum canal encontrado.');
    });

    it('should confirm deletion and reload the list on accept', () => {
        const fixture = TestBed.createComponent(CanaisCompraListPageComponent);
        const component = fixture.componentInstance as CanaisCompraListPageComponent;
        fixture.detectChanges();

        api.list.mockClear();

        const item: CanalCompraDto = { codCanal: 7, nome: 'Marketplace' };
        component.confirmDelete(item);

        expect(confirm.confirm).toHaveBeenCalled();
        const confirmConfig = vi.mocked(confirm.confirm).mock.lastCall?.[0];
        expect(confirmConfig).toBeDefined();
        confirmConfig!.accept?.();

        expect(api.delete).toHaveBeenCalledWith(7);
        expect(toast.success).toHaveBeenCalledWith('Canal excluído');
        expect(api.list).toHaveBeenCalled();
    });
});
