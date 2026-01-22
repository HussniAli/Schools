export interface AdminUserListItem {
  id: string;
  fullName: string;
  email: string;
  phoneNumber?: string;
  createdAt: string;
  isActive: boolean;
}

export interface AdminUserDetails {
  id: string;
  firstName: string;
  middleName?: string;
  lastName: string;
  fullName: string;
  dateOfBirth?: string;
  address?: string;
  email: string;
  phoneNumber?: string;
  profilePicture?: string;
  preferredLanguage: string;
  createdAt: string;
  createdBy?: string;
  modifiedAt?: string;
  modifiedBy?: string;
  isDeleted: boolean;
}

export interface AdminUserUpsert {
  id?: string;
  firstName: string;
  middleName?: string;
  lastName: string;
  dateOfBirth?: string;
  address?: string;
  email: string;
  phoneNumber?: string;
  password?: string;
  preferredLanguage?: string;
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
