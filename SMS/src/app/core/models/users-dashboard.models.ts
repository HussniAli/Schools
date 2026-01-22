export interface UsersSummary {
  parents: number;
  teachers: number;
  students: number;
  admins: number;
  managers: number;
  counselors: number;
}

export interface ApiResponse<T> {
  success: boolean;
  message?: string;
  data?: T;
  errors?: string[];
  correlationId?: string;
}

export type UsersSummaryResponse = ApiResponse<UsersSummary>;

export interface DashboardTile {
  id: string;
  titleKey: string;
  titleAr: string;
  titleEn: string;
  count: number;
  icon: string;
  color: string;
  bgColor: string;
  route?: string;
}
