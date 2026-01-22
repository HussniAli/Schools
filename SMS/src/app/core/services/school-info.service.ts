import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, map } from 'rxjs/operators';
import { API_CONFIG } from '../config/api.config';
import { ApiResponse } from '../models/api-response.model';
import { SchoolInfoDto, CreateSchoolInfoDto } from '../models/school-info.models';

@Injectable({
  providedIn: 'root'
})
export class SchoolInfoService {
  private http = inject(HttpClient);
  private readonly baseUrl = `${API_CONFIG.baseUrl}`;

  /**
   * Get school information (single record)
   */
  getSchoolInfo(): Observable<SchoolInfoDto> {
    return this.http.get<ApiResponse<SchoolInfoDto>>(`${this.baseUrl}/Getschoolinfo`).pipe(
      map(response => {
        if (response.data) {
          return response.data;
        }
        throw new Error(response.message || 'School information not found');
      }),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Create or update school information (single record)
   */
  saveSchoolInfo(dto: CreateSchoolInfoDto): Observable<SchoolInfoDto> {
    return this.http.post<ApiResponse<SchoolInfoDto>>(`${this.baseUrl}/schoolinfo`, dto).pipe(
      map(response => {
        if (!response.data) {
          throw new Error(response.message || 'Failed to save school information');
        }
        return response.data;
      }),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Upload school logo
   */
  uploadLogo(id: number, file: File): Observable<string> {
    const formData = new FormData();
    formData.append('file', file);

    return this.http.post<ApiResponse<string>>(`${this.baseUrl}/schoolinfo/${id}/logo`, formData).pipe(
      map(response => {
        if (!response.data) {
          throw new Error(response.message || 'Failed to upload logo');
        }
        return response.data;
      }),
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
