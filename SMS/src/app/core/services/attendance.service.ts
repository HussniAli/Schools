import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpErrorResponse, HttpParams } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, map } from 'rxjs/operators';
import { API_CONFIG } from '../config/api.config';
import { ApiResponse } from '../models/api-response.model';
import {
  AttendanceHeader,
  CreateAttendance,
  StudentAttendanceStatistics
} from '../models/attendance.models';

@Injectable({
  providedIn: 'root'
})
export class AttendanceService {
  private http = inject(HttpClient);
  private readonly baseUrl = `${API_CONFIG.baseUrl}/attendance`;

  /**
   * Get attendance for a class on a specific date
   */
  getAttendance(classId: number, date: Date): Observable<AttendanceHeader> {
    const params = new HttpParams()
      .set('date', date.toISOString().split('T')[0]);

    return this.http.get<ApiResponse<AttendanceHeader>>(
      `${this.baseUrl}/class/${classId}/date`,
      { params }
    ).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Get attendance for a class within a date range
   */
  getAttendanceByClass(
    classId: number,
    fromDate: Date,
    toDate: Date
  ): Observable<AttendanceHeader[]> {
    const params = new HttpParams()
      .set('fromDate', fromDate.toISOString().split('T')[0])
      .set('toDate', toDate.toISOString().split('T')[0]);

    return this.http.get<ApiResponse<AttendanceHeader[]>>(
      `${this.baseUrl}/class/${classId}`,
      { params }
    ).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Create attendance
   */
  createAttendance(dto: CreateAttendance): Observable<AttendanceHeader> {
    return this.http.post<ApiResponse<AttendanceHeader>>(
      `${this.baseUrl}`,
      dto
    ).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Update attendance
   */
  updateAttendance(id: number, dto: CreateAttendance): Observable<AttendanceHeader> {
    return this.http.put<ApiResponse<AttendanceHeader>>(
      `${this.baseUrl}/${id}`,
      dto
    ).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Get attendance statistics for students in a section and semester
   */
  getStudentAttendanceStatistics(sectionId: number, semesterId: number): Observable<StudentAttendanceStatistics[]> {
    const params = new HttpParams()
      .set('sectionId', sectionId.toString())
      .set('semesterId', semesterId.toString());

    return this.http.get<ApiResponse<StudentAttendanceStatistics[]>>(
      `${this.baseUrl}/statistics`,
      { params }
    ).pipe(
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
