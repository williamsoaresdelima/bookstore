import { vi, type MockedObject } from "vitest";
import { TestBed } from '@angular/core/testing';
import { NoopAnimationsModule } from '@angular/platform-browser/animations';
import { ActivatedRoute, convertToParamMap, Router } from '@angular/router';
import { RouterTestingModule } from '@angular/router/testing';
import { HttpErrorResponse } from '@angular/common/http';
import { of, throwError } from 'rxjs';
import { AutoresApi } from '../../../../core/api/resources/autores.api';
import { ToastService } from '../../../../core/ui/toast.service';
import { AutorFormPageComponent } from './autor-form-page';

describe('AutorFormPageComponent', () => {
    let api: MockedObject<AutoresApi>;
    let toast: MockedObject<ToastService>;
    let router: Router;
    let route: {
        snapshot: {
            paramMap: ReturnType<typeof convertToParamMap>;
        };
    };

    beforeEach(async () => {
        api = {
            get: vi.fn().mockName("AutoresApi.get"),
            create: vi.fn().mockName("AutoresApi.create"),
            update: vi.fn().mockName("AutoresApi.update")
        } as MockedObject<AutoresApi>;
        api.get.mockReturnValue(of({ codAu: 1, nome: 'Autor' }));
        api.create.mockReturnValue(of({ codAu: 2, nome: 'Novo' }));
        api.update.mockReturnValue(of({ codAu: 1, nome: 'Atualizado' }));

        toast = {
            success: vi.fn().mockName("ToastService.success")
        } as MockedObject<ToastService>;

        route = { snapshot: { paramMap: convertToParamMap({}) } };

        await TestBed.configureTestingModule({
            imports: [AutorFormPageComponent, RouterTestingModule, NoopAnimationsModule],
            providers: [
                { provide: AutoresApi, useValue: api },
                { provide: ToastService, useValue: toast },
                { provide: ActivatedRoute, useValue: route }
            ]
        }).compileComponents();

        router = TestBed.inject(Router);
        vi.spyOn(router, 'navigate').mockResolvedValue(true);
    });

    it('should create a new autor and navigate on success', () => {
        const fixture = TestBed.createComponent(AutorFormPageComponent);
        const component = fixture.componentInstance as AutorFormPageComponent & {
            form: any;
        };
        fixture.detectChanges();

        component.form.controls.nome.setValue('Novo Autor');
        component.submit();

        expect(api.create).toHaveBeenCalledWith({ nome: 'Novo Autor' });
        expect(toast.success).toHaveBeenCalledWith('Autor criado');
        expect(router.navigate).toHaveBeenCalledWith(['/autores']);
    });

    it('should load existing autor in edit mode and update on submit', () => {
        route.snapshot.paramMap = convertToParamMap({ codAu: '1' });

        const fixture = TestBed.createComponent(AutorFormPageComponent);
        const component = fixture.componentInstance as AutorFormPageComponent & {
            form: any;
        };
        fixture.detectChanges();

        expect(api.get).toHaveBeenCalledWith(1);
        expect(component.form.controls.nome.value).toBe('Autor');

        component.form.controls.nome.setValue('Atualizado');
        component.submit();

        expect(api.update).toHaveBeenCalledWith(1, { nome: 'Atualizado' });
        expect(toast.success).toHaveBeenCalledWith('Autor atualizado');
        expect(router.navigate).toHaveBeenCalledWith(['/autores']);
    });

    it('should apply API validation errors when service returns 400', () => {
        api.create.mockReturnValue(throwError(() => new HttpErrorResponse({
            status: 400,
            error: { extensions: { errors: { nome: ['Obrigatório'] } } }
        })));

        const fixture = TestBed.createComponent(AutorFormPageComponent);
        const component = fixture.componentInstance as AutorFormPageComponent & {
            form: any;
        };
        fixture.detectChanges();

        component.form.controls.nome.setValue('Teste');
        component.submit();

        expect(component.form.controls.nome.errors?.api).toEqual(['Obrigatório']);
    });
});
