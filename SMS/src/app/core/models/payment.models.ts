// Payment Models

export interface PaymentDto {
  id: number;
  feePlanInstallmentId: number;
  installmentNumber: number;
  installmentDueDate: string;
  installmentAmount: number;
  amount: number;
  paymentDate: string;
  paymentMethod?: string;
  referenceNumber?: string;
  notes?: string;
  createdAt: string;
  createdBy?: string;
}

export interface PaymentListDto {
  id: number;
  feePlanInstallmentId: number;
  installmentNumber: number;
  studentId: number;
  studentName: string;
  studentNumber: string;
  academicYearId: number;
  academicYearName: string;
  amount: number;
  paymentDate: string;
  paymentMethod?: string;
  referenceNumber?: string;
  createdAt: string;
}

export interface PaymentDetailsDto extends PaymentDto {
  feePlanId: number;
  studentId: number;
  studentName: string;
  studentNumber: string;
  academicYearId: number;
  academicYearName: string;
}

export interface CreatePaymentDto {
  feePlanInstallmentId: number;
  amount: number;
  paymentDate: string; // ISO date string
  paymentMethod?: string;
  referenceNumber?: string;
  notes?: string;
}
