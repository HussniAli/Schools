// Fee Models for Fees Management

export enum FeeType {
  Registration = 1,      // رسوم التسجيل
  Monthly = 2,           // رسوم شهرية
  Annual = 3,            // رسوم سنوية
  Exam = 4,              // رسوم امتحانات
  Activity = 5,          // رسوم نشاطات
  Transportation = 6,    // رسوم نقل
  Other = 7              // أخرى
}

export interface FeeListDto {
  id: number;
  nameAr: string;                  // اسم الرسوم بالعربي
  nameEn: string;                  // اسم الرسوم بالانجليزي
  amount: number;                  // المبلغ
  feeType: FeeType;               // نوع الرسوم
  feeTypeName: string;            // نوع الرسوم (عرض)
  isActive: boolean;
  createdDate: string;
}

export interface FeeDetailsDto extends FeeListDto {
}

export interface CreateFeeDto {
  nameAr: string;                  // اسم الرسوم بالعربي
  nameEn: string;                  // اسم الرسوم بالانجليزي
  amount: number;                  // المبلغ
  feeType: FeeType;               // نوع الرسوم
  isActive: boolean;
}

export interface UpdateFeeDto extends CreateFeeDto {
  id: number;
}

export interface FeeLookupDto {
  id: number;
  nameAr: string;
  nameEn: string;
  name: string; // Localized name based on Accept-Language header
  amount: number;
  feeType: FeeType;
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  pageNumber: number;
  page: number;
  pageSize: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

export interface PaginationParams {
  pageNumber: number;
  pageSize: number;
  searchTerm?: string;
  sortBy?: string;
  sortDescending?: boolean;
}

export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data?: T;
  errors?: string[];
}
