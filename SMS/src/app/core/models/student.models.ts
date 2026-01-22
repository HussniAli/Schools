export interface StudentListItem {
  id: number;
  studentNumber: string;
  fullName: string;
  email?: string;
  phoneNumber?: string;
  nationalId?: string;
  genderNameAr?: string;
  genderNameEn?: string;
  genderName?: string; // Localized gender name based on Accept-Language header
  schoolName?: string;
  schoolNameLocalized?: string; // Localized school name based on Accept-Language header
  gradeNameAr?: string;
  gradeNameEn?: string;
  gradeName?: string; // Localized grade name based on Accept-Language header
  sectionNameAr?: string;
  sectionNameEn?: string;
  sectionName?: string; // Localized section name based on Accept-Language header
  enrollmentDate?: string;
  photoUrl?: string;
  isActive: boolean;
  absentCount?: number;
  lateCount?: number;
  attendanceCount?: number; // Total number of attendance records
}

export interface StudentSection {
  id: number;
  studentId: number;
  schoolId: number;
  schoolName?: string;
  academicYearId: number;
  academicYearName?: string;
  semesterId?: number;
  semesterName?: string;
  stageId: number;
  stageNameAr?: string;
  stageNameEn?: string;
  gradeId: number;
  gradeNameAr?: string;
  gradeNameEn?: string;
  sectionId: number;
  sectionNameAr?: string;
  sectionNameEn?: string;
  seatNumber?: string;
  enrollmentDate: string;
  isActive: boolean;
}

export interface StudentSectionUpsert {
  id?: number;
  studentId: number;
  schoolId: number;
  academicYearId: number;
  semesterId?: number;
  stageId: number;
  gradeId: number;
  sectionId: number;
  seatNumber?: string;
  enrollmentDate: string;
  isActive: boolean;
}

export interface StudentDetails {
  id: number;
  userId: string;
  studentNumber: string;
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
  religionId?: number;
  religionNameAr?: string;
  religionNameEn?: string;
  nationalId: string;
  birthDate?: string;
  birthPlace?: string;
  idNumber?: string;
  idIssueDate?: string;
  idExpireDate?: string;
  idIssuePlace?: string;
  district?: string;
  street?: string;
  building?: string;
  apartment?: string;
  studentResidenceId?: number;
  studentResidenceNameAr?: string;
  studentResidenceNameEn?: string;
  emergencyName?: string;
  emergencyRelation?: string;
  emergencyPhone?: string;
  emergencyAddress?: string;
  activeStudentSection?: StudentSection;
  studentSections?: StudentSection[];
  // Backward compatibility fields (from active section)
  schoolId?: number;
  schoolName?: string;
  academicYearId?: number;
  academicYearName?: string;
  semesterId?: number;
  semesterName?: string;
  stageId?: number;
  stageNameAr?: string;
  stageNameEn?: string;
  gradeId?: number;
  gradeNameAr?: string;
  gradeNameEn?: string;
  sectionId?: number;
  sectionNameAr?: string;
  sectionNameEn?: string;
  seatNumber?: string;
  enrollmentDate?: string;
  photoUrl?: string;
  email?: string;
  phoneNumber?: string;
  createdAt: string;
  createdBy?: string;
  modifiedAt?: string;
  modifiedBy?: string;
}

export interface StudentUpsert {
  id?: number;
  firstName: string;
  secondName?: string;
  thirdName?: string;
  fourthName?: string;
  genderId?: number;
  nationalityId?: number;
  religionId?: number;
  nationalId: string;
  birthDate?: string;
  birthPlace?: string;
  idNumber?: string;
  idIssueDate?: string;
  idExpireDate?: string;
  idIssuePlace?: string;
  district?: string;
  street?: string;
  building?: string;
  apartment?: string;
  studentResidenceId?: number;
  emergencyName: string;
  emergencyRelation: string;
  emergencyPhone: string;
  emergencyAddress?: string;
  studentSection?: StudentSectionUpsert;
  email?: string;
  phoneNumber?: string;
}

export interface StudentLookup {
  id: number;
  studentNumber: string;
  fullName: string;
}

export interface Lookup {
  id: number;
  code: string;
  nameAr: string;
  nameEn: string;
  name: string; // Localized name based on Accept-Language header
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
