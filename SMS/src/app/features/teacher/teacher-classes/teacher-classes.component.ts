import { Component, OnInit, signal, inject, computed, effect } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { ScheduleService } from '../../../core/services/schedule.service';
import { ToastService } from '../../../shared/services/toast.service';
import { 
  AcademicStructureTreeDto,
  StageTreeItemDto,
  GradeTreeItemDto,
  SectionTreeItemDto 
} from '../../../core/models/academic-structure.models';
import { StudentListItem } from '../../../core/models/student.models';
import { DisplayScheduleDto } from '../../../core/models/schedule.models';

@Component({
  selector: 'app-teacher-classes',
  standalone: true,
  imports: [CommonModule, TranslateModule],
  templateUrl: './teacher-classes.component.html',
  })
export class TeacherClassesComponent implements OnInit {
  private scheduleService = inject(ScheduleService);
  private toastService = inject(ToastService);
  private translateService = inject(TranslateService);

  // State signals
  loading = signal(false);
  classesData = signal<AcademicStructureTreeDto>({ stages: [] });
  selectedStage = signal<StageTreeItemDto | null>(null);
  selectedGrade = signal<GradeTreeItemDto | null>(null);
  selectedSection = signal<SectionTreeItemDto | null>(null);
  
  // Active tab
  activeTab = signal<'students' | 'schedule' | 'exams' | 'homework'>('students');
  
  // Students data
  students = signal<StudentListItem[]>([]);
  loadingStudents = signal(false);
  
  // Schedule data
  schedule = signal<DisplayScheduleDto | null>(null);
  loadingSchedule = signal(false);
  
  // Computed values
  totalStages = computed(() => this.classesData().stages.length);
  totalGrades = computed(() => this.classesData().stages.reduce((total, stage) => 
    total + stage.grades.length, 0));
  totalSections = computed(() => this.classesData().stages.reduce((total, stage) => 
    total + stage.grades.reduce((gradeTotal, grade) => 
      gradeTotal + grade.sections.length, 0), 0));

  constructor() {
    // Load data when section/tab changes
    effect(() => {
      const section = this.selectedSection();
      const tab = this.activeTab();
      
      if (section) {
        if (tab === 'students') {
          this.loadStudents();
        } else if (tab === 'schedule') {
          this.loadSchedule();
        }
      }
    });
  }

  ngOnInit(): void {
    this.loadClasses();
  }

  private loadClasses(): void {
    this.loading.set(true);
    
    this.scheduleService.getMyClassSections().subscribe({
      next: (data) => {
        this.classesData.set(data);
        this.loading.set(false);
        
        if (!data.stages || data.stages.length === 0) {
          this.toastService.info(
            this.translateService.instant('teacher.noClassesFound')
          );
        }
      },
      error: (err) => {
        console.error('Failed to load teacher classes:', err);
        const errorMessage = err.error?.message || 
          this.translateService.instant('teacher.loadClassesError');
        this.toastService.error(errorMessage);
        this.loading.set(false);
      }
    });
  }

  onRefresh(): void {
    this.loadClasses();
  }

  onStageClick(stage: StageTreeItemDto): void {
    this.selectedStage.set(stage);
    this.selectedGrade.set(null);
    this.selectedSection.set(null);
  }

  onGradeClick(grade: GradeTreeItemDto): void {
    this.selectedGrade.set(grade);
    this.selectedSection.set(null);
  }

  onSectionClick(section: SectionTreeItemDto): void {
    this.selectedSection.set(section);
    // Reset to first tab when selecting a new section
    this.activeTab.set('students');
  }

  setActiveTab(tab: 'students' | 'schedule' | 'exams' | 'homework'): void {
    this.activeTab.set(tab);
  }

  getSectionTitle(): string {
    if (this.selectedSection() && this.selectedGrade()) {
      return `${this.selectedGrade()?.name || this.selectedGrade()?.nameAr} - ${this.selectedSection()?.name || this.selectedSection()?.nameAr}`;
    }
    return '';
  }

  private loadStudents(): void {
    const section = this.selectedSection();
    if (!section || !section.id) {
      this.students.set([]);
      return;
    }

    this.loadingStudents.set(true);
    this.scheduleService.getSectionStudents(section.id).subscribe({
      next: (students) => {
        this.students.set(students);
        this.loadingStudents.set(false);
      },
      error: (err) => {
        console.error('Failed to load students:', err);
        const errorMessage = err.error?.message || 
          this.translateService.instant('teacher.loadStudentsError');
        this.toastService.error(errorMessage);
        this.students.set([]);
        this.loadingStudents.set(false);
      }
    });
  }

  getPhotoUrl(photoUrl?: string): string {
    if (photoUrl) {
      return photoUrl.startsWith('http') ? photoUrl : `https://localhost:44329${photoUrl}`;
    }
    return '/assets/images/default-avatar.svg';
  }

  private loadSchedule(): void {
    const section = this.selectedSection();
    if (!section || !section.id) {
      this.schedule.set(null);
      return;
    }

    this.loadingSchedule.set(true);
    this.scheduleService.getSectionScheduleForTeacher(section.id).subscribe({
      next: (schedule) => {
        this.schedule.set(schedule);
        this.loadingSchedule.set(false);
      },
      error: (err) => {
        console.error('Failed to load schedule:', err);
        const errorMessage = err.error?.message || 
          this.translateService.instant('teacher.loadScheduleError');
        this.toastService.error(errorMessage);
        this.schedule.set(null);
        this.loadingSchedule.set(false);
      }
    });
  }

  getSchedulePeriods(): number[] {
    if (!this.schedule() || this.schedule()!.scheduleDays.length === 0) {
      return [];
    }
    const maxPeriod = Math.max(...this.schedule()!.scheduleDays.flatMap(day => 
      day.timetable.map(t => t.periodNo)
    ));
    return Array.from({ length: maxPeriod }, (_, i) => i + 1);
  }

  getPeriodTime(periodNo: number): string {
    if (!this.schedule() || this.schedule()!.scheduleDays.length === 0) {
      return '';
    }
    const firstDay = this.schedule()!.scheduleDays[0];
    const period = firstDay.timetable.find(t => t.periodNo === periodNo);
    if (period) {
      return `${period.fromTime.substring(0, 5)} - ${period.toTime.substring(0, 5)}`;
    }
    return '';
  }

  getScheduleForPeriod(day: any, periodNo: number): any {
    return day.timetable.find((t: any) => t.periodNo === periodNo);
  }
}
