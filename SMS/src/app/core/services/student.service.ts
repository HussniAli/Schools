import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpErrorResponse, HttpParams } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, map } from 'rxjs/operators';
import { API_CONFIG } from '../config/api.config';
import { ApiResponse } from '../models/api-response.model';
import {
  StudentListItem,
  StudentDetails,
  StudentUpsert,
  StudentLookup,
  Lookup,
  PaginationParams,
  PagedResult
} from '../models/student.models';

@Injectable({
  providedIn: 'root'
})
export class StudentService {
  private http = inject(HttpClient);
  private readonly baseUrl = `${API_CONFIG.baseUrl}/students`;

  /**
   * Get paginated list of students
   */
  getPaged(params: PaginationParams): Observable<PagedResult<StudentListItem>> {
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

    return this.http.get<ApiResponse<PagedResult<StudentListItem>>>(`${this.baseUrl}/paged`, { params: httpParams }).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Get student by ID
   */
  getById(id: number): Observable<StudentDetails> {
    return this.http.get<ApiResponse<StudentDetails>>(`${this.baseUrl}/${id}`).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Create or update student
   */
  upsert(dto: StudentUpsert): Observable<{ id: number }> {
    return this.http.post<ApiResponse<{ id: number }>>(`${this.baseUrl}/add-edit`, dto).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Delete student
   */
  delete(id: number): Observable<void> {
    return this.http.delete<ApiResponse<void>>(`${this.baseUrl}/${id}`).pipe(
      map(() => void 0),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Get students lookup
   */
  getLookup(): Observable<StudentLookup[]> {
    return this.http.get<ApiResponse<StudentLookup[]>>(`${this.baseUrl}/lookup`).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Upload student photo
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

  /**
   * Get religions lookup
   */
  getReligions(): Observable<Lookup[]> {
    return this.http.get<ApiResponse<Lookup[]>>(`${this.baseUrl}/lookups/religions`).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Get student residences lookup
   */
  getStudentResidences(): Observable<Lookup[]> {
    return this.http.get<ApiResponse<Lookup[]>>(`${this.baseUrl}/lookups/student-residences`).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Get students by section and semester
   */
  getBySectionAndSemester(sectionId: number, semesterId: number): Observable<StudentListItem[]> {
    const params = new HttpParams()
      .set('sectionId', sectionId.toString())
      .set('semesterId', semesterId.toString());

    return this.http.get<ApiResponse<StudentListItem[]>>(`${this.baseUrl}/by-section-semester`, { params }).pipe(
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
