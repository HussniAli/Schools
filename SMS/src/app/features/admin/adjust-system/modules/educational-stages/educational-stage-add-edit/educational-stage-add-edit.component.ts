import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, ActivatedRoute, Router } from '@angular/router';
import { FormBuilder, FormGroup, FormArray, Validators, ReactiveFormsModule, AbstractControl } from '@angular/forms';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { EducationalStageService } from '../../../../../../core/services/educational-stage.service';
import { ToastService } from '../../../../../../shared/services/toast.service';
import {
  EducationalStageDetailsDto,
  EducationalStageUpsertDto,
  EducationalStageBreakUpsertDto,
  AcademicYearLookup
} from '../../../../../../core/models/educational-stage.models';

@Component({
  selector: 'app-educational-stage-add-edit',
  standalone: true,
  imports: [CommonModule, RouterModule, ReactiveFormsModule, TranslateModule],
  templateUrl: './educational-stage-add-edit.component.html',
  })
export class EducationalStageAddEditComponent implements OnInit {
  private educationalStageService = inject(EducationalStageService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private fb = inject(FormBuilder);
  private toastService = inject(ToastService);
  private translateService = inject(TranslateService);

  // State signals
  loading = signal(false);
  saving = signal(false);
  error = signal<string | null>(null);
  isEditMode = signal(false);
  stageId = signal<number | null>(null);

  // Form
  stageForm!: FormGroup;
  academicYears = signal<AcademicYearLookup[]>([]);

  // Working day options (0=Sunday, 1=Monday, ..., 6=Saturday)
  workingDayOptions = [
    { value: 0, labelKey: 'educationalStages.days.sunday' },
    { value: 1, labelKey: 'educationalStages.days.monday' },
    { value: 2, labelKey: 'educationalStages.days.tuesday' },
    { value: 3, labelKey: 'educationalStages.days.wednesday' },
    { value: 4, labelKey: 'educationalStages.days.thursday' },
    { value: 5, labelKey: 'educationalStages.days.friday' },
    { value: 6, labelKey: 'educationalStages.days.saturday' }
  ];

  // Break count options
  breakCountOptions = [0, 1, 2, 3];

  get breaksFormArray(): FormArray {
    return this.stageForm.get('breaks') as FormArray;
  }

  get timetableData(): any {
    const workingDays = this.stageForm.get('workingDays')?.value || [];
    const periodCount = this.stageForm.get('periodCount')?.value || 0;
    const dayStart = this.stageForm.get('dayStart')?.value;
    const dayEnd = this.stageForm.get('dayEnd')?.value;
    const periodDuration = this.stageForm.get('periodDurationMinutes')?.value || 0;
    const breaks = this.stageForm.get('breaks')?.value || [];

    if (!dayStart || !dayEnd || periodCount === 0 || periodDuration === 0) {
      return [];
    }

    // Generate timetable preview
    const timetable: any[] = [];
    workingDays.forEach((day: number) => {
      const daySchedule: any = { dayOfWeek: day, periods: [] };
      let currentTime = this.parseTime(dayStart);
      const endTime = this.parseTime(dayEnd);
      let periodNo = 1;

      while (periodNo <= periodCount && currentTime < endTime) {
        const periodEnd = this.addMinutes(currentTime, periodDuration);
        
        // Check if overlaps with break
        const overlapsBreak = breaks.some((b: any) => {
          if (!b.startTime || !b.endTime) return false;
          const breakStart = this.parseTime(b.startTime);
          const breakEnd = this.parseTime(b.endTime);
          return (currentTime >= breakStart && currentTime < breakEnd) ||
                 (periodEnd > breakStart && periodEnd <= breakEnd) ||
                 (currentTime <= breakStart && periodEnd >= breakEnd);
        });

        if (!overlapsBreak && periodEnd <= endTime) {
          daySchedule.periods.push({
            periodNo,
            fromTime: this.formatTime(currentTime),
            toTime: this.formatTime(periodEnd)
          });
          periodNo++;
        } else if (overlapsBreak) {
          // Skip break time
          const overlappingBreak = breaks.find((b: any) => {
            if (!b.startTime || !b.endTime) return false;
            const breakStart = this.parseTime(b.startTime);
            const breakEnd = this.parseTime(b.endTime);
            return (currentTime >= breakStart && currentTime < breakEnd) ||
                   (periodEnd > breakStart && periodEnd <= breakEnd) ||
                   (currentTime <= breakStart && periodEnd >= breakEnd);
          });
          if (overlappingBreak) {
            currentTime = this.parseTime(overlappingBreak.endTime);
            continue;
          }
        }
        currentTime = periodEnd;
      }
      timetable.push(daySchedule);
    });

    return timetable;
  }

  ngOnInit(): void {
    this.initializeForm();
    this.loadAcademicYears();

    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.isEditMode.set(true);
      this.stageId.set(+id);
      this.loadStage(+id);
    }
  }

