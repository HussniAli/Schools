// DTOs and commands for Academic Years feature

export interface SemesterDto {
  id: number;
  name: string;
  startDate: string;
  endDate: string;
  academicYearId: number;
}

export interface AcademicYearListItemDto {
  id: number;
  name: string;
  startDate: string;
  endDate: string;
  isCurrentYear: boolean;
  semestersCount: number;
}

export interface AcademicYearDetailsDto {
  id: number;
  name: string;
  startDate: string;
  endDate: string;
  isCurrentYear: boolean;
  semesters: SemesterDto[];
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

export type SortBy = 'Name' | 'StartDate' | 'EndDate' | 'IsCurrentYear';
export type SortDir = 'asc' | 'desc';

export interface GetYearsQuery {
  page?: number;
  pageSize?: number;
  searchTerm?: string;
  sortBy?: SortBy;
  sortDir?: SortDir;
  isCurrentYear?: boolean;
}

export interface AddEditAcademicYearCommand {
  id: number;
  name: string;
  startDate: string;
  endDate: string;
  isCurrentYear: boolean;
  semesters: SemesterDto[];
}

export interface ValidationProblemDetails {
  type?: string;
  title?: string;
  status?: number;
  errors?: Record<string, string[]>;
}
