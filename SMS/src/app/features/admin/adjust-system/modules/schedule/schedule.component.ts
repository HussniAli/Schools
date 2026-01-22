import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, FormArray, FormControl, ReactiveFormsModule, FormsModule } from '@angular/forms';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { NgSelectModule } from '@ng-select/ng-select';
import { AcademicYearService } from '../../../../../core/services/academic-year.service';
import { EducationalStageService } from '../../../../../core/services/educational-stage.service';
import { GradeService } from '../../../../../core/services/grade.service';
import { AcademicStructureService } from '../../../../../core/services/academic-structure.service';
import { ScheduleService } from '../../../../../core/services/schedule.service';
import { CourseService } from '../../../../../core/services/course.service';
import { TeacherService } from '../../../../../core/services/teacher.service';
import { ToastService } from '../../../../../shared/services/toast.service';
import {
  AcademicYearDetailsDto,
  SemesterDto
} from '../../../../../core/models/academic-year.models';
import {
  EducationalStageLookupDto
} from '../../../../../core/models/educational-stage.models';
import {
  GradeLookupDto
} from '../../../../../core/models/grade.models';
import {
  SectionDto
} from '../../../../../core/models/academic-structure.models';
import {
  DisplayScheduleDto,
  DisplayTimetableDto,
  ScheduleUpsertDto
} from '../../../../../core/models/schedule.models';
import {
  TeacherLookup
} from '../../../../../core/models/teacher.models';
import {
  CourseLookupDto
} from '../../../../../core/services/course.service';

@Component({
  selector: 'app-schedule',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, FormsModule, TranslateModule, NgSelectModule],
  templateUrl: './schedule.component.html',
  })
export class ScheduleComponent implements OnInit {
  private academicYearService = inject(AcademicYearService);
  private educationalStageService = inject(EducationalStageService);
  private gradeService = inject(GradeService);
  private academicStructureService = inject(AcademicStructureService);
  private scheduleService = inject(ScheduleService);
  private courseService = inject(CourseService);
  private teacherService = inject(TeacherService);
  private toastService = inject(ToastService);
  private translateService = inject(TranslateService);
  private fb = inject(FormBuilder);

  // State signals
  loading = signal(false);
  
  // Filter form
  filterForm!: FormGroup;
  
  // Schedule form array - holds all period forms
  scheduleFormArray!: FormArray;
  
  // Data signals - using lookup DTOs
  academicYears = signal<Array<{ id: number; name: string }>>([]);
  semesters = signal<SemesterDto[]>([]);
  stages = signal<EducationalStageLookupDto[]>([]);
  grades = signal<GradeLookupDto[]>([]);
  sections = signal<SectionDto[]>([]);
  
  // Schedule data for display
  schedule = signal<DisplayScheduleDto | null>(null);
  
  // Lookup data for dropdowns
  courses = signal<CourseLookupDto[]>([]);
  teachers = signal<TeacherLookup[]>([]);
  
  // Map to track period form indices by timetable ID
  private periodFormMap = new Map<number, number>();

  ngOnInit(): void {
    this.initializeForm();
    this.loadAcademicYears();
  }

  private initializeForm(): void {
    this.filterForm = this.fb.group({
      academicYearId: [null],
      semesterId: [{value: null, disabled: true}],
      stageId: [{value: null, disabled: true}],
      gradeId: [{value: null, disabled: true}],
      sectionId: [{value: null, disabled: true}]
    });
    
    // Initialize schedule form array
    this.scheduleFormArray = this.fb.array([]);
    
    // Clear schedule when any filter changes
    this.filterForm.valueChanges.subscribe(() => {
      this.clearScheduleForm();
    });
    
    // Set up dependent field enabling/disabling
    this.setupDependentFields();
  }
  
  /**
   * Set up dependent fields to enable/disable based on parent field values
   */
  private setupDependentFields(): void {
    // Semester and Stage depend on Academic Year
    this.filterForm.get('academicYearId')?.valueChanges.subscribe(academicYearId => {
      if (academicYearId) {
        this.filterForm.get('semesterId')?.enable();
        this.filterForm.get('stageId')?.enable();
      } else {
        this.filterForm.get('semesterId')?.disable();
        this.filterForm.get('stageId')?.disable();
        this.filterForm.patchValue({ semesterId: null, stageId: null }, { emitEvent: false });
      }
    });
    
    // Grade depends on Stage
    this.filterForm.get('stageId')?.valueChanges.subscribe(stageId => {
      if (stageId) {
        this.filterForm.get('gradeId')?.enable();
      } else {
        this.filterForm.get('gradeId')?.disable();
        this.filterForm.patchValue({ gradeId: null }, { emitEvent: false });
      }
    });
    
    // Section depends on Grade
    this.filterForm.get('gradeId')?.valueChanges.subscribe(gradeId => {
      if (gradeId) {
        this.filterForm.get('sectionId')?.enable();
      } else {
        this.filterForm.get('sectionId')?.disable();
        this.filterForm.patchValue({ sectionId: null }, { emitEvent: false });
      }
    });
  }
  
