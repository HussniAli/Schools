// Auth DTOs matching backend structure

export interface LoginRequest {
  emailOrUsername: string;
  password: string;
}

export interface LoginResponse {
  accessToken: string;
  refreshToken: string;
  expiresAt: string; // ISO date string
  user: UserInfo;
}

export interface UserInfo {
  id: string;
  email: string;
  fullName: string;
  firstName: string;
  lastName: string;
  phoneNumber?: string;
  profilePicture?: string;
  roles: string[];
  preferredLanguage: string;
  studentId?: number;
  teacherId?: number;
}

export interface RefreshTokenRequest {
  refreshToken: string;
}

export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data?: T;
  errors?: string[];
  correlationId?: string;
}
