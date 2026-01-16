import { vi, type MockedObject } from "vitest";
import { TestBed } from '@angular/core/testing';
import { NoopAnimationsModule } from '@angular/platform-browser/animations';
import { ActivatedRoute, convertToParamMap, Router } from '@angular/router';
import { RouterTestingModule } from '@angular/router/testing';
import { HttpErrorResponse } from '@angular/common/http';
import { of, throwError } from 'rxjs';
import { AssuntosApi } from '../../../../core/api/resources/assuntos.api';
import { ToastService } from '../../../../core/ui/toast.service';
import { AssuntoFormPageComponent } from './assunto-form-page';

describe('AssuntoFormPageComponent', () => {
    let api: MockedObject<AssuntosApi>;
    let toast: MockedObject<ToastService>;
    let router: Router;
    let route: {
        snapshot: {
            paramMap: ReturnType<typeof convertToParamMap>;
        };
    };

    beforeEach(async () => {
        api = {
            get: vi.fn().mockName("AssuntosApi.get"),
            create: vi.fn().mockName("AssuntosApi.create"),
            update: vi.fn().mockName("AssuntosApi.update")
        } as MockedObject<AssuntosApi>;
        api.get.mockReturnValue(of({ codAs: 1, descricao: 'Romance' }));
        api.create.mockReturnValue(of({ codAs: 2, descricao: 'Novo' }));
        api.update.mockReturnValue(of({ codAs: 1, descricao: 'Atualizado' }));

        toast = {
            success: vi.fn().mockName("ToastService.success")
        } as MockedObject<ToastService>;

        route = { snapshot: { paramMap: convertToParamMap({}) } };

        await TestBed.configureTestingModule({
            imports: [AssuntoFormPageComponent, RouterTestingModule, NoopAnimationsModule],
            providers: [
                { provide: AssuntosApi, useValue: api },
                { provide: ToastService, useValue: toast },
                { provide: ActivatedRoute, useValue: route }
            ]
        }).compileComponents();

        router = TestBed.inject(Router);
        vi.spyOn(router, 'navigate').mockResolvedValue(true);
    });

    it('should create a new assunto and navigate on success', () => {
        const fixture = TestBed.createComponent(AssuntoFormPageComponent);
        const component = fixture.componentInstance as AssuntoFormPageComponent & {
            form: any;
        };
        fixture.detectChanges();

        component.form.controls.descricao.setValue('Aventura');
        component.submit();

        expect(api.create).toHaveBeenCalledWith({ descricao: 'Aventura' });
        expect(toast.success).toHaveBeenCalledWith('Assunto criado');
        expect(router.navigate).toHaveBeenCalledWith(['/assuntos']);
    });

    it('should load existing assunto in edit mode and update on submit', () => {
        route.snapshot.paramMap = convertToParamMap({ codAs: '1' });

        const fixture = TestBed.createComponent(AssuntoFormPageComponent);
        const component = fixture.componentInstance as AssuntoFormPageComponent & {
            form: any;
        };
        fixture.detectChanges();

        expect(api.get).toHaveBeenCalledWith(1);
        expect(component.form.controls.descricao.value).toBe('Romance');

        component.form.controls.descricao.setValue('Suspense');
        component.submit();

        expect(api.update).toHaveBeenCalledWith(1, { descricao: 'Suspense' });
        expect(toast.success).toHaveBeenCalledWith('Assunto atualizado');
        expect(router.navigate).toHaveBeenCalledWith(['/assuntos']);
    });

    it('should apply API validation errors when service returns 400', () => {
        api.create.mockReturnValue(throwError(() => new HttpErrorResponse({
            status: 400,
            error: { extensions: { errors: { descricao: ['Obrigatório'] } } }
        })));

        const fixture = TestBed.createComponent(AssuntoFormPageComponent);
        const component = fixture.componentInstance as AssuntoFormPageComponent & {
            form: any;
        };
        fixture.detectChanges();

        component.form.controls.descricao.setValue('Teste');
        component.submit();

        expect(component.form.controls.descricao.errors?.api).toEqual(['Obrigatório']);
    });
});