  private initializeForm(): void {
    this.stageForm = this.fb.group({
      academicYearId: [null, [Validators.required]],
      nameAr: ['', [Validators.required, Validators.maxLength(150)]],
      nameEn: ['', [Validators.maxLength(150)]],
      stageOrder: [1, [Validators.required, Validators.min(1)]],
      dayStart: ['08:00', [Validators.required]],
      dayEnd: ['14:00', [Validators.required]],
      periodCount: [6, [Validators.required, Validators.min(1), Validators.max(12)]],
      periodDurationMinutes: [45, [Validators.required, Validators.min(10), Validators.max(120)]],
      isActive: [true],
      workingDays: this.fb.array([], [Validators.required]),
      breaks: this.fb.array([])
    });

    // Add validators for day range
    this.stageForm.addValidators(this.dayRangeValidator);
  }

  private dayRangeValidator = (control: AbstractControl): { [key: string]: any } | null => {
    const form = control as FormGroup;
    const dayStart = form.get('dayStart')?.value;
    const dayEnd = form.get('dayEnd')?.value;
    if (dayStart && dayEnd) {
      const start = this.parseTimeString(dayStart);
      const end = this.parseTimeString(dayEnd);
      if (start >= end) {
        return { dayRange: true };
      }
    }
    return null;
  };

  private parseTimeString(timeStr: string): number {
    // Convert "HH:mm" to minutes since midnight for comparison
    const [hours, minutes] = timeStr.split(':').map(Number);
    return hours * 60 + (minutes || 0);
  }

  private loadAcademicYears(): void {
    this.educationalStageService.getAcademicYearLookup().subscribe({
      next: (years) => {
        this.academicYears.set(years);
      },
      error: (err) => {
        console.error('Failed to load academic years:', err);
      }
    });
  }

  private loadStage(id: number): void {
    this.loading.set(true);
    this.error.set(null);

    this.educationalStageService.getById(id).subscribe({
      next: (data) => {
        if (data) {
          this.populateForm(data);
        }
        this.loading.set(false);
      },
      error: (err) => {
        console.error('Failed to load educational stage:', err);
        this.error.set(this.translateService.instant('educationalStages.loadError'));
        this.loading.set(false);
      }
    });
  }

  private populateForm(data: EducationalStageDetailsDto): void {
    // Clear arrays
    const workingDaysArray = this.stageForm.get('workingDays') as FormArray;
    const breaksArray = this.stageForm.get('breaks') as FormArray;

    workingDaysArray.clear();
    breaksArray.clear();

    // Set main form values
    this.stageForm.patchValue({
      academicYearId: data.academicYearId,
      nameAr: data.nameAr,
      nameEn: data.nameEn || '',
      stageOrder: data.stageOrder,
      dayStart: this.formatTimeFromString(data.dayStart),
      dayEnd: this.formatTimeFromString(data.dayEnd),
      periodCount: data.periodCount,
      periodDurationMinutes: data.periodDurationMinutes,
      isActive: data.isActive
    });

    // Add working days
    data.workingDays.forEach(day => {
      workingDaysArray.push(this.fb.control(day.dayOfWeek));
    });

    // Add breaks
    data.breaks.sort((a, b) => a.breakNo - b.breakNo).forEach(breakItem => {
      breaksArray.push(this.fb.group({
        id: [breakItem.id],
        breakNo: [breakItem.breakNo, [Validators.required]],
        startTime: [this.formatTimeFromString(breakItem.startTime), [Validators.required]],
        endTime: [this.formatTimeFromString(breakItem.endTime), [Validators.required]],
        durationMinutes: [breakItem.durationMinutes, [Validators.required]]
      }));
    });

    // Update break count
    this.onBreakCountChange(data.breaks.length);
  }

  onWorkingDayToggle(dayOfWeek: number, event: Event): void {
    const checked = (event.target as HTMLInputElement).checked;
    const workingDaysArray = this.stageForm.get('workingDays') as FormArray;

    if (checked) {
      workingDaysArray.push(this.fb.control(dayOfWeek));
    } else {
      const index = workingDaysArray.controls.findIndex(c => c.value === dayOfWeek);
      if (index >= 0) {
        workingDaysArray.removeAt(index);
      }
    }
  }

