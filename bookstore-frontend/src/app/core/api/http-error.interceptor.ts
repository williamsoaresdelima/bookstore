import { inject } from '@angular/core';
import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { catchError, throwError } from 'rxjs';
import { ToastService } from '../ui/toast.service';
import { ApiProblemDetails, getProblemValidationErrors } from './api-problem-details';

function asProblemDetails(error: unknown): ApiProblemDetails | null {
  if (!error || typeof error !== 'object') return null;
  return error as ApiProblemDetails;
}

export const httpErrorInterceptor: HttpInterceptorFn = (req, next) => {
  const toast = inject(ToastService);

  return next(req).pipe(
    catchError((err: unknown) => {
      if (!(err instanceof HttpErrorResponse)) {
        toast.error('Erro inesperado');
        return throwError(() => err);
      }

      const problem = asProblemDetails(err.error);
      const validationErrors = getProblemValidationErrors(problem);

      if (err.status === 0) {
        toast.error('Falha de conexão', 'Verifique se a API está rodando.');
        return throwError(() => err);
      }

      if (err.status === 400 && validationErrors) {
        // Validation errors are rendered per-field by forms.
        return throwError(() => err);
      }

      const title = problem?.title ?? 'Erro na requisição';
      const detail = problem?.detail ?? `HTTP ${err.status}`;
      toast.error(title, detail);
      return throwError(() => err);
    })
  );
};
