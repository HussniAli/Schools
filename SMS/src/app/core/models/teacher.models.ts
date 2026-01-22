export interface TeacherListItem {
  id: number;
  employeeNumber: string;
  fullName: string;
  email?: string;
  phoneNumber?: string;
  specialization?: string;
  hireDate?: string;
  qualifications?: string;
  isActive: boolean;
}

export interface TeacherDetails {
  id: number;
  userId: string;
  employeeNumber: string;
  firstName: string;
  middleName?: string;
  lastName: string;
  fullName: string;
  dateOfBirth?: string;
  address?: string;
  specialization?: string;
  hireDate?: string;
  qualifications?: string;
  email?: string;
  phoneNumber?: string;
  profilePicture?: string;
  createdAt: string;
  createdBy?: string;
  modifiedAt?: string;
  modifiedBy?: string;
}

export interface TeacherUpsert {
  id?: number;
  firstName: string;
  middleName?: string;
  lastName: string;
  dateOfBirth?: string;
  address?: string;
  employeeNumber: string;
  specialization?: string;
  hireDate?: string;
  qualifications?: string;
  email?: string;
  phoneNumber?: string;
}

export interface TeacherLookup {
  id: number;
  employeeNumber: string;
  fullName: string;
}

export interface PaginationParams {
  pageNumber: number;
  pageSize: number;
  searchTerm?: string;
  sortBy?: string;
  sortDescending?: boolean;
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}
