/**
 * System summary with counts for all admin modules
 */
export interface SystemSummary {
  educationalStages: number;
  schoolData: number;
  academicYears: number;
  grades: number;
  sections: number;
  subjects: number;
  financialYears: number;
  permissions: number;
  courses: number;
  schedules: number;
  fees: number;
  evaluationCriteria: number;
  studentPromotions: number;
}

/**
 * API Response wrapper
 */
export interface ApiResponse<T> {
  success: boolean;
  message?: string;
  data?: T;
  errors?: string[];
  correlationId?: string;
}

/**
 * System summary API response type
 */
export type SystemSummaryResponse = ApiResponse<SystemSummary>;

/**
 * Module card display configuration
 */
export interface SystemModule {
  id: string;
  title: string;
  titleKey: string;
  count: number;
  icon: string;
  route?: string;
}
