import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';
import { API_CONFIG } from '../config/api.config';
import { ApiResponse } from '../models/api-response.model';
import {
  QuestionListItem,
  QuestionDetails,
  QuestionUpsertDto,
  QuestionQueryParams,
  LessonLookup,
  PagedResult
} from '../models/question.models';

@Injectable({ providedIn: 'root' })
export class QuestionService {
  private http = inject(HttpClient);
  private readonly baseUrl = `${API_CONFIG.baseUrl}/questions`;

  getQuestions(queryParams: QuestionQueryParams): Observable<PagedResult<QuestionListItem>> {
    let params = new HttpParams()
      .set('pageNumber', (queryParams.pageNumber || 1).toString())
      .set('pageSize', (queryParams.pageSize || 10).toString());

    if (queryParams.searchTerm) params = params.set('searchTerm', queryParams.searchTerm);
    if (queryParams.sortBy) params = params.set('sortBy', queryParams.sortBy);
    if (queryParams.sortOrder) params = params.set('sortOrder', queryParams.sortOrder);
    if (queryParams.lessonId) params = params.set('lessonId', queryParams.lessonId.toString());
    if (queryParams.unitId) params = params.set('unitId', queryParams.unitId.toString());
    if (queryParams.courseId) params = params.set('courseId', queryParams.courseId.toString());
    if (queryParams.questionType) params = params.set('questionType', queryParams.questionType.toString());
    if (queryParams.difficultyLevel) params = params.set('difficultyLevel', queryParams.difficultyLevel.toString());
    if (queryParams.isActive !== undefined) params = params.set('isActive', queryParams.isActive.toString());

    return this.http.get<ApiResponse<PagedResult<QuestionListItem>>>(this.baseUrl, { params })
      .pipe(map(response => response.data!));
  }

  getById(id: number): Observable<QuestionDetails> {
    return this.http.get<ApiResponse<QuestionDetails>>(`${this.baseUrl}/${id}`)
      .pipe(map(response => response.data!));
  }

  create(dto: QuestionUpsertDto): Observable<QuestionDetails> {
    return this.http.post<ApiResponse<QuestionDetails>>(this.baseUrl, dto)
      .pipe(map(response => response.data!));
  }

  update(id: number, dto: QuestionUpsertDto): Observable<QuestionDetails> {
    return this.http.put<ApiResponse<QuestionDetails>>(`${this.baseUrl}/${id}`, dto)
      .pipe(map(response => response.data!));
  }

  delete(id: number): Observable<void> {
    return this.http.delete<ApiResponse<void>>(`${this.baseUrl}/${id}`)
      .pipe(map(() => void 0));
  }

  getLessonLookup(courseId?: number, unitId?: number): Observable<LessonLookup[]> {
    let params = new HttpParams();
    if (courseId) params = params.set('courseId', courseId.toString());
    if (unitId) params = params.set('unitId', unitId.toString());
    return this.http.get<ApiResponse<LessonLookup[]>>(`${this.baseUrl}/lessons/lookup`, { params })
      .pipe(map(response => response.data!));
  }

  getByLessonId(lessonId: number): Observable<QuestionListItem[]> {
    return this.http.get<ApiResponse<QuestionListItem[]>>(`${this.baseUrl}/lessons/${lessonId}`)
      .pipe(map(response => response.data!));
  }
}
