import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpErrorResponse, HttpParams } from '@angular/common/http';
import { Observable, throwError, of } from 'rxjs';
import { catchError, map, delay } from 'rxjs/operators';
import { API_CONFIG } from '../config/api.config';
import { ApiResponse } from '../models/api-response.model';
import {
  FinancialDashboardData,
  FinancialDashboardQuery,
  FinancialStatistics,
  MonthlyRevenue,
  PaymentMethodBreakdown,
  FeeTypeRevenue,
  RecentPaymentSummary
} from '../models/financial-dashboard.models';

@Injectable({
  providedIn: 'root'
})
export class FinancialDashboardService {
  private http = inject(HttpClient);
  private readonly baseUrl = `${API_CONFIG.baseUrl}/financial-dashboard`;

  /**
   * Get financial dashboard data for a specific academic year
   */
  getDashboardData(query: FinancialDashboardQuery): Observable<FinancialDashboardData> {
    let httpParams = new HttpParams();
    
    if (query.academicYearId) {
      httpParams = httpParams.set('academicYearId', query.academicYearId.toString());
    }

    // Backend DTOs (temporary interface for response mapping)
    interface BackendFinancialDashboardDto {
      academicYearId: number;
      academicYearName: string;
      statistics: {
        totalRevenue: number;
        totalPendingPayments: number;
        totalCompletedPayments: number;
        outstandingBalance: number;
        numberOfPayments: number;
        numberOfPendingInstallments: number;
        averagePaymentAmount: number;
        collectionRate: number;
      };
      monthlyRevenue: Array<{
        month: string;
        monthNumber: number;
        amount: number;
      }>;
      paymentMethodBreakdown: Array<{
        paymentMethod: string;
        amount: number;
        percentage: number;
      }>;
      feeTypeRevenue: Array<{
        feeType: string;
        feeTypeName: string;
        amount: number;
        percentage: number;
      }>;
      recentPayments: Array<{
        id: number;
        studentId: number;
        studentNumber: string;
        studentName: string;
        amount: number;
        paymentDate: string;
        paymentMethod?: string;
      }>;
    }

    return this.http.get<ApiResponse<BackendFinancialDashboardDto>>(this.baseUrl, { params: httpParams }).pipe(
      map(response => this.mapBackendToFrontend(response.data!)),
      catchError((error) => {
        // Fallback to mock data only on network errors or if API is not available
        if (error instanceof HttpErrorResponse && (error.status === 0 || error.status === 404)) {
          console.warn('API endpoint not available, using mock data');
          return this.getMockDashboardData(query);
        }
        return this.handleError(error);
      })
    );
  }

  /**
   * Map backend DTOs to frontend models
   */
  private mapBackendToFrontend(backendData: any): FinancialDashboardData {
    // Fee type enum mapping (matches backend FeeType enum)
    const feeTypeMap: { [key: string]: number } = {
      'Registration': 1,
      'Monthly': 2,
      'Annual': 3,
      'Exam': 4,
      'Activity': 5,
      'Transportation': 6
    };

    // Map monthly revenue
    const monthlyRevenue: MonthlyRevenue[] = backendData.monthlyRevenue.map((mr: any) => ({
      month: mr.monthNumber,
      monthName: mr.month || this.getMonthName(mr.monthNumber),
      revenue: mr.amount,
      paymentsCount: 0 // Backend doesn't provide this, set to 0
    }));

    // Map payment method breakdown
    const paymentMethodBreakdown: PaymentMethodBreakdown[] = backendData.paymentMethodBreakdown.map((pm: any) => ({
      paymentMethod: pm.paymentMethod,
      amount: pm.amount,
      count: 0, // Backend doesn't provide this, set to 0
      percentage: pm.percentage
    }));

    // Map fee type revenue
    const feeTypeRevenue: FeeTypeRevenue[] = backendData.feeTypeRevenue.map((ft: any) => ({
      feeTypeId: feeTypeMap[ft.feeType] || 0,
      feeTypeName: ft.feeTypeName,
      revenue: ft.amount,
      percentage: ft.percentage
    }));

    // Map recent payments
    const recentPayments: RecentPaymentSummary[] = backendData.recentPayments.map((rp: any) => ({
      id: rp.id,
      studentName: rp.studentName,
      studentNumber: rp.studentNumber,
      amount: rp.amount,
      paymentDate: rp.paymentDate,
      paymentMethod: rp.paymentMethod,
      feePlanName: undefined // Backend doesn't provide this
    }));

    return {
      academicYearId: backendData.academicYearId,
      academicYearName: backendData.academicYearName,
      statistics: backendData.statistics,
      monthlyRevenue,
      paymentMethodBreakdown,
      feeTypeRevenue,
      recentPayments
    };
  }

  /**
   * Get month name from month number
   */
  private getMonthName(monthNumber: number): string {
    const monthNames = ['January', 'February', 'March', 'April', 'May', 'June',
      'July', 'August', 'September', 'October', 'November', 'December'];
    return monthNames[monthNumber - 1] || `Month ${monthNumber}`;
  }

