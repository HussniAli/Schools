import { Component, OnInit, Input, Output, EventEmitter, signal, inject, effect } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { CourseService } from '../../../../../../../core/services/course.service';
import { ToastService } from '../../../../../../../shared/services/toast.service';
import { LessonDto } from '../../../../../../../core/models/course-details.models';

export interface LessonUpsertDto {
  id?: number;
  unitId: number;
  nameAr: string;
  nameEn?: string;
  order: number;
  isActive: boolean;
}

@Component({
  selector: 'app-lesson-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, TranslateModule],
  templateUrl: './lesson-form.component.html',
  })
export class LessonFormComponent implements OnInit {
  private fb = inject(FormBuilder);
  private courseService = inject(CourseService);
  private toastService = inject(ToastService);
  private translateService = inject(TranslateService);

  @Input() unitId: number | undefined = undefined;
  @Input() lesson: LessonDto | null = null;
  @Input() mode: 'create' | 'edit' = 'create';
  @Output() saved = new EventEmitter<void>();
  @Output() cancelled = new EventEmitter<void>();
  @Output() deleted = new EventEmitter<void>();

  lessonForm!: FormGroup;
  saving = signal(false);
  deleting = signal(false);

  constructor() {
    // Watch for lesson changes
    effect(() => {
      if (this.lesson && this.mode === 'edit') {
        this.populateForm();
      }
    });
  }

  ngOnInit(): void {
    this.initializeForm();
    if (this.mode === 'edit' && this.lesson) {
      this.populateForm();
    }
  }

  private initializeForm(): void {
    this.lessonForm = this.fb.group({
      unitId: [this.unitId || null, Validators.required],
      nameAr: ['', [Validators.required, Validators.maxLength(100)]],
      nameEn: ['', Validators.maxLength(100)],
      order: [0, [Validators.min(0)]],
      isActive: [true]
    });
  }

  private populateForm(): void {
    if (this.lesson && this.lessonForm) {
      this.lessonForm.patchValue({
        unitId: this.unitId || null,
        nameAr: this.lesson.nameAr || '',
        nameEn: this.lesson.nameEn || '',
        order: this.lesson.order || 0,
        isActive: this.lesson.isActive !== undefined ? this.lesson.isActive : true
      });
    }
  }

  onSubmit(): void {
    if (this.lessonForm.invalid) {
      this.markFormGroupTouched(this.lessonForm);
      return;
    }

    this.saving.set(true);
    const formValue = this.lessonForm.value;
    const dto: LessonUpsertDto = {
      id: this.mode === 'edit' && this.lesson ? this.lesson.id : undefined,
      unitId: formValue.unitId,
      nameAr: formValue.nameAr.trim(),
      nameEn: formValue.nameEn?.trim() || undefined,
      order: formValue.order || 0,
      isActive: formValue.isActive
    };

    this.courseService.upsertLesson(dto).subscribe({
      next: () => {
        this.saving.set(false);
        this.saved.emit();
      },
      error: (err: any) => {
        this.saving.set(false);
        console.error('Failed to save lesson:', err);
        const errorMessage = err.error?.message || 
          this.translateService.instant('courses.errors.saveError');
        this.toastService.error(errorMessage);
      }
    });
  }

  onDelete(): void {
    if (!this.lesson || this.mode !== 'edit') {
      return;
    }

    const confirmed = confirm(
      this.translateService.instant('courses.confirmDeleteLesson')
    );

    if (!confirmed) {
      return;
    }

    this.deleting.set(true);
    
    this.courseService.deleteLesson(this.lesson.id).subscribe({
      next: () => {
        this.deleting.set(false);
        this.deleted.emit();
      },
      error: (err: any) => {
        this.deleting.set(false);
        console.error('Failed to delete lesson:', err);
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
    const field = this.lessonForm.get(fieldName);
    return !!(field && field.invalid && (field.dirty || field.touched));
  }

  getFieldError(fieldName: string): string {
    const field = this.lessonForm.get(fieldName);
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