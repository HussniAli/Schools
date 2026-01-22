import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';
import { API_CONFIG } from '../config/api.config';
import { ApiResponse } from '../models/api-response.model';
import {
  ExamQuestionsList,
  AvailableQuestion,
  AddExamQuestionsDto,
  UpdateExamQuestionDto
} from '../models/exam-question.models';

@Injectable({ providedIn: 'root' })
export class ExamQuestionService {
  private http = inject(HttpClient);
  private readonly baseUrl = `${API_CONFIG.baseUrl}/exams`;

  getExamQuestions(examId: number): Observable<ExamQuestionsList> {
    return this.http.get<ApiResponse<ExamQuestionsList>>(`${this.baseUrl}/${examId}/questions`)
      .pipe(map(response => response.data!));
  }

  getAvailableQuestions(examId: number): Observable<AvailableQuestion[]> {
    return this.http.get<ApiResponse<AvailableQuestion[]>>(`${this.baseUrl}/${examId}/questions/available`)
      .pipe(map(response => response.data!));
  }

  addQuestions(examId: number, dto: AddExamQuestionsDto): Observable<ExamQuestionsList> {
    return this.http.post<ApiResponse<ExamQuestionsList>>(`${this.baseUrl}/${examId}/questions`, dto)
      .pipe(map(response => response.data!));
  }

  updateExamQuestion(examId: number, examQuestionId: number, dto: UpdateExamQuestionDto): Observable<any> {
    return this.http.put<ApiResponse<any>>(`${this.baseUrl}/${examId}/questions/${examQuestionId}`, dto)
      .pipe(map(response => response.data!));
  }

  removeQuestion(examId: number, examQuestionId: number): Observable<void> {
    return this.http.delete<ApiResponse<void>>(`${this.baseUrl}/${examId}/questions/${examQuestionId}`)
      .pipe(map(() => void 0));
  }

  reorderQuestions(examId: number, examQuestionIds: number[]): Observable<void> {
    return this.http.post<ApiResponse<void>>(`${this.baseUrl}/${examId}/questions/reorder`, examQuestionIds)
      .pipe(map(() => void 0));
  }

  getTotalMark(examId: number): Observable<number> {
    return this.http.get<ApiResponse<number>>(`${this.baseUrl}/${examId}/questions/total-mark`)
      .pipe(map(response => response.data!));
  }
}
