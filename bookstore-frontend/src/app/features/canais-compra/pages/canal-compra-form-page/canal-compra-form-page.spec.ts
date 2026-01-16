import { vi, type MockedObject } from "vitest";
import { TestBed } from '@angular/core/testing';
import { NoopAnimationsModule } from '@angular/platform-browser/animations';
import { ActivatedRoute, convertToParamMap, Router } from '@angular/router';
import { RouterTestingModule } from '@angular/router/testing';
import { HttpErrorResponse } from '@angular/common/http';
import { of, throwError } from 'rxjs';
import { CanaisCompraApi } from '../../../../core/api/resources/canais-compra.api';
import { ToastService } from '../../../../core/ui/toast.service';
import { CanalCompraFormPageComponent } from './canal-compra-form-page';

describe('CanalCompraFormPageComponent', () => {
    let api: MockedObject<CanaisCompraApi>;
    let toast: MockedObject<ToastService>;
    let router: Router;
    let route: {
        snapshot: {
            paramMap: ReturnType<typeof convertToParamMap>;
        };
    };

    beforeEach(async () => {
        api = {
            get: vi.fn().mockName("CanaisCompraApi.get"),
            create: vi.fn().mockName("CanaisCompraApi.create"),
            update: vi.fn().mockName("CanaisCompraApi.update")
        } as MockedObject<CanaisCompraApi>;
        api.get.mockReturnValue(of({ codCanal: 1, nome: 'Loja' }));
        api.create.mockReturnValue(of({ codCanal: 2, nome: 'Novo' }));
        api.update.mockReturnValue(of({ codCanal: 1, nome: 'Atualizado' }));

        toast = {
            success: vi.fn().mockName("ToastService.success")
        } as MockedObject<ToastService>;

        route = { snapshot: { paramMap: convertToParamMap({}) } };

        await TestBed.configureTestingModule({
            imports: [CanalCompraFormPageComponent, RouterTestingModule, NoopAnimationsModule],
            providers: [
                { provide: CanaisCompraApi, useValue: api },
                { provide: ToastService, useValue: toast },
                { provide: ActivatedRoute, useValue: route }
            ]
        }).compileComponents();

        router = TestBed.inject(Router);
        vi.spyOn(router, 'navigate').mockResolvedValue(true);
    });

    it('should create a new canal and navigate on success', () => {
        const fixture = TestBed.createComponent(CanalCompraFormPageComponent);
        const component = fixture.componentInstance as CanalCompraFormPageComponent & {
            form: any;
        };
        fixture.detectChanges();

        component.form.controls.nome.setValue('E-commerce');
        component.submit();

        expect(api.create).toHaveBeenCalledWith({ nome: 'E-commerce' });
        expect(toast.success).toHaveBeenCalledWith('Canal criado');
        expect(router.navigate).toHaveBeenCalledWith(['/canais-compra']);
    });

    it('should load existing canal in edit mode and update on submit', () => {
        route.snapshot.paramMap = convertToParamMap({ codCanal: '1' });

        const fixture = TestBed.createComponent(CanalCompraFormPageComponent);
        const component = fixture.componentInstance as CanalCompraFormPageComponent & {
            form: any;
        };
        fixture.detectChanges();

        expect(api.get).toHaveBeenCalledWith(1);
        expect(component.form.controls.nome.value).toBe('Loja');

        component.form.controls.nome.setValue('Marketplace');
        component.submit();

        expect(api.update).toHaveBeenCalledWith(1, { nome: 'Marketplace' });
        expect(toast.success).toHaveBeenCalledWith('Canal atualizado');
        expect(router.navigate).toHaveBeenCalledWith(['/canais-compra']);
    });

    it('should apply API validation errors when service returns 400', () => {
        api.create.mockReturnValue(throwError(() => new HttpErrorResponse({
            status: 400,
            error: { extensions: { errors: { nome: ['Obrigatório'] } } }
        })));

        const fixture = TestBed.createComponent(CanalCompraFormPageComponent);
        const component = fixture.componentInstance as CanalCompraFormPageComponent & {
            form: any;
        };
        fixture.detectChanges();

        component.form.controls.nome.setValue('Teste');
        component.submit();

        expect(component.form.controls.nome.errors?.api).toEqual(['Obrigatório']);
    });
});
