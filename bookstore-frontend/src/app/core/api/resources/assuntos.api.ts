import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { API_BASE_URL } from '../api-base-url';
import type { PagedResult } from '../../models/paged-result';
import type { AssuntoDto, CreateAssuntoModel, UpdateAssuntoModel } from '../../models/assunto.models';

@Injectable({ providedIn: 'root' })
export class AssuntosApi {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = inject(API_BASE_URL);

  list(page: number, pageSize: number) {
    const params = new HttpParams().set('page', page).set('pageSize', pageSize);
    return this.http.get<PagedResult<AssuntoDto>>(`${this.baseUrl}/assuntos`, { params });
  }

  get(codAs: number) {
    return this.http.get<AssuntoDto>(`${this.baseUrl}/assuntos/${codAs}`);
  }

  create(model: CreateAssuntoModel) {
    return this.http.post<AssuntoDto>(`${this.baseUrl}/assuntos`, model);
  }

  update(codAs: number, model: UpdateAssuntoModel) {
    return this.http.put<AssuntoDto>(`${this.baseUrl}/assuntos/${codAs}`, model);
  }

  delete(codAs: number) {
    return this.http.delete<void>(`${this.baseUrl}/assuntos/${codAs}`);
  }
}
