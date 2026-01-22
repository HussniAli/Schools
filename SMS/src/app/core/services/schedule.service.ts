import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpErrorResponse, HttpParams } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, map } from 'rxjs/operators';
import { API_CONFIG } from '../config/api.config';
import { ApiResponse } from '../models/api-response.model';
import { DisplayScheduleDto, AddEditScheduleRequestDto, ScheduleUpsertDto, SectionScheduleDto, DisplayScheduleStageDto } from '../models/schedule.models';
import { AcademicStructureTreeDto } from '../models/academic-structure.models';

@Injectable({
  providedIn: 'root'
})
export class ScheduleService {
  private http = inject(HttpClient);
  private readonly baseUrl = `${API_CONFIG.baseUrl}/schedule`;

  /**
   * Get schedule by semester ID and stage ID
   */
  getScheduleBySemesterAndStage(
    semesterId: number,
    stageId: number
  ): Observable<DisplayScheduleDto> {
    const params = new HttpParams()
      .set('semesterId', semesterId.toString())
      .set('stageId', stageId.toString());

    return this.http
      .get<ApiResponse<DisplayScheduleDto>>(this.baseUrl, { params })
      .pipe(
        map(response => response.data || { scheduleDays: [] }),
        catchError((error) => this.handleError(error))
      );
  }

  /**
   * Get schedule by section ID and semester ID
   */
  getScheduleBySectionAndSemester(
    sectionId: number,
    semesterId: number
  ): Observable<DisplayScheduleDto> {
    const params = new HttpParams()
      .set('sectionId', sectionId.toString())
      .set('semesterId', semesterId.toString());

    return this.http
      .get<ApiResponse<DisplayScheduleDto>>(`${this.baseUrl}/by-section-semester`, { params })
      .pipe(
        map(response => response.data || { scheduleDays: [] }),
        catchError((error) => this.handleError(error))
      );
  }

  /**
   * Get list of all section schedules for a stage and semester
   */
  getAllSectionSchedules(
    stageId: number,
    semesterId: number
  ): Observable<SectionScheduleDto[]> {
    const params = new HttpParams()
      .set('stageId', stageId.toString())
      .set('semesterId', semesterId.toString());

    return this.http
      .get<ApiResponse<SectionScheduleDto[]>>(`${this.baseUrl}/all-sections`, { params })
      .pipe(
        map(response => response.data || []),
        catchError((error) => this.handleError(error))
      );
  }

  /**
   * Get current teacher's schedule for current semester (grouped by stage)
   */
  getMySchedule(): Observable<DisplayScheduleStageDto[]> {
    return this.http
      .get<ApiResponse<DisplayScheduleStageDto[]>>(`${API_CONFIG.baseUrl}/teacher-action/my-schedule`)
      .pipe(
        map(response => response.data || []),
        catchError((error) => this.handleError(error))
      );
  }

  /**
   * Get teacher's schedule by teacher ID for current semester (grouped by stage)
   */
  getTeacherSchedule(teacherId: number): Observable<DisplayScheduleStageDto[]> {
    const params = new HttpParams()
      .set('teacherId', teacherId.toString());

    return this.http
      .get<ApiResponse<DisplayScheduleStageDto[]>>(`${API_CONFIG.baseUrl}/teacher-action/by-teacher`, { params })
      .pipe(
        map(response => response.data || []),
        catchError((error) => this.handleError(error))
      );
  }

  /**
   * Get current teacher's sections for current semester (tree structure grouped by stage and grade)
   */
  getMyClassSections(): Observable<AcademicStructureTreeDto> {
    return this.http
      .get<ApiResponse<AcademicStructureTreeDto>>(`${API_CONFIG.baseUrl}/teacher-action/sections`)
      .pipe(
        map(response => response.data || { stages: [] }),
        catchError((error) => this.handleError(error))
      );
  }

  /**
   * Get students in a section for current semester (Teacher action)
   */
  getSectionStudents(sectionId: number): Observable<any[]> {
    return this.http
      .get<ApiResponse<any[]>>(`${API_CONFIG.baseUrl}/teacher-action/sections/${sectionId}/students`)
      .pipe(
        map(response => response.data || []),
        catchError((error) => this.handleError(error))
      );
  }

  /**
   * Get schedule for a section using current semester (Teacher action)
   */
  getSectionScheduleForTeacher(sectionId: number): Observable<DisplayScheduleDto> {
    return this.http
      .get<ApiResponse<DisplayScheduleDto>>(`${API_CONFIG.baseUrl}/teacher-action/sections/${sectionId}/schedule`)
      .pipe(
        map(response => response.data || { scheduleDays: [] }),
        catchError((error) => this.handleError(error))
      );
  }

  /**
   * Add or edit schedule entries
   */
  addEditSchedule(request: AddEditScheduleRequestDto): Observable<void> {
    // Ensure all nullable properties are explicitly set to null (not undefined)
    // This prevents JSON serialization issues where undefined might be omitted or cause parsing errors
    const cleanedRequest: AddEditScheduleRequestDto = {
      schedules: request.schedules.map(s => {
        // Helper function to safely convert to number or null
        const toNumberOrNull = (value: number | null | undefined): number | null => {
          if (value === undefined || value === null) {
            return null;
          }
          const num = Number(value);
          // If it's not a valid number or is 0 (invalid ID), return null
          if (isNaN(num) || num === 0) {
            return null;
          }
          return num;
        };

        const cleaned: ScheduleUpsertDto = {
          timetableId: Number(s.timetableId),
          semesterId: Number(s.semesterId),
          sectionId: toNumberOrNull(s.sectionId),
          teacherId: toNumberOrNull(s.teacherId),
          courseId: toNumberOrNull(s.courseId)
        };
        return cleaned;
      })
    };
    
    console.log('Sending schedule request:', JSON.stringify(cleanedRequest, null, 2));
    
    return this.http
      .post<ApiResponse<void>>(`${this.baseUrl}/add-edit`, cleanedRequest)
      .pipe(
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
