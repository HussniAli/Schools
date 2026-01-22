import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpErrorResponse, HttpParams } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, map } from 'rxjs/operators';
import { API_CONFIG } from '../config/api.config';
import { ApiResponse } from '../models/api-response.model';
import { CourseDetailsDto } from '../models/course-details.models';

export interface CourseListDto {
  id: number;
  educationalStageId: number;
  educationalStageName: string;
  educationalStageNameLocalized?: string; // Localized educational stage name based on Accept-Language header
  gradeId: number;
  gradeName: string;
  gradeNameLocalized?: string; // Localized grade name based on Accept-Language header
  subjectId: number;
  subjectName: string;
  subjectNameLocalized?: string; // Localized subject name based on Accept-Language header
  bookNameAr: string;
  bookNameEn: string;
  bookNameLocalized?: string; // Localized book name based on Accept-Language header
  evaluationSystem: number | string; // Backend may return string enum values
  evaluationSystemName: string;
  evaluationSystemNameLocalized?: string; // Localized evaluation system name based on Accept-Language header
  behavioralObjectives: number | string; // Backend may return string enum values
  behavioralObjectivesName: string;
  behavioralObjectivesNameLocalized?: string; // Localized behavioral objectives name based on Accept-Language header
  numberOfSemesters: number;
  isActive: boolean;
}

export interface CourseLookupDto {
  id: number;
  bookNameAr: string;
  bookNameEn: string;
  bookName: string; // Localized book name based on Accept-Language header
  subjectName: string;
}

export interface CreateCourseDto {
  educationalStageId: number;
  gradeId: number;
  subjectId: number;
  bookNameAr: string;
  bookNameEn: string;
  evaluationSystem: number;
  behavioralObjectives: number;
  numberOfSemesters: number;
  isActive: boolean;
}

export interface UpdateCourseDto extends CreateCourseDto {
  id: number;
}

export interface PaginationParams {
  pageNumber: number;
  pageSize: number;
  searchTerm?: string;
  sortBy?: string;
  sortDescending?: boolean;
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

@Injectable({
  providedIn: 'root'
})
export class CourseService {
  private http = inject(HttpClient);
  private readonly baseUrl = `${API_CONFIG.baseUrl}/courses`;

  /**
   * Get all courses with pagination, search, and sorting
   */
  getAll(params: PaginationParams): Observable<PagedResult<CourseListDto>> {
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

    return this.http.get<ApiResponse<PagedResult<CourseListDto>>>(this.baseUrl, { params: httpParams }).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Get course by ID
   */
  getById(id: number): Observable<CourseListDto> {
    return this.http.get<ApiResponse<CourseListDto>>(`${this.baseUrl}/${id}`).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Get course details with units and lessons
   */
  getDetailsById(id: number): Observable<CourseDetailsDto> {
    return this.http.get<ApiResponse<CourseDetailsDto>>(`${this.baseUrl}/${id}/details`).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Create a new course
   */
  create(dto: CreateCourseDto): Observable<CourseListDto> {
    return this.http.post<ApiResponse<CourseListDto>>(this.baseUrl, dto).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Update an existing course
   */
  update(id: number, dto: UpdateCourseDto): Observable<CourseListDto> {
    return this.http.put<ApiResponse<CourseListDto>>(`${this.baseUrl}/${id}`, dto).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Delete a course
   */
  delete(id: number): Observable<void> {
    return this.http.delete<ApiResponse<void>>(`${this.baseUrl}/${id}`).pipe(
      map(() => void 0),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Upsert unit (create or update)
   */
  upsertUnit(dto: { id?: number; courseId: number; nameAr: string; nameEn?: string; order: number; isActive: boolean }): Observable<{ id: number }> {
    return this.http.post<ApiResponse<{ id: number }>>(`${this.baseUrl}/units/add-edit`, dto).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Delete unit
   */
  deleteUnit(id: number): Observable<void> {
    return this.http.delete<ApiResponse<void>>(`${this.baseUrl}/units/${id}`).pipe(
      map(() => void 0),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Upsert lesson (create or update)
   */
  upsertLesson(dto: { id?: number; unitId: number; nameAr: string; nameEn?: string; order: number; isActive: boolean }): Observable<{ id: number }> {
    return this.http.post<ApiResponse<{ id: number }>>(`${this.baseUrl}/lessons/add-edit`, dto).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Delete lesson
   */
  deleteLesson(id: number): Observable<void> {
    return this.http.delete<ApiResponse<void>>(`${this.baseUrl}/lessons/${id}`).pipe(
      map(() => void 0),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Get courses lookup (for dropdowns)
   * @param gradeId Optional grade ID to filter courses by grade
   */
  getLookup(gradeId?: number): Observable<CourseLookupDto[]> {
    let httpParams = new HttpParams();
    if (gradeId !== undefined && gradeId !== null) {
      httpParams = httpParams.set('gradeId', gradeId.toString());
    }
    
    return this.http.get<ApiResponse<CourseLookupDto[]>>(`${this.baseUrl}/lookup`, {
      params: httpParams
    }).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Get courses lookup by grade (for dropdowns)
   * @deprecated Use getLookup(gradeId) instead
   */
  getLookupByGrade(gradeId: number): Observable<CourseLookupDto[]> {
    return this.getLookup(gradeId);
  }

  private handleError(error: unknown) {
    if (error instanceof HttpErrorResponse) {
      return throwError(() => error);
    }
    return throwError(() => error);
  }
}