  /**
   * Clear schedule form and data
   */
  private clearScheduleForm(): void {
    this.scheduleFormArray.clear();
    this.periodFormMap.clear();
    this.schedule.set(null);
  }
  
  /**
   * Create a form group for a schedule period
   */
  private createPeriodFormGroup(period: DisplayTimetableDto): FormGroup {
    return this.fb.group({
      timetableId: [period.id],
      semesterId: [this.filterForm.get('semesterId')?.value || period.semesterId],
      sectionId: [this.filterForm.get('sectionId')?.value || period.sectionId || null],
      teacherId: [period.teacherId || null],
      courseId: [period.courseId || null]
    });
  }
  
  /**
   * Initialize schedule form array from schedule data
   */
  private initializeScheduleFormArray(scheduleData: DisplayScheduleDto): void {
    // Clear existing form array
    this.scheduleFormArray.clear();
    this.periodFormMap.clear();
    
    // Get all unique periods across all days
    const allPeriods = new Set<number>();
    scheduleData.scheduleDays.forEach(day => {
      day.timetable.forEach(period => {
        allPeriods.add(period.periodNo);
      });
    });
    
    // Create form groups for each period
    scheduleData.scheduleDays.forEach(day => {
      day.timetable.forEach(period => {
        if (!this.periodFormMap.has(period.id)) {
          const formGroup = this.createPeriodFormGroup(period);
          this.scheduleFormArray.push(formGroup);
          this.periodFormMap.set(period.id, this.scheduleFormArray.length - 1);
        }
      });
    });
  }
  
  /**
   * Get period form group by timetable ID
   */
  getPeriodFormGroup(timetableId: number): FormGroup | null {
    const index = this.periodFormMap.get(timetableId);
    if (index !== undefined && index < this.scheduleFormArray.length) {
      return this.scheduleFormArray.at(index) as FormGroup;
    }
    return null;
  }

  private loadAcademicYears(): void {
    this.academicYearService.getLookup().subscribe({
      next: (years) => {
        this.academicYears.set(years);
      },
      error: (err) => {
        console.error('Failed to load academic years:', err);
        this.toastService.error(
          this.translateService.instant('academicYears.loadError')
        );
      }
    });
  }

  onAcademicYearChange(): void {
    const yearId = this.filterForm.get('academicYearId')?.value;
    
    // Reset dependent fields
    this.filterForm.patchValue({
      semesterId: null,
      stageId: null,
      gradeId: null,
      sectionId: null
    }, { emitEvent: false }); // Don't trigger valueChanges to avoid double clearing
    
    this.semesters.set([]);
    this.stages.set([]);
    this.grades.set([]);
    this.sections.set([]);
    
    // Clear schedule form
    this.clearScheduleForm();
    
    if (yearId) {
      this.loadSemesters(yearId);
      this.loadStages(yearId);
    }
  }

  private loadSemesters(yearId: number): void {
    this.academicYearService.getById(yearId).subscribe({
      next: (yearDetails: AcademicYearDetailsDto) => {
        this.semesters.set(yearDetails.semesters || []);
      },
      error: (err) => {
        console.error('Failed to load semesters:', err);
      }
    });
  }

  private loadStages(yearId: number): void {
    this.educationalStageService.getLookup().subscribe({
      next: (stages) => {
        this.stages.set(stages);
      },
      error: (err) => {
        console.error('Failed to load stages:', err);
        this.toastService.error(
          this.translateService.instant('educationalStages.loadError')
        );
      }
    });
  }

  onStageChange(): void {
    const stageId = this.filterForm.get('stageId')?.value;
    
    // Reset dependent fields
    this.filterForm.patchValue({
      gradeId: null,
      sectionId: null
    }, { emitEvent: false }); // Don't trigger valueChanges to avoid double clearing
    
    this.grades.set([]);
    this.sections.set([]);
    
    // Clear schedule form
    this.clearScheduleForm();
    
    if (stageId) {
      this.loadGrades(stageId);
    }
  }

