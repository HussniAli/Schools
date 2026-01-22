import { Component, OnInit, OnChanges, SimpleChanges, Input, Output, EventEmitter, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { CourseService } from '../../../../../../../core/services/course.service';
import { ToastService } from '../../../../../../../shared/services/toast.service';
import { UnitDto } from '../../../../../../../core/models/course-details.models';

export interface UnitUpsertDto {
  id?: number;
  courseId: number;
  nameAr: string;
  nameEn?: string;
  order: number;
  isActive: boolean;
}

@Component({
  selector: 'app-unit-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, TranslateModule],
  templateUrl: './unit-form.component.html',
  })
export class UnitFormComponent implements OnInit, OnChanges {
  private fb = inject(FormBuilder);
  private courseService = inject(CourseService);
  private toastService = inject(ToastService);
  private translateService = inject(TranslateService);

  @Input() courseId: number | undefined = undefined;
  @Input() unit: UnitDto | null = null;
  @Input() mode: 'create' | 'edit' = 'create';
  @Output() saved = new EventEmitter<void>();
  @Output() cancelled = new EventEmitter<void>();
  @Output() deleted = new EventEmitter<void>();

  unitForm!: FormGroup;
  saving = signal(false);
  deleting = signal(false);

  ngOnInit(): void {
    this.initializeForm();
    if (this.mode === 'edit' && this.unit) {
      this.populateForm();
    }
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (!this.unitForm) {
      this.initializeForm();
    }
    
    if (changes['unit']) {
      const previousValue = changes['unit'].previousValue;
      const currentValue = changes['unit'].currentValue;
      
      if (currentValue && !previousValue && this.mode === 'edit') {
        setTimeout(() => {
          this.populateForm();
        }, 0);
      }
      else if (currentValue && previousValue && currentValue.id !== previousValue.id && this.mode === 'edit') {
        setTimeout(() => {
          this.populateForm();
        }, 0);
      }
      else if (currentValue && this.mode === 'edit' && this.unitForm) {
        this.populateForm();
      }
    }
    
    if (changes['mode']) {
      const previousMode = changes['mode'].previousValue;
      const currentMode = changes['mode'].currentValue;
      
      if (currentMode === 'edit' && previousMode !== 'edit' && this.unit && this.unitForm) {
        setTimeout(() => {
          this.populateForm();
        }, 0);
      }
    }
    
    if (changes['courseId'] && this.unitForm) {
      this.unitForm.patchValue({ courseId: this.courseId });
    }
  }

  private initializeForm(): void {
    this.unitForm = this.fb.group({
      courseId: [this.courseId || null, Validators.required],
      nameAr: ['', [Validators.required, Validators.maxLength(100)]],
      nameEn: ['', Validators.maxLength(100)],
      order: [0, [Validators.min(0)]],
      isActive: [true]
    });
  }

  private populateForm(): void {
    if (this.unit && this.unitForm) {
      this.unitForm.patchValue({
        courseId: this.courseId || null,
        nameAr: this.unit.nameAr || '',
        nameEn: this.unit.nameEn || '',
        order: this.unit.order || 0,
        isActive: this.unit.isActive !== undefined ? this.unit.isActive : true
      }, { emitEvent: false });
    }
  }

  onSubmit(): void {
    if (this.unitForm.invalid) {
      this.markFormGroupTouched(this.unitForm);
      return;
    }

    this.saving.set(true);
    const formValue = this.unitForm.value;
    const dto: UnitUpsertDto = {
      id: this.mode === 'edit' && this.unit ? this.unit.id : undefined,
      courseId: formValue.courseId,
      nameAr: formValue.nameAr.trim(),
      nameEn: formValue.nameEn?.trim() || undefined,
      order: formValue.order || 0,
      isActive: formValue.isActive
    };

    this.courseService.upsertUnit(dto).subscribe({
      next: () => {
        this.saving.set(false);
        this.saved.emit();
      },
      error: (err: any) => {
        this.saving.set(false);
        console.error('Failed to save unit:', err);
        const errorMessage = err.error?.message || 
          this.translateService.instant('courses.errors.saveError');
        this.toastService.error(errorMessage);
      }
    });
  }

  onDelete(): void {
    if (!this.unit || this.mode !== 'edit') {
      return;
    }

    const confirmed = confirm(
      this.translateService.instant('courses.confirmDeleteUnit')
    );

    if (!confirmed) {
      return;
    }

    this.deleting.set(true);
    
    this.courseService.deleteUnit(this.unit.id).subscribe({
      next: () => {
        this.deleting.set(false);
        this.deleted.emit();
      },
      error: (err: any) => {
        this.deleting.set(false);
        console.error('Failed to delete unit:', err);
        const errorMessage = err.error?.message || 
          this.translateService.instant('courses.errors.deleteError');
        this.toastService.error(errorMessage);
      }
    });
  }

  onCancel(): void {
    this.cancelled.emit();
  }

  isFieldInvalid(fieldName: string): boolean {
    const field = this.unitForm.get(fieldName);
    return !!(field && field.invalid && (field.dirty || field.touched));
  }

  getFieldError(fieldName: string): string {
    const field = this.unitForm.get(fieldName);
    if (field && field.errors && (field.dirty || field.touched)) {
      if (field.errors['required']) {
        return this.translateService.instant('common.validation.required');
      }
      if (field.errors['maxlength']) {
        return this.translateService.instant('common.validation.maxLength', {
          max: field.errors['maxlength'].requiredLength
        });
      }
      if (field.errors['min']) {
        return this.translateService.instant('common.validation.min', {
          min: field.errors['min'].min
        });
      }
    }
    return '';
  }

  private markFormGroupTouched(formGroup: FormGroup): void {
    Object.keys(formGroup.controls).forEach(key => {
      const control = formGroup.get(key);
      control?.markAsTouched();
      if (control instanceof FormGroup) {
        this.markFormGroupTouched(control);
      }
    });
  }
}