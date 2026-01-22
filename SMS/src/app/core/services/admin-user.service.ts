import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpErrorResponse, HttpParams } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, map } from 'rxjs/operators';
import { API_CONFIG } from '../config/api.config';
import { ApiResponse } from '../models/api-response.model';
import {
  AdminUserListItem,
  AdminUserDetails,
  AdminUserUpsert,
  PaginationParams,
  PagedResult
} from '../models/admin-user.models';

@Injectable({
  providedIn: 'root'
})
export class AdminUserService {
  private http = inject(HttpClient);
  private readonly baseUrl = `${API_CONFIG.baseUrl}/admin-users`;

  /**
   * Get paginated list of admin users
   */
  getAll(params: PaginationParams): Observable<PagedResult<AdminUserListItem>> {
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

    return this.http.get<ApiResponse<PagedResult<AdminUserListItem>>>(this.baseUrl, { params: httpParams }).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Get admin user by ID
   */
  getById(id: string): Observable<AdminUserDetails> {
    return this.http.get<ApiResponse<AdminUserDetails>>(`${this.baseUrl}/${id}`).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Create or update admin user
   */
  upsert(dto: AdminUserUpsert): Observable<{ id: string }> {
    return this.http.post<ApiResponse<{ id: string }>>(`${this.baseUrl}/add-edit`, dto).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Delete admin user
   */
  delete(id: string): Observable<void> {
    return this.http.delete<ApiResponse<void>>(`${this.baseUrl}/${id}`).pipe(
      map(() => void 0),
      catchError((error) => this.handleError(error))
    );
  }

  private handleError(error: unknown) {
    if (error instanceof HttpErrorResponse) {
      console.error('Admin User API Error:', error);
      return throwError(() => error);
    }
    return throwError(() => error);
  }
}
