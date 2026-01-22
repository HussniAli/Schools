export interface ParentListItem {
  id: number;
  parentNumber: string;
  fullName: string;
  email?: string;
  phoneNumber?: string;
  nationalId?: string;
  genderNameAr?: string;
  photoUrl?: string;
  isActive: boolean;
}

export interface ParentDetails {
  id: number;
  userId: string;
  parentNumber: string;
  firstName: string;
  secondName?: string;
  thirdName?: string;
  fourthName?: string;
  fullName: string;
  genderId?: number;
  genderNameAr?: string;
  genderNameEn?: string;
  nationalityId?: number;
  nationalityNameAr?: string;
  nationalityNameEn?: string;
  nationalId: string;
  address?: string;
  photoUrl?: string;
  email?: string;
  phoneNumber?: string;
  createdAt: string;
  createdBy?: string;
  modifiedAt?: string;
  modifiedBy?: string;
  students?: ParentStudent[];
}

export interface ParentStudent {
  id: number;
  studentId: number;
  studentNumber: string;
  studentFullName: string;
  relationshipType?: string;
  isPrimaryContact: boolean;
}

export interface ParentUpsert {
  id?: number;
  firstName: string;
  secondName?: string;
  thirdName?: string;
  fourthName?: string;
  genderId?: number;
  nationalityId?: number;
  nationalId: string;
  address?: string;
  email?: string;
  phoneNumber?: string;
  studentIds?: number[];
}

export interface ParentLookup {
  id: number;
  parentNumber: string;
  fullName: string;
}

export interface Lookup {
  id: number;
  code: string;
  nameAr: string;
  name: string; // Localized name based on Accept-Language header
  nameEn: string;
  sortOrder: number;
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
