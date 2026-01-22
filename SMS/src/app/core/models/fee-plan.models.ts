// Fee Plan Models for Student Fee Plans Management

export enum FeePlanStatus {
  PENDING = 1,    // معلق
  PAID = 2,       // مدفوع
  OVERDUE = 3     // متأخر
}

export interface FeePlanItemDto {
  id: number;
  feeId: number;
  feeNameAr: string;
  feeNameEn: string;
  amount: number;
}

export interface FeePlanInstallmentDto {
  id: number;
  number: number;
  dueDate: string;
  amount: number;
  status: FeePlanStatus;
  statusName: string;
}

export interface FeePlanListDto {
  id: number;
  studentId: number;
  studentName: string;
  studentNumber: string;
  academicYearId: number;
  academicYearName: string;
  totalAmount: number;
  discountAmount: number;
  netAmount: number;
  installmentsCount: number;
  firstDueDate: string;
  createdAt: string;
}

export interface FeePlanDetailsDto extends FeePlanListDto {
  feePlanItems: FeePlanItemDto[];
  installments: FeePlanInstallmentDto[];
}

export interface CreateFeePlanItemDto {
  feeId: number;
  amount: number;
}

export interface CreateFeePlanDto {
  studentId: number;
  academicYearId: number;
  feeItems: CreateFeePlanItemDto[]; // Backend expects "FeeItems" but JSON serialization handles case-insensitive
  discountAmount: number;
  installmentsCount: number;
  firstDueDate: string; // ISO date string (will be converted to DateTime on backend)
}

export interface UpdateFeePlanDto extends CreateFeePlanDto {
  id: number;
}