  private loadGrades(stageId: number): void {
    this.gradeService.getLookup(stageId).subscribe({
      next: (grades) => {
        this.grades.set(grades);
      },
      error: (err) => {
        console.error('Failed to load grades:', err);
        this.toastService.error(
          this.translateService.instant('educationalStages.loadError')
        );
      }
    });
  }

  onGradeChange(): void {
    const gradeId = this.filterForm.get('gradeId')?.value;
    
    // Reset dependent fields
    this.filterForm.patchValue({
      sectionId: null
    }, { emitEvent: false }); // Don't trigger valueChanges to avoid double clearing
    
    this.sections.set([]);
    this.courses.set([]); // Clear courses when grade changes
    
    // Clear schedule form
    this.clearScheduleForm();
    
    if (gradeId) {
      this.loadSections(gradeId);
      this.loadCourses(gradeId); // Load courses filtered by grade
    }
  }

  private loadSections(gradeId: number): void {
    this.academicStructureService.getSectionsByGrade(gradeId).subscribe({
      next: (sections) => {
        this.sections.set(sections);
      },
      error: (err) => {
        console.error('Failed to load sections:', err);
        this.toastService.error(
          this.translateService.instant('educationalStages.loadError')
        );
      }
    });
  }

  onSearch(): void {
    const formValue = this.filterForm.value;
    const semesterId = formValue.semesterId;
    const gradeId = formValue.gradeId;
    const sectionId = formValue.sectionId;
    
    if (!semesterId || !sectionId) {
      this.toastService.error(
        this.translateService.instant('schedule.selectSemesterAndSection')
      );
      return;
    }
    
    this.loading.set(true);
    this.schedule.set(null);
    this.scheduleFormArray.clear();
    this.periodFormMap.clear();
    
    // Load courses filtered by grade (if grade is selected) and teachers for dropdowns
    this.loadCourses(gradeId || undefined);
    this.loadTeachers();
    
    this.loadScheduleData(semesterId, sectionId);
  }

  private loadCourses(gradeId?: number): void {
    // Load courses for the dropdown using lookup endpoint, filtered by grade if provided
    this.courseService.getLookup(gradeId).subscribe({
      next: (courses) => {
        this.courses.set(courses || []);
      },
      error: (err) => {
        console.error('Failed to load courses:', err);
        this.toastService.error(
          this.translateService.instant('schedule.loadCoursesError')
        );
      }
    });
  }

  private loadTeachers(): void {
    this.teacherService.getLookup().subscribe({
      next: (teachers) => {
        this.teachers.set(teachers);
      },
      error: (err) => {
        console.error('Failed to load teachers:', err);
      }
    });
  }

