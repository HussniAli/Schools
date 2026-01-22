// Schedule Models

export interface DisplayScheduleDto {
  scheduleDays: DisplayScheduleDayDto[];
  // Backend uses ScheduleDays (capital S), but JSON serialization converts to camelCase
}

export interface DisplayScheduleDayDto {
  day: string;
  timetable: DisplayTimetableDto[];
}

export interface DisplayTimetableDto {
  id: number;
  dayOfWeek: number;
  periodNo: number;
  fromTime: string; // TimeOnly format "HH:mm:ss"
  toTime: string; // TimeOnly format "HH:mm:ss"
  sectionId?: number;
  teacherId?: number;
  semesterId: number;
  courseId?: number;
  courseName: string;
  teacherName: string;
  sectionName: string;
}

export interface ScheduleUpsertDto {
  timetableId: number;
  sectionId?: number | null;
  teacherId?: number | null;
  semesterId: number;
  courseId?: number | null;
}

export interface AddEditScheduleRequestDto {
  schedules: ScheduleUpsertDto[];
}

export interface SectionScheduleDto {
  sectionId: number;
  sectionName: string;
  gradeName: string;
  schedule: DisplayScheduleDto;
}

export interface DisplayScheduleStageDto {
  stageId: number;
  stageName: string;
  schedule: DisplayScheduleDto;
}
