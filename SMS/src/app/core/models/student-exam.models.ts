/**
 * Student Exam Models
 */

import { QuestionType, QuestionOption } from './question.models';

export enum ExamStatus {
  Started = 1,
  Submitted = 2,
  Graded = 3
}

// Student Exam Attempt
export interface StudentExamAttempt {
  id: number;
  examId: number;
  examTitle: string;
  studentId: number;
  studentName: string;
  startTime: string;
  endTime?: string;
  submittedAt?: string;
  gradedAt?: string;
  status: ExamStatus;
  statusName: string;
  totalMark: number;
  obtainedMark: number;
  percentage: number;
  gradedBy?: string;
  notes?: string;
  answers: StudentExamAnswer[];
}

// Student Exam Answer
export interface StudentExamAnswer {
  id: number;
  studentExamAttemptId: number;
  examQuestionId: number;
  questionId: number;
  questionText: string;
  questionType: QuestionType;
  questionTypeName: string;
  questionOrder: number;
  questionMark: number;
  isRequired: boolean;
  selectedOptionId?: number;
  selectedOptionText?: string;
  answerText?: string;
  isCorrect?: boolean;
  obtainedMark: number;
  isGraded: boolean;
  gradingNotes?: string;
  options: QuestionOption[];
}

// Exam Taking DTO
export interface ExamTaking {
  examId: number;
  examTitle: string;
  description?: string;
  durationMinutes: number;
  startDate: string;
  endDate: string;
  totalMark: number;
  questionsCount: number;
  examType: number; // 0=Offline, 1=Online
  questions: ExamQuestionForTaking[];
  currentAttempt?: StudentExamAttempt;
}

// Exam Question For Taking
export interface ExamQuestionForTaking {
  examQuestionId: number;
  questionId: number;
  questionText: string;
  questionType: QuestionType;
  questionTypeName: string;
  questionMark: number;
  questionOrder: number;
  isRequired: boolean;
  options: QuestionOption[];
  selectedOptionId?: number;
  answerText?: string;
  hasAnswer: boolean;
}

// Student Answer Item
export interface StudentAnswerItem {
  examQuestionId: number;
  selectedOptionId?: number;
  answerText?: string;
}

// Submit Exam Answers DTO
export interface SubmitExamAnswersDto {
  studentExamAttemptId: number;
  answers: StudentAnswerItem[];
}

// Grade Essay Answer DTO
export interface GradeEssayAnswerDto {
  studentExamAnswerId: number;
  obtainedMark: number;
  gradingNotes?: string;
}

// Student Exam Result List Item
export interface StudentExamResultListItem {
  id: number;
  examId: number;
  examTitle: string;
  courseId: number;
  courseName: string;
  courseNameLocalized?: string;
  startTime: string;
  submittedAt?: string;
  gradedAt?: string;
  status: ExamStatus;
  statusName: string;
  totalMark: number;
  obtainedMark: number;
  percentage: number;
}
