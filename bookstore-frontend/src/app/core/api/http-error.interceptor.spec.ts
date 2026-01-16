import { vi, type MockedObject } from "vitest";
import { TestBed } from '@angular/core/testing';
import { HttpErrorResponse, HttpRequest, type HttpHandlerFn } from '@angular/common/http';
import { throwError } from 'rxjs';
import { httpErrorInterceptor } from './http-error.interceptor';
import { ToastService } from '../ui/toast.service';

describe('httpErrorInterceptor', () => {
    let toast: MockedObject<ToastService>;

    beforeEach(() => {
        toast = {
            error: vi.fn().mockName("ToastService.error")
        } as MockedObject<ToastService>;

        TestBed.configureTestingModule({
            providers: [{ provide: ToastService, useValue: toast }]
        });
    });

    function runInterceptor(error: unknown) {
        const req = new HttpRequest('GET', '/test');
        const next: HttpHandlerFn = () => throwError(() => error);
        let caught: unknown;

        TestBed.runInInjectionContext(() => httpErrorInterceptor(req, next)).subscribe({
            error: (err) => (caught = err)
        });

        return caught;
    }

    it('should show a generic message for non-http errors', () => {
        const err = new Error('boom');
        const caught = runInterceptor(err);

        expect(caught).toBe(err);
        expect(toast.error).toHaveBeenCalledWith('Erro inesperado');
    });

    it('should show connection error when status is 0', () => {
        const err = new HttpErrorResponse({ status: 0, statusText: 'Unknown Error' });
        runInterceptor(err);

        expect(toast.error).toHaveBeenCalledWith('Falha de conexão', 'Verifique se a API está rodando.');
    });

    it('should not show toast for validation errors', () => {
        toast.error.mockClear();
        const err = new HttpErrorResponse({
            status: 400,
            statusText: 'Bad Request',
            error: { extensions: { errors: { nome: ['Obrigatório'] } } }
        });

        runInterceptor(err);
        expect(toast.error).not.toHaveBeenCalled();
    });

    it('should display problem details when available', () => {
        toast.error.mockClear();
        const err = new HttpErrorResponse({
            status: 500,
            statusText: 'Server Error',
            error: { title: 'Falha', detail: 'Detalhe' }
        });

        runInterceptor(err);
        expect(toast.error).toHaveBeenCalledWith('Falha', 'Detalhe');
    });
});
