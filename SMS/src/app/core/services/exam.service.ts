import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpErrorResponse, HttpParams } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, map } from 'rxjs/operators';
import { API_CONFIG } from '../config/api.config';
import { ApiResponse } from '../models/api-response.model';
import {
  ExamListItem,
  ExamDetails,
  ExamUpsertDto,
  ExamQueryParams,
  PagedResult,
  SectionLookup
} from '../models/exam.models';

@Injectable({
  providedIn: 'root'
})
export class ExamService {
  private http = inject(HttpClient);
  private readonly baseUrl = `${API_CONFIG.baseUrl}/exams`;

  /**
   * Get paginated list of exams with filtering and sorting
   */
  getExams(queryParams: ExamQueryParams): Observable<PagedResult<ExamListItem>> {
    let params = new HttpParams()
      .set('pageNumber', (queryParams.pageNumber || 1).toString())
      .set('pageSize', (queryParams.pageSize || 10).toString());

    if (queryParams.searchTerm) {
      params = params.set('searchTerm', queryParams.searchTerm);
    }
    if (queryParams.sortBy) {
      params = params.set('sortBy', queryParams.sortBy);
    }
    if (queryParams.sortOrder) {
      params = params.set('sortOrder', queryParams.sortOrder);
    }
    if (queryParams.courseId) {
      params = params.set('courseId', queryParams.courseId.toString());
    }
    if (queryParams.gradeId) {
      params = params.set('gradeId', queryParams.gradeId.toString());
    }
    if (queryParams.sectionId) {
      params = params.set('sectionId', queryParams.sectionId.toString());
    }
    if (queryParams.isPublished !== undefined) {
      params = params.set('isPublished', queryParams.isPublished.toString());
    }

    return this.http
      .get<ApiResponse<PagedResult<ExamListItem>>>(this.baseUrl, { params })
      .pipe(
        map(response => response.data || {
          items: [],
          totalCount: 0,
          pageNumber: 1,
          pageSize: 10,
          totalPages: 0,
          hasPreviousPage: false,
          hasNextPage: false
        }),
        catchError(this.handleError)
      );
  }

  /**
   * Get exam details by ID
   */
  getExamById(id: number): Observable<ExamDetails> {
    return this.http
      .get<ApiResponse<ExamDetails>>(`${this.baseUrl}/${id}`)
      .pipe(
        map(response => {
          if (!response.data) {
            throw new Error('Exam not found');
          }
          return response.data;
        }),
        catchError(this.handleError)
      );
  }

  /**
   * Create a new exam
   */
  createExam(dto: ExamUpsertDto): Observable<ExamDetails> {
    return this.http
      .post<ApiResponse<ExamDetails>>(this.baseUrl, dto)
      .pipe(
        map(response => {
          if (!response.data) {
            throw new Error('Failed to create exam');
          }
          return response.data;
        }),
        catchError(this.handleError)
      );
  }

  /**
   * Update an existing exam
   */
  updateExam(id: number, dto: ExamUpsertDto): Observable<ExamDetails> {
    return this.http
      .put<ApiResponse<ExamDetails>>(`${this.baseUrl}/${id}`, dto)
      .pipe(
        map(response => {
          if (!response.data) {
            throw new Error('Failed to update exam');
          }
          return response.data;
        }),
        catchError(this.handleError)
      );
  }

  /**
   * Publish an exam
   */
  publishExam(id: number): Observable<void> {
    return this.http
      .post<ApiResponse<void>>(`${this.baseUrl}/${id}/publish`, {})
      .pipe(
        map(() => undefined),
        catchError(this.handleError)
      );
  }

  /**
   * Delete an exam (soft delete)
   */
  deleteExam(id: number): Observable<void> {
    return this.http
      .delete<ApiResponse<void>>(`${this.baseUrl}/${id}`)
      .pipe(
        map(() => undefined),
        catchError(this.handleError)
      );
  }

  /**
   * Get section lookup list for dropdowns
   */
  getSectionLookup(gradeId?: number): Observable<SectionLookup[]> {
    let params = new HttpParams();
    if (gradeId) {
      params = params.set('gradeId', gradeId.toString());
    }

    return this.http
      .get<ApiResponse<SectionLookup[]>>(`${this.baseUrl}/sections/lookup`, { params })
      .pipe(
        map(response => response.data || []),
        catchError(this.handleError)
      );
  }

  /**
   * Handle HTTP errors
   */
  private handleError(error: HttpErrorResponse): Observable<never> {
    let errorMessage = 'An error occurred';

    if (error.error instanceof ErrorEvent) {
      // Client-side error
      errorMessage = error.error.message;
    } else {
      // Server-side error
      if (error.error?.message) {
        errorMessage = error.error.message;
      } else if (error.error?.errors && Array.isArray(error.error.errors)) {
        errorMessage = error.error.errors.join(', ');
      } else if (error.status === 0) {
        errorMessage = 'Unable to connect to server';
      } else {
        errorMessage = `Server error: ${error.status}`;
      }
    }

    return throwError(() => new Error(errorMessage));
  }
}
