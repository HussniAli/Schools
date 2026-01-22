import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, map } from 'rxjs/operators';
import { API_CONFIG } from '../config/api.config';
import {
  AcademicStructureTreeDto,
  GradeDto,
  SectionDto,
  GradeUpsertDto,
  SectionUpsertDto,
  ApiResponse
} from '../models/academic-structure.models';

@Injectable({
  providedIn: 'root'
})
export class AcademicStructureService {
  private http = inject(HttpClient);
  private readonly baseUrl = `${API_CONFIG.baseUrl}/academic-structure`;

  /**
   * Get the full tree structure (Stage -> Grade -> Section)
   */
  getTree(): Observable<AcademicStructureTreeDto> {
    return this.http.get<ApiResponse<AcademicStructureTreeDto>>(`${this.baseUrl}/tree`).pipe(
      map(response => response.data || { stages: [] }),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Get grade by ID
   */
  getGrade(id: number): Observable<GradeDto> {
    return this.http.get<ApiResponse<GradeDto>>(`${API_CONFIG.baseUrl}/grades/${id}`).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Add or edit grade
   */
  upsertGrade(dto: GradeUpsertDto): Observable<{ id: number }> {
    return this.http.post<ApiResponse<{ id: number }>>(`${API_CONFIG.baseUrl}/grades/add-edit`, dto).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Delete grade
   */
  deleteGrade(id: number): Observable<void> {
    return this.http.delete<void>(`${API_CONFIG.baseUrl}/grades/${id}`).pipe(
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Get sections by grade ID
   */
  getSectionsByGrade(gradeId: number): Observable<SectionDto[]> {
    return this.http.get<ApiResponse<SectionDto[]>>(`${API_CONFIG.baseUrl}/grades/${gradeId}/sections`).pipe(
      map(response => response.data || []),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Get section by ID
   */
  getSection(id: number): Observable<SectionDto> {
    return this.http.get<ApiResponse<SectionDto>>(`${API_CONFIG.baseUrl}/sections/${id}`).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Add or edit section
   */
  upsertSection(dto: SectionUpsertDto): Observable<{ id: number }> {
    return this.http.post<ApiResponse<{ id: number }>>(`${API_CONFIG.baseUrl}/sections/add-edit`, dto).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Delete section
   */
  deleteSection(id: number): Observable<void> {
    return this.http.delete<void>(`${API_CONFIG.baseUrl}/sections/${id}`).pipe(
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
