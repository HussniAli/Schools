import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpErrorResponse, HttpParams } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, map } from 'rxjs/operators';
import { API_CONFIG } from '../config/api.config';
import {
  FeeListDto,
  FeeDetailsDto,
  CreateFeeDto,
  UpdateFeeDto,
  FeeLookupDto,
  PagedResult,
  PaginationParams,
  ApiResponse
} from '../models/fee.models';

@Injectable({
  providedIn: 'root'
})
export class FeeService {
  private http = inject(HttpClient);
  private readonly baseUrl = `${API_CONFIG.baseUrl}/fees`;

  /**
   * Get all fees with pagination, search, and sorting
   */
  getAll(params: PaginationParams): Observable<PagedResult<FeeListDto>> {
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

    return this.http.get<ApiResponse<PagedResult<FeeListDto>>>(this.baseUrl, { params: httpParams }).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Get fee by ID
   */
  getById(id: number): Observable<FeeDetailsDto> {
    return this.http.get<ApiResponse<FeeDetailsDto>>(`${this.baseUrl}/${id}`).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Create a new fee
   */
  create(dto: CreateFeeDto): Observable<FeeDetailsDto> {
    return this.http.post<ApiResponse<FeeDetailsDto>>(this.baseUrl, dto).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Update an existing fee
   */
  update(id: number, dto: UpdateFeeDto): Observable<FeeDetailsDto> {
    return this.http.put<ApiResponse<FeeDetailsDto>>(`${this.baseUrl}/${id}`, dto).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Delete a fee
   */
  delete(id: number): Observable<void> {
    return this.http.delete<ApiResponse<void>>(`${this.baseUrl}/${id}`).pipe(
      map(() => void 0),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Get fees lookup (for dropdowns)
   */
  getLookup(): Observable<FeeLookupDto[]> {
    return this.http.get<ApiResponse<FeeLookupDto[]>>(`${this.baseUrl}/lookup`).pipe(
      map(response => response.data || []),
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
