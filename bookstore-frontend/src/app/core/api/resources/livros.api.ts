import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { API_BASE_URL } from '../api-base-url';
import type { PagedResult } from '../../models/paged-result';
import type { LivroDto, LivroListItemDto, UpsertLivroModel } from '../../models/livro.models';

@Injectable({ providedIn: 'root' })
export class LivrosApi {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = inject(API_BASE_URL);

  list(page: number, pageSize: number) {
    const params = new HttpParams().set('page', page).set('pageSize', pageSize);
    return this.http.get<PagedResult<LivroListItemDto>>(`${this.baseUrl}/livros`, { params });
  }

  get(codL: number) {
    return this.http.get<LivroDto>(`${this.baseUrl}/livros/${codL}`);
  }

  create(model: UpsertLivroModel) {
    return this.http.post<LivroDto>(`${this.baseUrl}/livros`, model);
  }

  update(codL: number, model: UpsertLivroModel) {
    return this.http.put<LivroDto>(`${this.baseUrl}/livros/${codL}`, model);
  }

  delete(codL: number) {
    return this.http.delete<void>(`${this.baseUrl}/livros/${codL}`);
  }
}
