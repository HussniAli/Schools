import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams, HttpErrorResponse } from '@angular/common/http';
import { catchError, throwError } from 'rxjs';
import { API_CONFIG } from '../config/api.config';
import {
  AcademicYearDetailsDto,
  AcademicYearListItemDto,
  AddEditAcademicYearCommand,
  GetYearsQuery,
  PagedResult,
  ValidationProblemDetails
} from '../models/academic-year.models';

@Injectable({
  providedIn: 'root'
})
export class AcademicYearService {
  private http = inject(HttpClient);

  // Configure API base via API_CONFIG; wire to environment.apiBaseUrl if preferred
  private readonly baseUrl = `${API_CONFIG.baseUrl}/academic-years`;

  getYears(query: GetYearsQuery) {
    const params = this.buildYearsParams(query);

    return this.http
      .get<PagedResult<AcademicYearListItemDto>>(`${this.baseUrl}/years`, { params })
      .pipe(catchError((error) => this.handleValidationError(error)));
  }

  getById(id: number) {
    return this.http
      .get<AcademicYearDetailsDto>(`${this.baseUrl}/${id}`)
      .pipe(catchError((error) => this.handleValidationError(error)));
  }

  addEdit(payload: AddEditAcademicYearCommand) {
    return this.http
      .post<{ id: number }>(`${this.baseUrl}/add-edit`, payload)
      .pipe(catchError((error) => this.handleValidationError(error)));
  }

  getLookup(searchTerm = '', max = 50) {
    const params = new HttpParams({
      fromObject: {
        searchTerm,
        max: String(max)
      }
    });

    return this.http.get<Array<{ id: number; name: string }>>(`${this.baseUrl}/lookup`, {
      params
    });
  }

  private buildYearsParams(query: GetYearsQuery): HttpParams {
    let params = new HttpParams()
      .set('page', String(query.page ?? 1))
      .set('pageSize', String(query.pageSize ?? 10))
      .set('sortBy', query.sortBy ?? 'StartDate')
      .set('sortDir', query.sortDir ?? 'desc');

    if (query.searchTerm) {
      params = params.set('searchTerm', query.searchTerm);
    }
    if (query.isCurrentYear !== undefined) {
      params = params.set('isCurrentYear', String(query.isCurrentYear));
    }

    return params;
  }

  private handleValidationError(error: unknown) {
    if (error instanceof HttpErrorResponse && error.status === 400) {
      const problem = (error.error ?? {}) as ValidationProblemDetails;
      return throwError(() => problem);
    }
    return throwError(() => error);
  }
}