  onClear(): void {
    this.filterForm.reset({ emitEvent: false }); // Don't trigger valueChanges to avoid double clearing
    
    // Re-disable dependent fields after reset
    this.filterForm.get('semesterId')?.disable();
    this.filterForm.get('stageId')?.disable();
    this.filterForm.get('gradeId')?.disable();
    this.filterForm.get('sectionId')?.disable();
    
    this.semesters.set([]);
    this.stages.set([]);
    this.grades.set([]);
    this.sections.set([]);
    this.courses.set([]); // Clear courses when filters are cleared
    this.clearScheduleForm();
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
  getScheduleGrid(): Array<{
    day: string;
    dayOfWeek: number;
    periods: Array<DisplayTimetableDto | null>;
  }> {
    const scheduleData = this.schedule();
    if (!scheduleData || !scheduleData.scheduleDays || scheduleData.scheduleDays.length === 0) {
      return [];
    }

    // Get all unique period numbers across all days
    const allPeriods = new Set<number>();
    scheduleData.scheduleDays.forEach(day => {
      day.timetable.forEach(period => {
        allPeriods.add(period.periodNo);
      });
    });
    const sortedPeriods = Array.from(allPeriods).sort((a, b) => a - b);

    // Create grid structure
    return scheduleData.scheduleDays.map(day => {
      const periods: Array<DisplayTimetableDto | null> = [];

      sortedPeriods.forEach(periodNo => {
        const period = day.timetable.find(p => p.periodNo === periodNo);
        if (period) {
          periods.push(period);
        } else {
          // Find timetable entry for this period (time info) from any day
          const timetableEntry = scheduleData.scheduleDays
            .flatMap(d => d.timetable)
            .find(p => p.periodNo === periodNo);
          
          // Create empty period entry for this slot with time info
          periods.push({
            id: timetableEntry?.id || 0,
            dayOfWeek: day.timetable.length > 0 ? day.timetable[0].dayOfWeek : 0,
            periodNo: periodNo,
            fromTime: timetableEntry?.fromTime || '',
            toTime: timetableEntry?.toTime || '',
            semesterId: this.filterForm.get('semesterId')?.value || 0,
            courseId: undefined,
            teacherId: undefined,
            sectionId: undefined,
            courseName: '',
            teacherName: '',
            sectionName: ''
          });
        }
      });

      return {
        day: day.day,
        dayOfWeek: day.timetable.length > 0 ? day.timetable[0].dayOfWeek : 0,
        periods
      };
    });
  }


  /**
   * Save all schedule changes from form array
   */
  onSaveAll(): void {
    if (this.scheduleFormArray.length === 0) {
      this.toastService.error(
        this.translateService.instant('schedule.noScheduleToSave')
      );
      return;
    }

    // Helper function to convert to number or null
    const toNumberOrNull = (value: number | null | undefined): number | null => {
      if (value === undefined || value === null) {
        return null;
      }
      const num = Number(value);
      // If it's not a valid number or is 0 (invalid ID), return null
      if (isNaN(num) || num === 0) {
        return null;
      }
      return num;
    };

    // Build schedules array from form array values
    const schedules: ScheduleUpsertDto[] = [];
    const semesterId = this.filterForm.get('semesterId')?.value;
    const sectionId = this.filterForm.get('sectionId')?.value;

    for (let i = 0; i < this.scheduleFormArray.length; i++) {
      const periodForm = this.scheduleFormArray.at(i) as FormGroup;
      const formValue = periodForm.value;
      
      if (formValue.timetableId && formValue.timetableId > 0) {
        schedules.push({
          timetableId: Number(formValue.timetableId),
          semesterId: Number(semesterId || formValue.semesterId),
          sectionId: toNumberOrNull(sectionId || formValue.sectionId),
          teacherId: toNumberOrNull(formValue.teacherId),
          courseId: toNumberOrNull(formValue.courseId)
        });
      }
    }

    if (schedules.length === 0) {
      this.toastService.info(
        this.translateService.instant('schedule.noChangesToSave')
      );
      return;
    }

    this.loading.set(true);
    this.scheduleService.addEditSchedule({ schedules }).subscribe({
      next: () => {
        this.loading.set(false);
        this.toastService.success(
          this.translateService.instant('schedule.saveSuccess')
        );
        // Reload schedule to get updated data
        const semesterId = this.filterForm.get('semesterId')?.value;
        const sectionId = this.filterForm.get('sectionId')?.value;
        if (semesterId && sectionId) {
          this.loadScheduleData(semesterId, sectionId);
        }
      },
      error: (err) => {
        console.error('Failed to save schedule:', err);
        this.toastService.error(
          this.translateService.instant('schedule.saveError')
        );
        this.loading.set(false);
      }
    });
  }
  
  /**
   * Helper method to load schedule data
   */
  private loadScheduleData(semesterId: number, sectionId: number): void {
    this.scheduleService.getScheduleBySectionAndSemester(sectionId, semesterId).subscribe({
      next: (scheduleData) => {
        this.schedule.set(scheduleData);
        
        // Initialize form array from schedule data
        if (scheduleData.scheduleDays && scheduleData.scheduleDays.length > 0) {
          this.initializeScheduleFormArray(scheduleData);
        }
        
        this.loading.set(false);
        
        if (!scheduleData.scheduleDays || scheduleData.scheduleDays.length === 0) {
          this.toastService.info(
            this.translateService.instant('schedule.noScheduleFound')
          );
        } else {
          this.toastService.success(
            this.translateService.instant('schedule.loadedSuccessfully')
          );
        }
      },
      error: (err) => {
        console.error('Failed to load schedule:', err);
        this.toastService.error(
          this.translateService.instant('schedule.loadError')
        );
        this.loading.set(false);
      }
    });
  }

  /**
   * Get period headers for table columns
   */
  getPeriodHeaders(): number[] {
    const scheduleData = this.schedule();
    if (!scheduleData || !scheduleData.scheduleDays || scheduleData.scheduleDays.length === 0) {
      return [];
    }

    const allPeriods = new Set<number>();
    scheduleData.scheduleDays.forEach(day => {
      day.timetable.forEach(period => {
        allPeriods.add(period.periodNo);
      });
    });
    return Array.from(allPeriods).sort((a, b) => a - b);
  }
}
