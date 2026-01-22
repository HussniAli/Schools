import { Component, OnInit, signal, inject, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { AuthService } from '../../../core/services/auth.service';
import { ScheduleService } from '../../../core/services/schedule.service';
import { ToastService } from '../../../shared/services/toast.service';
import { 
  DisplayScheduleStageDto,
  DisplayTimetableDto 
} from '../../../core/models/schedule.models';

@Component({
  selector: 'app-teacher-schedule',
  standalone: true,
  imports: [CommonModule, TranslateModule],
  templateUrl: './teacher-schedule.component.html',
  })
export class TeacherScheduleComponent implements OnInit {
  private authService = inject(AuthService);
  private scheduleService = inject(ScheduleService);
  private toastService = inject(ToastService);
  private translateService = inject(TranslateService);

  // State signals
  loading = signal(false);
  teacherId = signal<number | null>(null);
  teacherName = signal<string>('');
  
  // Schedule data for display (list of schedules by stage)
  stageSchedules = signal<DisplayScheduleStageDto[]>([]);
  selectedStageId = signal<number | null>(null);
  
  // Computed value for current date
  currentDate = computed(() => {
    const now = new Date();
    return new Intl.DateTimeFormat('ar-EG', {
      weekday: 'long',
      year: 'numeric',
      month: 'long',
      day: 'numeric'
    }).format(now);
  });

  // Computed value for today's day of week (0 = Sunday)
  todayDayOfWeek = computed(() => new Date().getDay());

  ngOnInit(): void {
    this.loadTeacherInfo();
    this.loadSchedule();
  }

  private loadTeacherInfo(): void {
    const user = this.authService.getCurrentUser();
    if (user) {
      this.teacherName.set(user.fullName || 'المعلم');
      this.teacherId.set(user.teacherId || null);
    }
  }

  private loadSchedule(): void {
    this.loading.set(true);
    this.stageSchedules.set([]);
    
    // Use the teacher-specific endpoint - it will automatically use current semester from school info
    this.scheduleService.getMySchedule().subscribe({
      next: (scheduleData) => {
        this.stageSchedules.set(scheduleData);
        this.loading.set(false);
        
        // Auto-select first stage if available
        if (scheduleData && scheduleData.length > 0) {
          this.selectedStageId.set(scheduleData[0].stageId);
        }
        
        if (!scheduleData || scheduleData.length === 0) {
          this.toastService.info(
            this.translateService.instant('schedule.noScheduleFound')
          );
        }
      },
      error: (err) => {
        console.error('Failed to load teacher schedule:', err);
        const errorMessage = err.error?.message || this.translateService.instant('schedule.loadError');
        this.toastService.error(errorMessage);
        this.loading.set(false);
      }
    });
  }

  onRefresh(): void {
    this.loadSchedule();
  }

  selectStage(stageId: number): void {
    this.selectedStageId.set(stageId);
  }

  getSelectedStage(): DisplayScheduleStageDto | null {
    const stageId = this.selectedStageId();
    if (!stageId) return null;
    
    return this.stageSchedules().find(s => s.stageId === stageId) || null;
  }

  formatTime(timeStr: string): string {
    // Convert "HH:mm:ss" to "HH:mm"
    if (!timeStr) return '';
    return timeStr.substring(0, 5);
  }

  /**
   * Get schedule grid data for table display
   * Returns array of day rows with period columns
   */
  getScheduleGrid(stageSchedule: DisplayScheduleStageDto): Array<{
    day: string;
    dayOfWeek: number;
    periods: Array<DisplayTimetableDto>;
  }> {
    if (!stageSchedule?.schedule?.scheduleDays || stageSchedule.schedule.scheduleDays.length === 0) {
      return [];
    }

    return stageSchedule.schedule.scheduleDays.map(day => ({
      day: day.day,
      dayOfWeek: day.timetable.length > 0 ? day.timetable[0].dayOfWeek : 0,
      periods: day.timetable
    }));
  }

  /**
   * Check if a day is today
   */
  isToday(dayOfWeek: number): boolean {
    return dayOfWeek === this.todayDayOfWeek();
  }

  /**
   * Check if a class belongs to the current teacher
   */
  isMyClass(period: DisplayTimetableDto): boolean {
    const currentTeacherId = this.teacherId();
    return period.teacherId !== null && 
           period.teacherId !== undefined && 
           currentTeacherId !== null && 
           period.teacherId === currentTeacherId;
  }

  /**
   * Get today's schedule for quick view (only teacher's classes)
   */
  getTodaySchedule(): DisplayTimetableDto[] {
    const today = this.todayDayOfWeek();
    const allClasses: DisplayTimetableDto[] = [];

    this.stageSchedules().forEach(stageSchedule => {
      if (stageSchedule.schedule?.scheduleDays) {
        const todaySchedule = stageSchedule.schedule.scheduleDays.find(d => 
          d.timetable.some(t => t.dayOfWeek === today)
        );
        if (todaySchedule) {
          // Only add teacher's own classes
          const myClasses = todaySchedule.timetable.filter(t => this.isMyClass(t));
          allClasses.push(...myClasses);
        }
      }
    });
    
    return allClasses.sort((a, b) => a.periodNo - b.periodNo);
  }

  /**
   * Get total number of teacher's classes per week
   */
  getTotalClassesPerWeek(): number {
    return this.stageSchedules().reduce((total, stageSchedule) => {
      if (stageSchedule.schedule?.scheduleDays) {
        const stageTotal = stageSchedule.schedule.scheduleDays.reduce((dayTotal, day) => {
          const myClasses = day.timetable.filter(t => this.isMyClass(t));
          return dayTotal + myClasses.length;
        }, 0);
        return total + stageTotal;
      }
      return total;
    }, 0);
  }

  /**
   * Get unique sections taught by the teacher
   */
  getUniqueSections(): string[] {
    const sections = new Set<string>();
    
    this.stageSchedules().forEach(stageSchedule => {
      if (stageSchedule.schedule?.scheduleDays) {
        stageSchedule.schedule.scheduleDays.forEach(day => {
          day.timetable.forEach(period => {
            if (this.isMyClass(period) && period.sectionName) {
              sections.add(period.sectionName);
            }
          });
        });
      }
    });

    return Array.from(sections);
  }

  /**
   * Get unique courses taught by the teacher
   */
  getUniqueCourses(): string[] {
    const courses = new Set<string>();
    
    this.stageSchedules().forEach(stageSchedule => {
      if (stageSchedule.schedule?.scheduleDays) {
        stageSchedule.schedule.scheduleDays.forEach(day => {
          day.timetable.forEach(period => {
            if (this.isMyClass(period) && period.courseName) {
              courses.add(period.courseName);
            }
          });
        });
      }
    });

    return Array.from(courses);
  }

  /**
   * Print the schedule
   */
  onPrint(): void {
    window.print();
  }

  /**
   * Export schedule to PDF (placeholder for future implementation)
   */
  onExport(): void {
    this.toastService.info('Export functionality coming soon');
  }
}
