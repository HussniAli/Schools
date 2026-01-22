import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Observable, of, throwError } from 'rxjs';
import { catchError, map } from 'rxjs/operators';
import { API_CONFIG } from '../config/api.config';
import { UserInfo, ApiResponse } from '../models/auth.models';

@Injectable({
  providedIn: 'root'
})
export class CurrentUserService {
  private http = inject(HttpClient);
  private readonly baseUrl = `${API_CONFIG.baseUrl}/currentuser`;

  /**
   * Get current authenticated user information from API
   */
  getCurrentUser(): Observable<UserInfo> {
    return this.http.get<ApiResponse<UserInfo>>(this.baseUrl).pipe(
      map(response => {
        // Handle ApiResponse wrapper structure
        if (response && response.data) {
          return response.data;
        }
        throw new Error('Invalid response format');
      }),
      catchError((error: HttpErrorResponse) => {
        console.error('Failed to fetch current user:', error);
        return throwError(() => error);
      })
    );
  }

  /**
   * Get current user's basic info from claims (without database call)
   */
  getBasicInfo(): Observable<any> {
    return this.http.get<ApiResponse<any>>(`${this.baseUrl}/basic`).pipe(
      map(response => {
        if (response && response.data) {
          return response.data;
        }
        throw new Error('Invalid response format');
      }),
      catchError((error: HttpErrorResponse) => {
        console.error('Failed to fetch basic user info:', error);
        return throwError(() => error);
      })
    );
  }

  /**
   * Check if current user has a specific role
   */
  hasRole(role: string): Observable<boolean> {
    return this.http.get<ApiResponse<boolean>>(`${this.baseUrl}/has-role/${role}`).pipe(
      map(response => {
        if (response && response.data !== undefined) {
          return response.data;
        }
        return false;
      }),
      catchError((error: HttpErrorResponse) => {
        console.error(`Failed to check role ${role}:`, error);
        return of(false);
      })
    );
  }
}
