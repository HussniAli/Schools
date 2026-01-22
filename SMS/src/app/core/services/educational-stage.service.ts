import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, map } from 'rxjs/operators';
import { API_CONFIG } from '../config/api.config';
import {
  AcademicYearLookup,
  EducationalStageListDto,
  EducationalStageDetailsDto,
  EducationalStageUpsertDto,
  EducationalStageListQuery,
  EducationalStageLookupDto,
  PagedResult
} from '../models/educational-stage.models';
import { ApiResponse } from '../models/api-response.model';

@Injectable({
  providedIn: 'root'
})
export class EducationalStageService {
  private http = inject(HttpClient);
  private readonly baseUrl = `${API_CONFIG.baseUrl}/v1.0/educational-stages`;

  getAcademicYearLookup(): Observable<AcademicYearLookup[]> {
    return this.http.get<AcademicYearLookup[]>(`${this.baseUrl}/lookup/academic-years`).pipe(
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Get educational stages lookup (for dropdowns)
   */
  getLookup(): Observable<EducationalStageLookupDto[]> {
    return this.http.get<ApiResponse<EducationalStageLookupDto[]>>(`${this.baseUrl}/lookup`).pipe(
      map(response => response.data || []),
      catchError((error) => this.handleError(error))
    );
  }

  getPaged(query: EducationalStageListQuery): Observable<PagedResult<EducationalStageListDto>> {
    const params = this.buildQueryParams(query);
    return this.http.get<PagedResult<EducationalStageListDto>>(`${this.baseUrl}/paged`, { params }).pipe(
      catchError((error) => this.handleError(error))
    );
  }

  getById(id: number): Observable<EducationalStageDetailsDto> {
    return this.http.get<EducationalStageDetailsDto>(`${this.baseUrl}/${id}`).pipe(
      catchError((error) => this.handleError(error))
    );
  }

  create(dto: EducationalStageUpsertDto): Observable<{ id: number }> {
    return this.http.post<{ id: number }>(`${this.baseUrl}/create`, dto).pipe(
      catchError((error) => this.handleError(error))
    );
  }

  update(id: number, dto: EducationalStageUpsertDto): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, dto).pipe(
      catchError((error) => this.handleError(error))
    );
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`).pipe(
      catchError((error) => this.handleError(error))
    );
  }

  generateTimetable(id: number): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/${id}/generate-timetable`, {}).pipe(
      catchError((error) => this.handleError(error))
    );
  }

  exportPdf(id: number): Observable<Blob> {
    return this.http.get(`${this.baseUrl}/${id}/export/pdf`, {
      responseType: 'blob'
    }).pipe(
      catchError((error) => this.handleError(error))
    );
  }

  exportExcel(id: number): Observable<Blob> {
    return this.http.get(`${this.baseUrl}/${id}/export/excel`, {
      responseType: 'blob'
    }).pipe(
      catchError((error) => this.handleError(error))
    );
  }

  private buildQueryParams(query: EducationalStageListQuery): HttpParams {
    let params = new HttpParams()
      .set('page', String(query.page ?? 1))
      .set('pageSize', String(query.pageSize ?? 10));

    if (query.searchTerm) {
      params = params.set('searchTerm', query.searchTerm);
    }
    if (query.academicYearId) {
      params = params.set('academicYearId', String(query.academicYearId));
    }
    if (query.sortBy) {
      params = params.set('sortBy', query.sortBy);
    }
    if (query.sortDir) {
      params = params.set('sortDir', query.sortDir);
    }

    return params;
  }

  private handleError(error: unknown) {
    if (error instanceof HttpErrorResponse) {
      return throwError(() => error);
    }
    return throwError(() => error);
  }
}
