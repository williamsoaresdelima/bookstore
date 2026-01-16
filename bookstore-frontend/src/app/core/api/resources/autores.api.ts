import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { API_BASE_URL } from '../api-base-url';
import type { PagedResult } from '../../models/paged-result';
import type { AutorDto, CreateAutorModel, UpdateAutorModel } from '../../models/autor.models';

@Injectable({ providedIn: 'root' })
export class AutoresApi {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = inject(API_BASE_URL);

  list(page: number, pageSize: number) {
    const params = new HttpParams().set('page', page).set('pageSize', pageSize);
    return this.http.get<PagedResult<AutorDto>>(`${this.baseUrl}/autores`, { params });
  }

  get(codAu: number) {
    return this.http.get<AutorDto>(`${this.baseUrl}/autores/${codAu}`);
  }

  create(model: CreateAutorModel) {
    return this.http.post<AutorDto>(`${this.baseUrl}/autores`, model);
  }

  update(codAu: number, model: UpdateAutorModel) {
    return this.http.put<AutorDto>(`${this.baseUrl}/autores/${codAu}`, model);
  }

  delete(codAu: number) {
    return this.http.delete<void>(`${this.baseUrl}/autores/${codAu}`);
  }
}
