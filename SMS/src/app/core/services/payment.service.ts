import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpErrorResponse, HttpParams } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, map } from 'rxjs/operators';
import { API_CONFIG } from '../config/api.config';
import { ApiResponse } from '../models/api-response.model';
import { PagedResult, PaginationParams } from '../models/fee.models';
import {
  PaymentDto,
  PaymentListDto,
  PaymentDetailsDto,
  CreatePaymentDto
} from '../models/payment.models';

@Injectable({
  providedIn: 'root'
})
export class PaymentService {
  private http = inject(HttpClient);
  private readonly baseUrl = `${API_CONFIG.baseUrl}/payments`;

  /**
   * Get all payments with pagination, search, and sorting
   */
  getAll(params: PaginationParams): Observable<PagedResult<PaymentListDto>> {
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

    return this.http.get<ApiResponse<PagedResult<PaymentListDto>>>(this.baseUrl, { params: httpParams }).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Get payment by ID
   */
  getById(id: number): Observable<PaymentDetailsDto> {
    return this.http.get<ApiResponse<PaymentDetailsDto>>(`${this.baseUrl}/${id}`).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Get payments by installment ID
   */
  getByInstallmentId(installmentId: number): Observable<PaymentDto[]> {
    return this.http.get<ApiResponse<PaymentDto[]>>(`${this.baseUrl}/installment/${installmentId}`).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Get payments by student ID and academic year ID
   */
  getByStudentAndAcademicYear(studentId: number, academicYearId: number): Observable<PaymentDto[]> {
    return this.http.get<ApiResponse<PaymentDto[]>>(
      `${this.baseUrl}/student/${studentId}/academic-year/${academicYearId}`
    ).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Create a new payment
   */
  create(dto: CreatePaymentDto): Observable<PaymentDetailsDto> {
    return this.http.post<ApiResponse<PaymentDetailsDto>>(this.baseUrl, dto).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Delete a payment
   */
  delete(id: number): Observable<void> {
    return this.http.delete<ApiResponse<void>>(`${this.baseUrl}/${id}`).pipe(
      map(() => void 0),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Download payment receipt PDF
   */
  downloadPdf(id: number, language?: string): Observable<Blob> {
    const params: { [key: string]: string } = {};
    if (language) {
      params['lang'] = language;
    }
    
    return this.http.get(`${this.baseUrl}/${id}/pdf`, {
      params,
      responseType: 'blob'
    }).pipe(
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
