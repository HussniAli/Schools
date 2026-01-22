import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Observable, of, throwError } from 'rxjs';
import { catchError, map } from 'rxjs/operators';
import { API_CONFIG } from '../config/api.config';
import { SystemSummary, SystemSummaryResponse } from '../models/system-summary.models';

/**
 * Service for fetching system-wide summary statistics
 */
@Injectable({
  providedIn: 'root'
})
export class SystemSummaryService {
  private http = inject(HttpClient);
  private readonly baseUrl = `${API_CONFIG.baseUrl}/admin/system-summary`;

  /**
   * Get system summary from API
   * Falls back to mock data if API fails
   */
  getSystemSummary(): Observable<SystemSummary> {
    return this.http.get<SystemSummaryResponse>(`${this.baseUrl}/summary`).pipe(
      map(response => {
        // Handle ApiResponse wrapper structure
        if (response && response.data) {
          return response.data;
        }
        // Fallback: if response is directly SystemSummary
        if (response && 'educationalStages' in response) {
          return response as unknown as SystemSummary;
        }
        // If no data, return mock
        return this.getMockSystemSummary();
      }),
      catchError((error: HttpErrorResponse) => {
        console.warn('Failed to fetch system summary from API, using mock data:', error);
        // Return mock data as fallback
        return of(this.getMockSystemSummary());
      })
    );
  }

  /**
   * Mock data fallback
   */
  private getMockSystemSummary(): SystemSummary {
    return {
      educationalStages: 11,
      schoolData: 15,
      academicYears: 10,
      grades: 7,
      sections: 0,
      subjects: 5,
      financialYears: 21,
      permissions: 12,
      courses: 10,
      schedules: 9,
      fees: 0,
      evaluationCriteria: 3,
      studentPromotions: 10
    };
  }
}
