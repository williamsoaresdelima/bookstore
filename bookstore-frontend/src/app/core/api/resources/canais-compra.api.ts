import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { API_BASE_URL } from '../api-base-url';
import type { PagedResult } from '../../models/paged-result';
import type {
  CanalCompraDto,
  CreateCanalCompraModel,
  UpdateCanalCompraModel
} from '../../models/canal-compra.models';

@Injectable({ providedIn: 'root' })
export class CanaisCompraApi {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = inject(API_BASE_URL);

  list(page: number, pageSize: number) {
    const params = new HttpParams().set('page', page).set('pageSize', pageSize);
    return this.http.get<PagedResult<CanalCompraDto>>(`${this.baseUrl}/canais-compra`, { params });
  }

  get(codCanal: number) {
    return this.http.get<CanalCompraDto>(`${this.baseUrl}/canais-compra/${codCanal}`);
  }

  create(model: CreateCanalCompraModel) {
    return this.http.post<CanalCompraDto>(`${this.baseUrl}/canais-compra`, model);
  }

  update(codCanal: number, model: UpdateCanalCompraModel) {
    return this.http.put<CanalCompraDto>(`${this.baseUrl}/canais-compra/${codCanal}`, model);
  }

  delete(codCanal: number) {
    return this.http.delete<void>(`${this.baseUrl}/canais-compra/${codCanal}`);
  }
}
