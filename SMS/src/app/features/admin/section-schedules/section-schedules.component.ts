import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { NgSelectModule } from '@ng-select/ng-select';
import { AcademicYearService } from '../../../core/services/academic-year.service';
import { EducationalStageService } from '../../../core/services/educational-stage.service';
import { ScheduleService } from '../../../core/services/schedule.service';
import { ToastService } from '../../../shared/services/toast.service';
import { 
  AcademicYearDetailsDto, 
  SemesterDto 
} from '../../../core/models/academic-year.models';
import {
  EducationalStageLookupDto
} from '../../../core/models/educational-stage.models';
import { 
  SectionScheduleDto,
  DisplayTimetableDto 
} from '../../../core/models/schedule.models';

@Component({
  selector: 'app-section-schedules',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, TranslateModule, NgSelectModule],
  templateUrl: './section-schedules.component.html',
  })
export class SectionSchedulesComponent implements OnInit {
  private academicYearService = inject(AcademicYearService);
  private educationalStageService = inject(EducationalStageService);
  private scheduleService = inject(ScheduleService);
  private toastService = inject(ToastService);
  private translateService = inject(TranslateService);
  private fb = inject(FormBuilder);

  // State signals
  loading = signal(false);
  
  // Filter form
  filterForm!: FormGroup;
  
  // Data signals
  academicYears = signal<Array<{ id: number; name: string }>>([]);
  semesters = signal<SemesterDto[]>([]);
  stages = signal<EducationalStageLookupDto[]>([]);
  
  // Section schedules data
  sectionSchedules = signal<SectionScheduleDto[]>([]);
  selectedSectionId = signal<number | null>(null);

  ngOnInit(): void {
    this.initializeForm();
    this.loadAcademicYears();
  }

  private initializeForm(): void {
    this.filterForm = this.fb.group({
      academicYearId: [null],
      semesterId: [{value: null, disabled: true}],
      stageId: [{value: null, disabled: true}]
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
      stageId: null
    }, { emitEvent: false });
    
    this.semesters.set([]);
    this.stages.set([]);
    this.sectionSchedules.set([]);
    
    if (yearId) {
      this.loadSemesters(yearId);
      this.loadStages();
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

  private loadStages(): void {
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

  onSearch(): void {
    const formValue = this.filterForm.value;
    const semesterId = formValue.semesterId;
    const stageId = formValue.stageId;
    
    if (!semesterId || !stageId) {
      this.toastService.error(
        this.translateService.instant('schedule.selectSemesterAndStage')
      );
      return;
    }
    
    this.loading.set(true);
    this.sectionSchedules.set([]);
    this.selectedSectionId.set(null);
    
    this.scheduleService.getAllSectionSchedules(stageId, semesterId).subscribe({
      next: (schedules) => {
        this.sectionSchedules.set(schedules);
        this.loading.set(false);
        
        if (!schedules || schedules.length === 0) {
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
        console.error('Failed to load section schedules:', err);
        this.toastService.error(
          this.translateService.instant('schedule.loadError')
        );
        this.loading.set(false);
      }
    });
  }

  onClear(): void {
    this.filterForm.reset({ emitEvent: false });
    
    // Re-disable dependent fields after reset
    this.filterForm.get('semesterId')?.disable();
    this.filterForm.get('stageId')?.disable();
    
    this.semesters.set([]);
    this.stages.set([]);
    this.sectionSchedules.set([]);
    this.selectedSectionId.set(null);
  }

  selectSection(sectionId: number): void {
    this.selectedSectionId.set(sectionId);
  }

  getSelectedSection(): SectionScheduleDto | null {
    const sectionId = this.selectedSectionId();
    if (!sectionId) return null;
    
    return this.sectionSchedules().find(s => s.sectionId === sectionId) || null;
  }

  formatTime(timeStr: string): string {
    if (!timeStr) return '';
    return timeStr.substring(0, 5);
  }

  /**
   * Get schedule grid data for table display
   */
  getScheduleGrid(schedule: SectionScheduleDto): Array<{
    day: string;
    dayOfWeek: number;
    periods: Array<DisplayTimetableDto>;
  }> {
    if (!schedule?.schedule?.scheduleDays || schedule.schedule.scheduleDays.length === 0) {
      return [];
    }

    return schedule.schedule.scheduleDays.map(day => ({
      day: day.day,
      dayOfWeek: day.timetable.length > 0 ? day.timetable[0].dayOfWeek : 0,
      periods: day.timetable
    }));
  }

  /**
   * Get period headers for table columns
   */
  getPeriodHeaders(schedule: SectionScheduleDto): number[] {
    if (!schedule?.schedule?.scheduleDays || schedule.schedule.scheduleDays.length === 0) {
      return [];
    }

    const allPeriods = new Set<number>();
    schedule.schedule.scheduleDays.forEach(day => {
      day.timetable.forEach(period => {
        allPeriods.add(period.periodNo);
      });
    });
    return Array.from(allPeriods).sort((a, b) => a - b);
  }
}
