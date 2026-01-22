export enum AttendanceStatus {
  Present = 1,
  Absent = 2,
  Late = 3,
  Excused = 4
}

export interface AttendanceHeader {
  id: number;
  classId: number;
  className: string;
  semesterId: number;
  semesterName?: string;
  attendanceDate: string;
  teacherId?: number;
  teacherName?: string;
  notes?: string;
  details: AttendanceDetail[];
}

export interface AttendanceDetail {
  id: number;
  studentId: number;
  studentName: string;
  status: AttendanceStatus;
  notes?: string;
}

export interface CreateAttendance {
  classId: number;
  semesterId: number;
  attendanceDate: string;
  teacherId?: number;
  notes?: string;
  details: CreateAttendanceDetail[];
}

export interface CreateAttendanceDetail {
  studentId: number;
  status: AttendanceStatus;
  notes?: string;
}

export interface StudentAttendanceStatistics {
  studentId: number;
  studentName: string;
  studentNumber: string;
  absentCount: number;
  lateCount: number;
  presentCount: number;
  excusedCount: number;
  totalDays: number;
}
