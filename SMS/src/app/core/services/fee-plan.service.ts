import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpErrorResponse, HttpParams } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, map } from 'rxjs/operators';
import { API_CONFIG } from '../config/api.config';
import { ApiResponse } from '../models/api-response.model';
import { PagedResult, PaginationParams } from '../models/fee.models';
import {
  FeePlanDetailsDto,
  FeePlanListDto,
  CreateFeePlanDto,
  UpdateFeePlanDto
} from '../models/fee-plan.models';

@Injectable({
  providedIn: 'root'
})
export class FeePlanService {
  private http = inject(HttpClient);
  private readonly baseUrl = `${API_CONFIG.baseUrl}/fee-plans`;

  /**
   * Get all fee plans with pagination, search, and sorting
   */
  getAll(params: PaginationParams): Observable<PagedResult<FeePlanListDto>> {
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

    return this.http.get<ApiResponse<PagedResult<FeePlanListDto>>>(this.baseUrl, { params: httpParams }).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Get fee plan by ID
   */
  getById(id: number): Observable<FeePlanDetailsDto> {
    return this.http.get<ApiResponse<FeePlanDetailsDto>>(`${this.baseUrl}/${id}`).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Get fee plan by student ID and academic year ID
   */
  getByStudentAndAcademicYear(studentId: number, academicYearId: number): Observable<FeePlanDetailsDto | null> {
    return this.http.get<ApiResponse<FeePlanDetailsDto>>(
      `${this.baseUrl}/student/${studentId}/academic-year/${academicYearId}`
    ).pipe(
      map(response => response.data || null),
      catchError((error) => {
        if (error instanceof HttpErrorResponse && error.status === 404) {
          return new Observable<null>(subscriber => {
            subscriber.next(null);
            subscriber.complete();
          });
        }
        return this.handleError(error);
      })
    );
  }

  /**
   * Create a new fee plan
   */
  create(dto: CreateFeePlanDto): Observable<FeePlanDetailsDto> {
    return this.http.post<ApiResponse<FeePlanDetailsDto>>(this.baseUrl, dto).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Update an existing fee plan
   */
  update(id: number, dto: UpdateFeePlanDto): Observable<FeePlanDetailsDto> {
    return this.http.put<ApiResponse<FeePlanDetailsDto>>(`${this.baseUrl}/${id}`, dto).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Delete a fee plan
   */
  delete(id: number): Observable<void> {
    return this.http.delete<ApiResponse<void>>(`${this.baseUrl}/${id}`).pipe(
      map(() => void 0),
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