  isWorkingDaySelected(dayOfWeek: number): boolean {
    const workingDays = this.stageForm.get('workingDays')?.value || [];
    return workingDays.includes(dayOfWeek);
  }

  selectAllDays(): void {
    const workingDaysArray = this.stageForm.get('workingDays') as FormArray;
    workingDaysArray.clear();
    
    // Add all days (0-6: Sunday to Saturday)
    this.workingDayOptions.forEach(day => {
      workingDaysArray.push(this.fb.control(day.value));
    });
  }

  onBreakCountChange(count: number): void {
    const breaksArray = this.stageForm.get('breaks') as FormArray;
    const currentCount = breaksArray.length;

    if (count > currentCount) {
      // Add new breaks
      for (let i = currentCount; i < count; i++) {
        breaksArray.push(this.fb.group({
          id: [null],
          breakNo: [i + 1, [Validators.required]],
          startTime: ['10:00', [Validators.required]],
          endTime: ['10:15', [Validators.required]],
          durationMinutes: [15, [Validators.required]]
        }));
      }
    } else if (count < currentCount) {
      // Remove breaks
      for (let i = currentCount - 1; i >= count; i--) {
        breaksArray.removeAt(i);
      }
    }
  }

  getBreakCount(): number {
    return this.breaksFormArray.length;
  }

  onBreakTimeChange(index: number): void {
    const breakGroup = this.breaksFormArray.at(index) as FormGroup;
    const startTime = breakGroup.get('startTime')?.value;
    const endTime = breakGroup.get('endTime')?.value;

    if (startTime && endTime) {
      const start = this.parseTime(startTime);
      const end = this.parseTime(endTime);
      if (end > start) {
        const duration = Math.round((end.getTime() - start.getTime()) / (1000 * 60));
        breakGroup.patchValue({ durationMinutes: duration }, { emitEvent: false });
      }
    }
  }

  onSubmit(): void {
    if (this.stageForm.invalid) {
      this.markFormGroupTouched(this.stageForm);
      return;
    }

    this.saving.set(true);
    this.error.set(null);

    const formValue = this.stageForm.value;
    const dto: EducationalStageUpsertDto = {
      id: this.isEditMode() ? (this.stageId() || undefined) : undefined,
      academicYearId: formValue.academicYearId,
      nameAr: formValue.nameAr.trim(),
      nameEn: formValue.nameEn?.trim() || undefined,
      stageOrder: formValue.stageOrder,
      dayStart: this.formatTimeForApi(formValue.dayStart),
      dayEnd: this.formatTimeForApi(formValue.dayEnd),
      periodCount: formValue.periodCount,
      periodDurationMinutes: formValue.periodDurationMinutes,
      isActive: formValue.isActive ?? true,
      gradeNumbers: [], // Empty array for backward compatibility
      workingDays: formValue.workingDays || [],
      breaks: formValue.breaks.map((b: any) => ({
        id: b.id || undefined,
        breakNo: b.breakNo,
        startTime: this.formatTimeForApi(b.startTime),
        endTime: this.formatTimeForApi(b.endTime),
        durationMinutes: b.durationMinutes
      }))
    };

    if (this.isEditMode()) {
      this.educationalStageService.update(this.stageId()!, dto).subscribe({
        next: () => {
          this.saving.set(false);
          const successMessage = this.translateService.instant('educationalStages.editSuccess');
          this.toastService.success(successMessage);
          this.router.navigate(['/admin/adjustsystem/educational-stages']);
        },
        error: (err: any) => {
          this.saving.set(false);
          const errorMessage = err.error?.title || this.translateService.instant('educationalStages.saveError');
          this.error.set(errorMessage);
          this.toastService.error(errorMessage);
        }
      });
    } else {
      this.educationalStageService.create(dto).subscribe({
        next: () => {
          this.saving.set(false);
          const successMessage = this.translateService.instant('educationalStages.addSuccess');
          this.toastService.success(successMessage);
          this.router.navigate(['/admin/adjustsystem/educational-stages']);
        },
        error: (err: any) => {
          this.saving.set(false);
          const errorMessage = err.error?.title || this.translateService.instant('educationalStages.saveError');
          this.error.set(errorMessage);
          this.toastService.error(errorMessage);
        }
      });
    }
  }

