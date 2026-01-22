/**
 * Exam Question Management Models
 */

import { QuestionType, QuestionOption } from './question.models';

// Exam Question
export interface ExamQuestion {
  id: number;
  examId: number;
  questionId: number;
  questionText: string;
  questionType: QuestionType;
  questionTypeName: string;
  questionMark: number;
  defaultMark: number;
  questionOrder: number;
  isRequired: boolean;
  difficultyLevel: number;
  difficultyLevelName: string;
  lessonId: number;
  lessonName: string;
  lessonNameLocalized?: string;
  options: QuestionOption[];
}

// Exam Questions List
export interface ExamQuestionsList {
  examId: number;
  examTitle: string;
  totalMark: number;
  questionsCount: number;
  questions: ExamQuestion[];
}

// Available Question
export interface AvailableQuestion {
  id: number;
  questionText: string;
  questionType: QuestionType;
  questionTypeName: string;
  defaultMark: number;
  difficultyLevel: number;
  difficultyLevelName: string;
  lessonId: number;
  lessonName: string;
  lessonNameLocalized?: string;
  unitId: number;
  unitName: string;
  unitNameLocalized?: string;
  isActive: boolean;
  isAlreadyInExam: boolean;
  examQuestionId?: number;
}

// Add Exam Questions DTO
export interface AddExamQuestionsDto {
  examId: number;
  questions: ExamQuestionItem[];
}

// Exam Question Item
export interface ExamQuestionItem {
  questionId: number;
  questionMark: number;
  questionOrder: number;
  isRequired: boolean;
}

// Update Exam Question DTO
export interface UpdateExamQuestionDto {
  questionMark: number;
  questionOrder: number;
  isRequired: boolean;
}
