import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Observable, of, throwError } from 'rxjs';
import { catchError, map } from 'rxjs/operators';
import { API_CONFIG } from '../config/api.config';
import { UsersSummary, UsersSummaryResponse } from '../models/users-dashboard.models';

@Injectable({
  providedIn: 'root'
})
export class UsersDashboardService {
  private http = inject(HttpClient);
  private readonly baseUrl = `${API_CONFIG.baseUrl}/admin/users`;

  /**
   * Get users summary from API
   * Falls back to mock data if API fails
   */
  getUsersSummary(): Observable<UsersSummary> {
    return this.http.get<UsersSummaryResponse>(`${this.baseUrl}/summary`).pipe(
      map(response => {
        // Handle ApiResponse wrapper structure
        if (response && response.data) {
          return response.data;
        }
        // Fallback: if response is directly UsersSummary
        if (response && 'parents' in response) {
          return response as unknown as UsersSummary;
        }
        // If no data, return mock
        return this.getMockUsersSummary();
      }),
      catchError((error: HttpErrorResponse) => {
        console.warn('Failed to fetch users summary from API, using mock data:', error);
        // Return mock data as fallback
        return of(this.getMockUsersSummary());
      })
    );
  }

  /**
   * Mock data fallback
   */
  private getMockUsersSummary(): UsersSummary {
    return {
      parents: 245,
      teachers: 32,
      students: 856,
      admins: 5,
      managers: 8,
      counselors: 12
    };
  }
}
