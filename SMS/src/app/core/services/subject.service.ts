import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpErrorResponse, HttpParams } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, map } from 'rxjs/operators';
import { API_CONFIG } from '../config/api.config';
import {
  SubjectListDto,
  SubjectDetailsDto,
  CreateSubjectDto,
  UpdateSubjectDto,
  SubjectLookupDto,
  PagedResult,
  PaginationParams,
  ApiResponse
} from '../models/subject.models';

@Injectable({
  providedIn: 'root'
})
export class SubjectService {
  private http = inject(HttpClient);
  private readonly baseUrl = `${API_CONFIG.baseUrl}/subjects`;

  /**
   * Get all subjects with pagination, search, and sorting
   */
  getAll(params: PaginationParams): Observable<PagedResult<SubjectListDto>> {
    let httpParams = new HttpParams()
      .set('pageNumber', params.pageNumber.toString())
      .set('pageSize', params.pageSize.toString());

    if (params.searchTerm) {
      httpParams = httpParams.set('searchTerm', params.searchTerm);
    }
    if (params.sortBy) {
      httpParams = httpParams.set('sortBy', params.sortBy);
    }
    if (params.sortDescending !== undefined) {
      httpParams = httpParams.set('sortDescending', params.sortDescending.toString());
    }

    return this.http.get<ApiResponse<PagedResult<SubjectListDto>>>(this.baseUrl, { params: httpParams }).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Get subject by ID
   */
  getById(id: number): Observable<SubjectDetailsDto> {
    return this.http.get<ApiResponse<SubjectDetailsDto>>(`${this.baseUrl}/${id}`).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Create a new subject
   */
  create(dto: CreateSubjectDto): Observable<SubjectDetailsDto> {
    return this.http.post<ApiResponse<SubjectDetailsDto>>(this.baseUrl, dto).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Update an existing subject
   */
  update(id: number, dto: UpdateSubjectDto): Observable<SubjectDetailsDto> {
    return this.http.put<ApiResponse<SubjectDetailsDto>>(`${this.baseUrl}/${id}`, dto).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Delete a subject
   */
  delete(id: number): Observable<void> {
    return this.http.delete<ApiResponse<void>>(`${this.baseUrl}/${id}`).pipe(
      map(() => void 0),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Get subjects lookup (for dropdowns)
   */
  getLookup(): Observable<SubjectLookupDto[]> {
    return this.http.get<ApiResponse<SubjectLookupDto[]>>(`${this.baseUrl}/lookup`).pipe(
      map(response => response.data || []),
      catchError((error) => this.handleError(error))
    );
  }

  private handleError(error: unknown) {
    if (error instanceof HttpErrorResponse) {
      return throwError(() => error);
    }
    return throwError(() => error);
  }
}
