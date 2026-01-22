import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, map } from 'rxjs/operators';
import { API_CONFIG } from '../config/api.config';
import { ApiResponse } from '../models/api-response.model';
import { GradeLookupDto } from '../models/grade.models';

@Injectable({
  providedIn: 'root'
})
export class GradeService {
  private http = inject(HttpClient);
  private readonly baseUrl = `${API_CONFIG.baseUrl}/grades`;

  /**
   * Get grades lookup (for dropdowns)
   * @param stageId Optional stage ID to filter grades by educational stage
   */
  getLookup(stageId?: number): Observable<GradeLookupDto[]> {
    let url = `${this.baseUrl}/lookup`;
    if (stageId) {
      url += `?stageId=${stageId}`;
    }
    return this.http.get<ApiResponse<GradeLookupDto[]>>(url).pipe(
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
