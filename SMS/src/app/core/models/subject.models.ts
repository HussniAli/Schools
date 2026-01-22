// Subject Models for Subjects Management

export enum SubjectType {
  Scientific = 1,  // علمية
  Literary = 2     // أدبية
}

export interface SubjectListDto {
  id: number;
  code: string;                    // الرقم
  nameAr: string;                  // اسم المادة بالعربي
  nameEn: string;                  // اسم المادة بالانجليزي
  name?: string;                   // Localized name based on Accept-Language header
  shortName: string;                // الاختصار بالعربي
  subjectType: SubjectType;        // نوع المادة
  subjectTypeName: string;          // نوع المادة (عرض)
  subSubjectsCount: number;         // عدد المواد الفرعية
  isActive: boolean;
  createdDate: string;
}

export interface SubjectDetailsDto extends SubjectListDto {
  descriptionEn?: string;
  descriptionAr?: string;
}

export interface CreateSubjectDto {
  code: string;                    // الرقم
  nameAr: string;                  // اسم المادة بالعربي
  nameEn: string;                  // اسم المادة بالانجليزي
  shortName: string;               // الاختصار بالعربي
  subjectType: SubjectType;        // علمية / أدبية
  subSubjectsCount: number;        // عدد المواد الفرعية
  isActive: boolean;
  descriptionEn?: string;
  descriptionAr?: string;
}

export interface UpdateSubjectDto extends CreateSubjectDto {
  id: number;
}

export interface SubjectLookupDto {
  id: number;
  code: string;
  nameAr: string;
  nameEn: string;
  name: string; // Localized name based on Accept-Language header
  shortName: string;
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