  onCancel(): void {
    this.router.navigate(['/admin/adjustsystem/educational-stages']);
  }

  onGenerateTimetable(): void {
    if (this.stageId()) {
      this.educationalStageService.generateTimetable(this.stageId()!).subscribe({
        next: () => {
          this.toastService.success(this.translateService.instant('educationalStages.timetableGenerated'));
          if (this.stageId()) {
            this.loadStage(this.stageId()!);
          }
        },
        error: (err) => {
          console.error('Failed to generate timetable:', err);
          this.toastService.error(this.translateService.instant('educationalStages.timetableError'));
        }
      });
    }
  }

  onExportPdf(): void {
    if (this.stageId()) {
      this.educationalStageService.exportPdf(this.stageId()!).subscribe({
        next: (blob) => {
          const url = window.URL.createObjectURL(blob);
          const link = document.createElement('a');
          link.href = url;
          link.download = `educational-stage-${this.stageId()}.pdf`;
          link.click();
          window.URL.revokeObjectURL(url);
        },
        error: (err) => {
          console.error('Failed to export PDF:', err);
          this.toastService.error(this.translateService.instant('educationalStages.exportError'));
        }
      });
    }
  }

  onExportExcel(): void {
    if (this.stageId()) {
      this.educationalStageService.exportExcel(this.stageId()!).subscribe({
        next: (blob) => {
          const url = window.URL.createObjectURL(blob);
          const link = document.createElement('a');
          link.href = url;
          link.download = `educational-stage-${this.stageId()}.xlsx`;
          link.click();
          window.URL.revokeObjectURL(url);
        },
        error: (err) => {
          console.error('Failed to export Excel:', err);
          this.toastService.error(this.translateService.instant('educationalStages.exportError'));
        }
      });
    }
  }

  onPrint(): void {
    if (this.stageId()) {
      window.open(`/admin/adjustsystem/educational-stages/${this.stageId()}/print`, '_blank');
    }
  }

  private markFormGroupTouched(formGroup: FormGroup): void {
    Object.keys(formGroup.controls).forEach(key => {
      const control = formGroup.get(key);
      control?.markAsTouched();

      if (control instanceof FormArray) {
        control.controls.forEach((ctrl: any) => {
          if (ctrl instanceof FormGroup) {
            this.markFormGroupTouched(ctrl);
          } else {
            ctrl.markAsTouched();
          }
        });
      }
    });
  }

  getFieldError(fieldName: string): string | null {
    const field = this.stageForm.get(fieldName);
    if (field?.errors && field.touched) {
      if (field.errors['required']) {
        return this.translateService.instant('common.fieldRequired');
      }
      if (field.errors['maxlength']) {
        return this.translateService.instant('common.maxLength', { max: field.errors['maxlength'].requiredLength });
      }
      if (field.errors['min']) {
        return this.translateService.instant('common.minValue', { min: field.errors['min'].min });
      }
      if (field.errors['max']) {
        return this.translateService.instant('common.maxValue', { max: field.errors['max'].max });
      }
    }

    // Check form-level errors
    if (fieldName === 'dayEnd' && this.stageForm.errors?.['dayRange']) {
      return this.translateService.instant('educationalStages.dayRangeError');
    }

    return null;
  }

  isFieldInvalid(fieldName: string): boolean {
    const field = this.stageForm.get(fieldName);
    return !!(field?.invalid && field.touched);
  }

  // Helper methods for time handling
  private parseTime(timeStr: string): Date {
    const [hours, minutes] = timeStr.split(':').map(Number);
    const date = new Date();
    date.setHours(hours, minutes || 0, 0, 0);
    return date;
  }

  private formatTime(date: Date): string {
    const hours = date.getHours().toString().padStart(2, '0');
    const minutes = date.getMinutes().toString().padStart(2, '0');
    return `${hours}:${minutes}`;
  }

  private formatTimeFromString(timeStr: string): string {
    // Convert "HH:mm:ss" to "HH:mm"
    if (!timeStr) return '';
    return timeStr.substring(0, 5);
  }

  private addMinutes(date: Date, minutes: number): Date {
    return new Date(date.getTime() + minutes * 60000);
  }

  private formatTimeForApi(timeStr: string): string {
    // Convert "HH:mm" to "HH:mm:ss" format for TimeOnly
    if (!timeStr) return '';
    if (timeStr.length === 5) {
      // Already in HH:mm format, add :00 seconds
      return timeStr + ':00';
    }
    // If already in HH:mm:ss format, return as is
    return timeStr;
  }
}
