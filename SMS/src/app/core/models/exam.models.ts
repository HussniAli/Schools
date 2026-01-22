/**
 * Exam Management Models
 */

// Exam List Item
export interface ExamListItem {
  id: number;
  title: string;
  examType: number; // 0 = Offline, 1 = Online
  description?: string;
  courseId: number;
  courseName: string;
  courseNameLocalized?: string; // Localized course name based on Accept-Language header
  academicYearId: number;
  academicYearName: string;
  semesterId: number;
  semesterName: string;
  durationMinutes: number;
  startDate: string;
  endDate: string;
  isPublished: boolean;
  sectionNames: string[];
  sectionNamesLocalized?: string[]; // Localized section names based on Accept-Language header
  createdAt: string;
  createdBy?: string;
}

// Exam Details
export interface ExamDetails {
  id: number;
  courseId: number;
  courseName: string;
  courseNameLocalized?: string; // Localized course name based on Accept-Language header
  academicYearId: number;
  academicYearName: string;
  semesterId: number;
  semesterName: string;
  title: string;
  examType: number; // 0 = Offline, 1 = Online
  description?: string;
  durationMinutes: number;
  startDate: string;
  endDate: string;
  isPublished: boolean;
  sectionIds: number[];
  sections: ExamSection[];
  lessonIds: number[];
  lessons?: ExamLesson[];
  createdAt: string;
  createdBy?: string;
  modifiedAt?: string;
  modifiedBy?: string;
}

// Exam Section
export interface ExamSection {
  sectionId: number;
  sectionNameAr: string;
  sectionNameEn?: string;
  sectionName: string; // Localized section name based on Accept-Language header
  gradeId: number;
  gradeNameAr: string;
  gradeNameEn?: string;
  gradeName: string; // Localized grade name based on Accept-Language header
}

// Exam Lesson
export interface ExamLesson {
  lessonId: number;
  lessonNameAr: string;
  lessonNameEn?: string;
  lessonName: string; // Localized lesson name based on Accept-Language header
  unitId: number;
  unitNameAr: string;
  unitNameEn?: string;
  unitName: string; // Localized unit name based on Accept-Language header
  order: number;
}

// Exam Upsert DTO (for create/update)
export interface ExamUpsertDto {
  courseId: number;
  academicYearId: number;
  semesterId: number;
  title: string;
  examType: number; // 0 = Offline, 1 = Online
  description?: string;
  durationMinutes: number;
  startDate: string;
  endDate: string;
  sectionIds: number[];
  lessonIds: number[];
}

// Section Lookup
export interface SectionLookup {
  id: number;
  nameAr: string;
  nameEn?: string;
  name: string; // Localized name based on Accept-Language header
  gradeId: number;
  gradeNameAr: string;
  gradeNameEn?: string;
  gradeName: string; // Localized grade name based on Accept-Language header
}

// Exam Query Params
export interface ExamQueryParams {
  pageNumber?: number;
  pageSize?: number;
  searchTerm?: string;
  sortBy?: string;
  sortOrder?: 'asc' | 'desc';
  courseId?: number;
  gradeId?: number;
  sectionId?: number;
  academicYearId?: number;
  semesterId?: number;
  isPublished?: boolean;
}

// Paged Result
export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}
