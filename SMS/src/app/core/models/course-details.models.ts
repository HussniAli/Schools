export interface LessonDto {
  id: number;
  nameAr: string;
  nameEn: string;
  order: number;
  isActive: boolean;
}

export interface UnitDto {
  id: number;
  nameAr: string;
  nameEn: string;
  order: number;
  isActive: boolean;
  lessons: LessonDto[];
}

export interface CourseDetailsDto {
  id: number;
  educationalStageId: number;
  educationalStageName: string;
  gradeId: number;
  gradeName: string;
  subjectId: number;
  subjectName: string;
  bookNameAr: string;
  bookNameEn: string;
  evaluationSystem: number | string;
  evaluationSystemName: string;
  behavioralObjectives: number | string;
  behavioralObjectivesName: string;
  numberOfSemesters: number;
  isActive: boolean;
  units: UnitDto[];
}
