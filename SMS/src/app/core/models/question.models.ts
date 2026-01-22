/**
 * Question Management Models
 */

export enum QuestionType {
  MCQ = 1,
  TrueFalse = 2,
  Essay = 3
}

export enum DifficultyLevel {
  Easy = 1,
  Medium = 2,
  Hard = 3
}

// Question List Item
export interface QuestionListItem {
  id: number;
  lessonId: number;
  lessonName: string;
  lessonNameLocalized?: string;
  questionText: string;
  questionType: QuestionType;
  questionTypeName: string;
  defaultMark: number;
  difficultyLevel: DifficultyLevel;
  difficultyLevelName: string;
  isActive: boolean;
  optionsCount: number;
  createdAt: string;
  createdBy?: string;
}

// Question Details
export interface QuestionDetails {
  id: number;
  lessonId: number;
  lessonName: string;
  lessonNameLocalized?: string;
  unitId: number;
  unitName: string;
  unitNameLocalized?: string;
  courseId: number;
  courseName: string;
  courseNameLocalized?: string;
  questionText: string;
  questionType: QuestionType;
  questionTypeName: string;
  defaultMark: number;
  difficultyLevel: DifficultyLevel;
  difficultyLevelName: string;
  isActive: boolean;
  options: QuestionOption[];
  createdAt: string;
  createdBy?: string;
  modifiedAt?: string;
  modifiedBy?: string;
}

// Question Upsert DTO
export interface QuestionUpsertDto {
  lessonId: number;
  questionText: string;
  questionType: QuestionType;
  defaultMark: number;
  difficultyLevel: DifficultyLevel;
  isActive: boolean;
  options: QuestionOptionUpsert[];
}

// Question Option
export interface QuestionOption {
  id: number;
  optionText: string;
  order: number;
  isCorrect: boolean;
}

// Question Option Upsert
export interface QuestionOptionUpsert {
  id?: number; // Null for new options
  optionText: string;
  order: number;
  isCorrect: boolean;
}

// Question Query Params
export interface QuestionQueryParams {
  pageNumber?: number;
  pageSize?: number;
  searchTerm?: string;
  sortBy?: string;
  sortOrder?: 'asc' | 'desc';
  lessonId?: number;
  unitId?: number;
  courseId?: number;
  questionType?: QuestionType;
  difficultyLevel?: DifficultyLevel;
  isActive?: boolean;
}

// Lesson Lookup
export interface LessonLookup {
  id: number;
  nameAr: string;
  nameEn?: string;
  name: string;
  unitId: number;
  unitNameAr: string;
  unitNameEn?: string;
  unitName: string;
  courseId: number;
  courseNameAr: string;
  courseNameEn?: string;
  courseName: string;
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