  /**
   * Get financial statistics summary
   */
  getStatistics(academicYearId?: number): Observable<FinancialStatistics> {
    let httpParams = new HttpParams();
    if (academicYearId) {
      httpParams = httpParams.set('academicYearId', academicYearId.toString());
    }

    return this.http.get<ApiResponse<FinancialStatistics>>(`${this.baseUrl}/statistics`, { params: httpParams }).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Get monthly revenue breakdown
   */
  getMonthlyRevenue(academicYearId?: number): Observable<MonthlyRevenue[]> {
    let httpParams = new HttpParams();
    if (academicYearId) {
      httpParams = httpParams.set('academicYearId', academicYearId.toString());
    }

    return this.http.get<ApiResponse<MonthlyRevenue[]>>(`${this.baseUrl}/monthly-revenue`, { params: httpParams }).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Get payment method breakdown
   */
  getPaymentMethodBreakdown(academicYearId?: number): Observable<PaymentMethodBreakdown[]> {
    let httpParams = new HttpParams();
    if (academicYearId) {
      httpParams = httpParams.set('academicYearId', academicYearId.toString());
    }

    return this.http.get<ApiResponse<PaymentMethodBreakdown[]>>(`${this.baseUrl}/payment-methods`, { params: httpParams }).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Get fee type revenue breakdown
   */
  getFeeTypeRevenue(academicYearId?: number): Observable<FeeTypeRevenue[]> {
    let httpParams = new HttpParams();
    if (academicYearId) {
      httpParams = httpParams.set('academicYearId', academicYearId.toString());
    }

    return this.http.get<ApiResponse<FeeTypeRevenue[]>>(`${this.baseUrl}/fee-types`, { params: httpParams }).pipe(
      map(response => response.data!),
      catchError((error) => this.handleError(error))
    );
  }

  /**
   * Mock data for development/testing - Remove when API is ready
   */
  private getMockDashboardData(query: FinancialDashboardQuery): Observable<FinancialDashboardData> {
    const mockData: FinancialDashboardData = {
      academicYearId: query.academicYearId || 1,
      academicYearName: '2024-2025',
      statistics: {
        totalRevenue: 1250000,
        totalPendingPayments: 350000,
        totalCompletedPayments: 900000,
        outstandingBalance: 450000,
        numberOfPayments: 542,
        numberOfPendingInstallments: 127,
        averagePaymentAmount: 2305,
        collectionRate: 72.5
      },
      monthlyRevenue: [
        { month: 9, monthName: 'September', revenue: 180000, paymentsCount: 89 },
        { month: 10, monthName: 'October', revenue: 150000, paymentsCount: 67 },
        { month: 11, monthName: 'November', revenue: 140000, paymentsCount: 71 },
        { month: 12, monthName: 'December', revenue: 95000, paymentsCount: 45 },
        { month: 1, monthName: 'January', revenue: 120000, paymentsCount: 58 },
        { month: 2, monthName: 'February', revenue: 110000, paymentsCount: 54 },
        { month: 3, monthName: 'March', revenue: 105000, paymentsCount: 48 },
        { month: 4, monthName: 'April', revenue: 85000, paymentsCount: 42 },
        { month: 5, monthName: 'May', revenue: 78000, paymentsCount: 38 },
        { month: 6, monthName: 'June', revenue: 87000, paymentsCount: 30 }
      ],
      paymentMethodBreakdown: [
        { paymentMethod: 'Cash', amount: 450000, count: 234, percentage: 50 },
        { paymentMethod: 'Bank Transfer', amount: 315000, count: 189, percentage: 35 },
        { paymentMethod: 'Credit Card', amount: 135000, count: 119, percentage: 15 }
      ],
      feeTypeRevenue: [
        { feeTypeId: 1, feeTypeName: 'Registration', revenue: 280000, percentage: 31 },
        { feeTypeId: 2, feeTypeName: 'Monthly', revenue: 450000, percentage: 50 },
        { feeTypeId: 6, feeTypeName: 'Transportation', revenue: 85000, percentage: 9 },
        { feeTypeId: 5, feeTypeName: 'Activity', revenue: 45000, percentage: 5 },
        { feeTypeId: 7, feeTypeName: 'Other', revenue: 40000, percentage: 5 }
      ],
      recentPayments: [
        { id: 1, studentName: 'أحمد محمد علي', studentNumber: 'STD001', amount: 2500, paymentDate: '2024-01-10', paymentMethod: 'Cash', feePlanName: 'Monthly Fee' },
        { id: 2, studentName: 'فاطمة حسن', studentNumber: 'STD002', amount: 3000, paymentDate: '2024-01-10', paymentMethod: 'Bank Transfer', feePlanName: 'Registration' },
        { id: 3, studentName: 'محمد خالد', studentNumber: 'STD003', amount: 2500, paymentDate: '2024-01-09', paymentMethod: 'Credit Card', feePlanName: 'Monthly Fee' },
        { id: 4, studentName: 'سارة أحمد', studentNumber: 'STD004', amount: 1500, paymentDate: '2024-01-09', paymentMethod: 'Cash', feePlanName: 'Transportation' },
        { id: 5, studentName: 'عمر يوسف', studentNumber: 'STD005', amount: 2500, paymentDate: '2024-01-08', paymentMethod: 'Bank Transfer', feePlanName: 'Monthly Fee' },
        { id: 6, studentName: 'ليلى محمود', studentNumber: 'STD006', amount: 3000, paymentDate: '2024-01-08', paymentMethod: 'Cash', feePlanName: 'Registration' },
        { id: 7, studentName: 'يوسف سعيد', studentNumber: 'STD007', amount: 2500, paymentDate: '2024-01-07', paymentMethod: 'Credit Card', feePlanName: 'Monthly Fee' },
        { id: 8, studentName: 'نور الدين', studentNumber: 'STD008', amount: 1800, paymentDate: '2024-01-07', paymentMethod: 'Bank Transfer', feePlanName: 'Activity' }
      ]
    };

    return of(mockData).pipe(delay(500));
  }

  private handleError(error: unknown) {
    if (error instanceof HttpErrorResponse) {
      console.error('Financial Dashboard API Error:', error);
      return throwError(() => error);
    }
    return throwError(() => error);
  }
}
