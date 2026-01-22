// Academic Structure Models for Grades & Sections Management

export interface StageDto {
  id: number;
  nameAr: string;
  nameEn?: string;
  sortOrder: number;
  isActive: boolean;
  grades?: GradeDto[];
}

export interface GradeDto {
  id: number;
  stageId: number;
  nameAr: string;
  nameEn?: string;
  sortOrder: number;
  isActive: boolean;
  sections?: SectionDto[];
}

export interface SectionDto {
  id: number;
  gradeId: number;
  nameAr: string;
  nameEn?: string;
  name: string; // Localized name based on Accept-Language header
  buildingName?: string;
  floorNumber: number;
  capacity: number;
  isActive: boolean;
}

// Tree structure for sidebar
export interface AcademicStructureTreeDto {
  stages: StageTreeItemDto[];
}

export interface StageTreeItemDto {
  id: number;
  nameAr: string;
  nameEn?: string;
  name: string; // Localized name based on Accept-Language header
  sortOrder: number;
  isActive: boolean;
  grades: GradeTreeItemDto[];
}

export interface GradeTreeItemDto {
  id: number;
  stageId: number;
  nameAr: string;
  nameEn?: string;
  name: string; // Localized name based on Accept-Language header
  sortOrder: number;
  isActive: boolean;
  sections: SectionTreeItemDto[];
}

export interface SectionTreeItemDto {
  id: number;
  gradeId: number;
  nameAr: string;
  nameEn?: string;
  name: string; // Localized name based on Accept-Language header
  isActive: boolean;
  studentCount?: number;
  capacity?: number;
}

// DTOs for Add/Edit operations
export interface GradeUpsertDto {
  id?: number;
  stageId: number;
  nameAr: string;
  nameEn?: string;
  sortOrder?: number;
  isActive: boolean;
}

export interface SectionUpsertDto {
  id?: number;
  gradeId: number;
  nameAr: string;
  nameEn?: string;
  buildingName?: string;
  floorNumber?: number;
  capacity?: number;
  isActive: boolean;
}

// Response wrapper
export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data?: T;
  errors?: string[];
}
