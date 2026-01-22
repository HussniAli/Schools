import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpErrorResponse, HttpParams } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, map } from 'rxjs/operators';
import { API_CONFIG } from '../config/api.config';
import { ApiResponse } from '../models/api-response.model';
import {
  ParentListItem,
  ParentDetails,
  ParentUpsert,
  ParentLookup,
  Lookup,
  PaginationParams,
  PagedResult
} from '../models/parent.models';

@Injectable({
  providedIn: 'root'
})
export class ParentService {
  private http = inject(HttpClient);
  private readonly baseUrl = `${API_CONFIG.baseUrl}/parents`;

  /**
   * Get paginated list of parents
   */
  getPaged(params: PaginationParams): Observable<PagedResult<ParentListItem>> {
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

    return this.http.get<ApiResponse<PagedResult<ParentListItem>>>(`${this.baseUrl}/paged`, { params: httpParams }).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Get parent by ID
   */
  getById(id: number): Observable<ParentDetails> {
    return this.http.get<ApiResponse<ParentDetails>>(`${this.baseUrl}/${id}`).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Create or update parent
   */
  upsert(dto: ParentUpsert): Observable<{ id: number }> {
    return this.http.post<ApiResponse<{ id: number }>>(`${this.baseUrl}/add-edit`, dto).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Delete parent
   */
  delete(id: number): Observable<void> {
    return this.http.delete<ApiResponse<void>>(`${this.baseUrl}/${id}`).pipe(
      map(() => void 0),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Get parents lookup
   */
  getLookup(): Observable<ParentLookup[]> {
    return this.http.get<ApiResponse<ParentLookup[]>>(`${this.baseUrl}/lookup`).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Upload parent photo
   */
  uploadPhoto(id: number, file: File): Observable<{ photoUrl: string }> {
    const formData = new FormData();
    formData.append('file', file);

    return this.http.post<ApiResponse<{ photoUrl: string }>>(`${this.baseUrl}/${id}/photo`, formData).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Get genders lookup
   */
  getGenders(): Observable<Lookup[]> {
    return this.http.get<ApiResponse<Lookup[]>>(`${this.baseUrl}/lookups/genders`).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Get nationalities lookup
   */
  getNationalities(): Observable<Lookup[]> {
    return this.http.get<ApiResponse<Lookup[]>>(`${this.baseUrl}/lookups/nationalities`).pipe(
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
