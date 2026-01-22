export interface AcademicYearLookup {
  id: number;
  name: string;
}

export interface EducationalStageLookupDto {
  id: number;
  nameAr: string;
  nameEn?: string;
  name: string; // Localized name based on Accept-Language header
  stageOrder: number;
}

export interface EducationalStageListDto {
  id: number;
  academicYearId: number;
  academicYearName: string;
  nameAr: string;
  nameEn?: string;
  stageOrder: number;
  dayStart: string; // TimeOnly format "HH:mm:ss"
  dayEnd: string;
  periodCount: number;
  periodDurationMinutes: number;
  isActive: boolean;
  createdAt: string;
  gradeNumbers: number[];
}

export interface EducationalStageGradeDto {
  id: number;
  gradeNumber: number;
}

export interface EducationalStageWorkingDayDto {
  id: number;
  dayOfWeek: number; // 0-4
}

export interface EducationalStageBreakDto {
  id: number;
  breakNo: number;
  startTime: string;
  endTime: string;
  durationMinutes: number;
}

export interface EducationalStageTimetableDto {
  id: number;
  dayOfWeek: number;
  periodNo: number;
  fromTime: string;
  toTime: string;
}

export interface EducationalStageDetailsDto {
  id: number;
  academicYearId: number;
  academicYearName: string;
  nameAr: string;
  nameEn?: string;
  stageOrder: number;
  dayStart: string;
  dayEnd: string;
  periodCount: number;
  periodDurationMinutes: number;
  isActive: boolean;
  createdAt: string;
  modifiedAt?: string;
  grades: EducationalStageGradeDto[];
  workingDays: EducationalStageWorkingDayDto[];
  breaks: EducationalStageBreakDto[];
  timetable: EducationalStageTimetableDto[];
}

export interface EducationalStageUpsertDto {
  id?: number;
  academicYearId: number;
  nameAr: string;
  nameEn?: string;
  stageOrder: number;
  dayStart: string; // "HH:mm"
  dayEnd: string;
  periodCount: number;
  periodDurationMinutes: number;
  isActive: boolean;
  gradeNumbers?: number[]; // 1-12 (optional, deprecated)
  workingDays: number[]; // 0-4 (Sun-Thu)
  breaks: EducationalStageBreakUpsertDto[];
}

export interface EducationalStageBreakUpsertDto {
  id?: number;
  breakNo: number;
  startTime: string; // "HH:mm"
  endTime: string;
  durationMinutes: number;
}

export interface EducationalStageListQuery {
  page?: number;
  pageSize?: number;
  searchTerm?: string;
  academicYearId?: number;
  sortBy?: string; // NameAr, StageOrder, CreatedAt
  sortDir?: string; // asc, desc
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
