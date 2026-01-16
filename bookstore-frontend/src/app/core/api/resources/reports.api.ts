import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { API_BASE_URL } from '../api-base-url';
import type { BookReportAuthorDto } from '../../models/report.models';

@Injectable({ providedIn: 'root' })
export class ReportsApi {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = inject(API_BASE_URL);

  booksByAuthor(autorId?: number | null) {
    let params = new HttpParams();
    if (autorId != null) params = params.set('autorId', autorId);
    return this.http.get<BookReportAuthorDto[]>(`${this.baseUrl}/reports/books-by-author`, { params });
  }
}
