import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';
import { API_CONFIG } from '../config/api.config';
import { ApiResponse } from '../models/api-response.model';
import { PagedResult } from '../models/question.models';
import {
  ExamTaking,
  StudentExamAttempt,
  StudentExamAnswer,
  StudentAnswerItem,
  SubmitExamAnswersDto,
  GradeEssayAnswerDto,
  StudentExamResultListItem
} from '../models/student-exam.models';

@Injectable({ providedIn: 'root' })
export class StudentExamService {
  private http = inject(HttpClient);
  private readonly baseUrl = `${API_CONFIG.baseUrl}/student-exams`;

  getExamForTaking(examId: number): Observable<ExamTaking> {
    return this.http.get<ApiResponse<ExamTaking>>(`${this.baseUrl}/${examId}/take`)
      .pipe(map(response => response.data!));
  }

  startExam(examId: number): Observable<StudentExamAttempt> {
    return this.http.post<ApiResponse<StudentExamAttempt>>(`${this.baseUrl}/${examId}/start`, {})
      .pipe(map(response => response.data!));
  }

  saveAnswers(attemptId: number, answers: StudentAnswerItem[]): Observable<void> {
    return this.http.post<ApiResponse<void>>(`${this.baseUrl}/attempts/${attemptId}/save-answers`, answers)
      .pipe(map(() => void 0));
  }

  submitExam(attemptId: number, answers: StudentAnswerItem[]): Observable<StudentExamAttempt> {
    return this.http.post<ApiResponse<StudentExamAttempt>>(`${this.baseUrl}/attempts/${attemptId}/submit`, answers)
      .pipe(map(response => response.data!));
  }

  getAttempt(attemptId: number): Observable<StudentExamAttempt> {
    return this.http.get<ApiResponse<StudentExamAttempt>>(`${this.baseUrl}/attempts/${attemptId}`)
      .pipe(map(response => response.data!));
  }

  getStudentResults(examId?: number): Observable<PagedResult<StudentExamResultListItem>> {
    let params = new HttpParams();
    if (examId) params = params.set('examId', examId.toString());
    return this.http.get<ApiResponse<PagedResult<StudentExamResultListItem>>>(`${this.baseUrl}/results`, { params })
      .pipe(map(response => response.data!));
  }

  gradeEssayAnswer(dto: GradeEssayAnswerDto): Observable<StudentExamAnswer> {
    return this.http.post<ApiResponse<StudentExamAnswer>>(`${this.baseUrl}/answers/grade-essay`, dto)
      .pipe(map(response => response.data!));
  }

  getExamAttempts(examId: number): Observable<StudentExamAttempt[]> {
    return this.http.get<ApiResponse<StudentExamAttempt[]>>(`${this.baseUrl}/exams/${examId}/attempts`)
      .pipe(map(response => response.data!));
  }

  autoGradeExam(attemptId: number): Observable<StudentExamAttempt> {
    return this.http.post<ApiResponse<StudentExamAttempt>>(`${this.baseUrl}/attempts/${attemptId}/auto-grade`, {})
      .pipe(map(response => response.data!));
  }
}
