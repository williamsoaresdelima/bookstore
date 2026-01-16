import { vi, type MockedObject } from "vitest";
import { TestBed } from '@angular/core/testing';
import { NoopAnimationsModule } from '@angular/platform-browser/animations';
import { ActivatedRoute, convertToParamMap, Router } from '@angular/router';
import { RouterTestingModule } from '@angular/router/testing';
import { HttpErrorResponse } from '@angular/common/http';
import { of, throwError } from 'rxjs';
import { AutoresApi } from '../../../../core/api/resources/autores.api';
import { AssuntosApi } from '../../../../core/api/resources/assuntos.api';
import { CanaisCompraApi } from '../../../../core/api/resources/canais-compra.api';
import { LivrosApi } from '../../../../core/api/resources/livros.api';
import type { AutorDto } from '../../../../core/models/autor.models';
import type { AssuntoDto } from '../../../../core/models/assunto.models';
import type { CanalCompraDto } from '../../../../core/models/canal-compra.models';
import type { LivroDto, UpsertLivroModel } from '../../../../core/models/livro.models';
import type { PagedResult } from '../../../../core/models/paged-result';
import { ToastService } from '../../../../core/ui/toast.service';
import { LivroFormPageComponent } from './livro-form-page';

describe('LivroFormPageComponent', () => {
    let autoresApi: MockedObject<AutoresApi>;
    let assuntosApi: MockedObject<AssuntosApi>;
    let canaisApi: MockedObject<CanaisCompraApi>;
    let livrosApi: MockedObject<LivrosApi>;
    let toast: MockedObject<ToastService>;
    let router: Router;
    let route: {
        snapshot: {
            paramMap: ReturnType<typeof convertToParamMap>;
        };
    };

    const autores: AutorDto[] = [{ codAu: 1, nome: 'Autor 1' }];
    const assuntos: AssuntoDto[] = [{ codAs: 2, descricao: 'Assunto 1' }];
    const canais: CanalCompraDto[] = [
        { codCanal: 10, nome: 'Loja' },
        { codCanal: 20, nome: 'Online' }
    ];

    const autoresPage: PagedResult<AutorDto> = {
        items: autores,
        page: 1,
        pageSize: 1000,
        totalCount: 1
    };
    const assuntosPage: PagedResult<AssuntoDto> = {
        items: assuntos,
        page: 1,
        pageSize: 1000,
        totalCount: 1
    };
    const canaisPage: PagedResult<CanalCompraDto> = {
        items: canais,
        page: 1,
        pageSize: 1000,
        totalCount: 2
    };

    beforeEach(async () => {
        autoresApi = {
            list: vi.fn().mockName("AutoresApi.list")
        } as MockedObject<AutoresApi>;
        assuntosApi = {
            list: vi.fn().mockName("AssuntosApi.list")
        } as MockedObject<AssuntosApi>;
        canaisApi = {
            list: vi.fn().mockName("CanaisCompraApi.list")
        } as MockedObject<CanaisCompraApi>;
        livrosApi = {
            get: vi.fn().mockName("LivrosApi.get"),
            create: vi.fn().mockName("LivrosApi.create"),
            update: vi.fn().mockName("LivrosApi.update")
        } as MockedObject<LivrosApi>;

        autoresApi.list.mockReturnValue(of(autoresPage));
        assuntosApi.list.mockReturnValue(of(assuntosPage));
        canaisApi.list.mockReturnValue(of(canaisPage));
        livrosApi.create.mockReturnValue(of({} as LivroDto));
        livrosApi.update.mockReturnValue(of({} as LivroDto));

        toast = {
            success: vi.fn().mockName("ToastService.success")
        } as MockedObject<ToastService>;

        route = { snapshot: { paramMap: convertToParamMap({}) } };

        await TestBed.configureTestingModule({
            imports: [LivroFormPageComponent, RouterTestingModule, NoopAnimationsModule],
            providers: [
                { provide: AutoresApi, useValue: autoresApi },
                { provide: AssuntosApi, useValue: assuntosApi },
                { provide: CanaisCompraApi, useValue: canaisApi },
                { provide: LivrosApi, useValue: livrosApi },
                { provide: ToastService, useValue: toast },
                { provide: ActivatedRoute, useValue: route }
            ]
        }).compileComponents();

        router = TestBed.inject(Router);
        vi.spyOn(router, 'navigate').mockResolvedValue(true);
    });

    it('should load lookup data and build price controls', () => {
        const fixture = TestBed.createComponent(LivroFormPageComponent);
        const component = fixture.componentInstance as LivroFormPageComponent & {
            form: any;
            loading: any;
        };
        fixture.detectChanges();

        expect(autoresApi.list).toHaveBeenCalledWith(1, 1000);
        expect(assuntosApi.list).toHaveBeenCalledWith(1, 1000);
        expect(canaisApi.list).toHaveBeenCalledWith(1, 1000);
        expect(component.form.controls.precos.length).toBe(2);
        expect(component.loading()).toBe(false);
    });

    it('should require at least one autor and assunto before submitting', () => {
        const fixture = TestBed.createComponent(LivroFormPageComponent);
        const component = fixture.componentInstance as LivroFormPageComponent & {
            form: any;
        };
        fixture.detectChanges();

        component.form.controls.titulo.setValue('Livro');
        component.form.controls.editora.setValue('Editora');
        component.form.controls.edicao.setValue(1);
        component.form.controls.anoPublicacao.setValue('2024');
        component.form.controls.autorIds.setValue([]);
        component.form.controls.assuntoIds.setValue([]);

        component.submit();

        expect(component.form.controls.autorIds.errors?.required).toBe(true);
        expect(component.form.controls.assuntoIds.errors?.required).toBe(true);
        expect(livrosApi.create).not.toHaveBeenCalled();
    });

    it('should create a new livro and navigate on success', () => {
        const fixture = TestBed.createComponent(LivroFormPageComponent);
        const component = fixture.componentInstance as LivroFormPageComponent & {
            form: any;
        };
        fixture.detectChanges();

        component.form.controls.titulo.setValue('Livro');
        component.form.controls.editora.setValue('Editora');
        component.form.controls.edicao.setValue(1);
        component.form.controls.anoPublicacao.setValue('2024');
        component.form.controls.autorIds.setValue([1]);
        component.form.controls.assuntoIds.setValue([2]);
        component.form.controls.precos.controls[0].controls.preco.setValue(10);
        component.form.controls.precos.controls[1].controls.preco.setValue(20);

        component.submit();

        const payload: UpsertLivroModel = {
            titulo: 'Livro',
            editora: 'Editora',
            edicao: 1,
            anoPublicacao: '2024',
            autorIds: [1],
            assuntoIds: [2],
            precos: [
                { canalCodCanal: 10, preco: 10 },
                { canalCodCanal: 20, preco: 20 }
            ]
        };

        expect(livrosApi.create).toHaveBeenCalledWith(payload);
        expect(toast.success).toHaveBeenCalledWith('Livro criado');
        expect(router.navigate).toHaveBeenCalledWith(['/livros']);
    });

    it('should load livro in edit mode and update on submit', () => {
        route.snapshot.paramMap = convertToParamMap({ codL: '9' });

        const livro: LivroDto = {
            codL: 9,
            titulo: 'Livro 9',
            editora: 'Editora',
            edicao: 2,
            anoPublicacao: '2022',
            autores: [{ codAu: 1, nome: 'Autor 1' }],
            assuntos: [{ codAs: 2, descricao: 'Assunto 1' }],
            precos: [
                { codCanal: 10, canalNome: 'Loja', preco: 30 },
                { codCanal: 20, canalNome: 'Online', preco: 40 }
            ]
        };
        livrosApi.get.mockReturnValue(of(livro));

        const fixture = TestBed.createComponent(LivroFormPageComponent);
        const component = fixture.componentInstance as LivroFormPageComponent & {
            form: any;
            loading: any;
        };
        fixture.detectChanges();

        expect(livrosApi.get).toHaveBeenCalledWith(9);
        expect(component.form.controls.titulo.value).toBe('Livro 9');
        expect(component.form.controls.autorIds.value).toEqual([1]);
        expect(component.form.controls.assuntoIds.value).toEqual([2]);
        expect(component.form.controls.precos.controls[0].controls.preco.value).toBe(30);
        expect(component.loading()).toBe(false);

        component.form.controls.titulo.setValue('Atualizado');
        component.submit();

        expect(livrosApi.update).toHaveBeenCalled();
        expect(toast.success).toHaveBeenCalledWith('Livro atualizado');
        expect(router.navigate).toHaveBeenCalledWith(['/livros']);
    });

    it('should apply API validation errors when service returns 400', () => {
        livrosApi.create.mockReturnValue(throwError(() => new HttpErrorResponse({
            status: 400,
            error: { extensions: { errors: { titulo: ['Obrigatório'] } } }
        })));

        const fixture = TestBed.createComponent(LivroFormPageComponent);
        const component = fixture.componentInstance as LivroFormPageComponent & {
            form: any;
        };
        fixture.detectChanges();

        component.form.controls.titulo.setValue('Livro');
        component.form.controls.editora.setValue('Editora');
        component.form.controls.edicao.setValue(1);
        component.form.controls.anoPublicacao.setValue('2024');
        component.form.controls.autorIds.setValue([1]);
        component.form.controls.assuntoIds.setValue([2]);

        component.submit();

        expect(component.form.controls.titulo.errors?.api).toEqual(['Obrigatório']);
    });
});
