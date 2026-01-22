import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpErrorResponse, HttpParams } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, map } from 'rxjs/operators';
import { API_CONFIG } from '../config/api.config';
import { ApiResponse } from '../models/api-response.model';
import {
  TeacherListItem,
  TeacherDetails,
  TeacherUpsert,
  TeacherLookup,
  PaginationParams,
  PagedResult
} from '../models/teacher.models';

@Injectable({
  providedIn: 'root'
})
export class TeacherService {
  private http = inject(HttpClient);
  private readonly baseUrl = `${API_CONFIG.baseUrl}/teachers`;

  /**
   * Get paginated list of teachers
   */
  getPaged(params: PaginationParams): Observable<PagedResult<TeacherListItem>> {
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

    return this.http.get<ApiResponse<PagedResult<TeacherListItem>>>(`${this.baseUrl}/paged`, { params: httpParams }).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Get teacher by ID
   */
  getById(id: number): Observable<TeacherDetails> {
    return this.http.get<ApiResponse<TeacherDetails>>(`${this.baseUrl}/${id}`).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Create or update teacher
   */
  upsert(dto: TeacherUpsert): Observable<{ id: number }> {
    return this.http.post<ApiResponse<{ id: number }>>(`${this.baseUrl}/add-edit`, dto).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Delete teacher
   */
  delete(id: number): Observable<void> {
    return this.http.delete<ApiResponse<void>>(`${this.baseUrl}/${id}`).pipe(
      map(() => void 0),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Get teachers lookup
   */
  getLookup(): Observable<TeacherLookup[]> {
    return this.http.get<ApiResponse<TeacherLookup[]>>(`${this.baseUrl}/lookup`).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Upload teacher photo
   */
  uploadPhoto(id: number, file: File): Observable<{ photoUrl: string }> {
    const formData = new FormData();
    formData.append('file', file);

    return this.http.post<ApiResponse<{ photoUrl: string }>>(`${this.baseUrl}/${id}/photo`, formData).pipe(
      map(response => response.data!),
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
