// Financial Dashboard Models

export interface FinancialStatistics {
  totalRevenue: number;
  totalPendingPayments: number;
  totalCompletedPayments: number;
  outstandingBalance: number;
  numberOfPayments: number;
  numberOfPendingInstallments: number;
  averagePaymentAmount: number;
  collectionRate: number; // Percentage
}

export interface MonthlyRevenue {
  month: number;
  monthName: string;
  revenue: number;
  paymentsCount: number;
}

export interface PaymentMethodBreakdown {
  paymentMethod: string;
  amount: number;
  count: number;
  percentage: number;
}

export interface FeeTypeRevenue {
  feeTypeName: string;
  feeTypeId: number;
  revenue: number;
  percentage: number;
}

export interface RecentPaymentSummary {
  id: number;
  studentName: string;
  studentNumber: string;
  amount: number;
  paymentDate: string;
  paymentMethod?: string;
  feePlanName?: string;
}

export interface FinancialDashboardData {
  academicYearId: number;
  academicYearName: string;
  statistics: FinancialStatistics;
  monthlyRevenue: MonthlyRevenue[];
  paymentMethodBreakdown: PaymentMethodBreakdown[];
  feeTypeRevenue: FeeTypeRevenue[];
  recentPayments: RecentPaymentSummary[];
}

export interface FinancialDashboardQuery {
  academicYearId?: number;
  fromDate?: string;
  toDate?: string;
}
