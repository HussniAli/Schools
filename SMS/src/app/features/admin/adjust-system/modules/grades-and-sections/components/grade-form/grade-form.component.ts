import { Component, OnInit, OnChanges, SimpleChanges, Input, Output, EventEmitter, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { AcademicStructureService } from '../../../../../../../core/services/academic-structure.service';
import { ToastService } from '../../../../../../../shared/services/toast.service';
import { NgbModal } from '@ng-bootstrap/ng-bootstrap';
import {
  GradeDto,
  GradeUpsertDto
} from '../../../../../../../core/models/academic-structure.models';

@Component({
  selector: 'app-grade-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, TranslateModule],
  templateUrl: './grade-form.component.html',
  })
export class GradeFormComponent implements OnInit, OnChanges {
  private fb = inject(FormBuilder);
  private academicStructureService = inject(AcademicStructureService);
  private toastService = inject(ToastService);
  private translateService = inject(TranslateService);
  private modalService = inject(NgbModal);

  @Input() stageId: number | undefined = undefined;
  @Input() grade: GradeDto | null = null;
  @Input() mode: 'create' | 'edit' = 'create';
  @Output() saved = new EventEmitter<void>();
  @Output() cancelled = new EventEmitter<void>();
  @Output() deleted = new EventEmitter<void>();

  gradeForm!: FormGroup;
  saving = signal(false);
  deleting = signal(false);

  ngOnInit(): void {
    this.initializeForm();
    // Populate form if grade data is already available
    if (this.mode === 'edit' && this.grade) {
      this.populateForm();
    }
  }

  ngOnChanges(changes: SimpleChanges): void {
    // Initialize form if not already initialized
    if (!this.gradeForm) {
      this.initializeForm();
    }
    
    // Watch for grade input changes - handle both initial load and updates
    if (changes['grade']) {
      const previousValue = changes['grade'].previousValue;
      const currentValue = changes['grade'].currentValue;
      
      // If grade changed from null/undefined to a value, populate form
      if (currentValue && !previousValue && this.mode === 'edit') {
        // Use setTimeout to ensure form is fully initialized
        setTimeout(() => {
          this.populateForm();
        }, 0);
      }
      // If grade value changed (different grade selected)
      else if (currentValue && previousValue && currentValue.id !== previousValue.id && this.mode === 'edit') {
        setTimeout(() => {
          this.populateForm();
        }, 0);
      }
      // If grade is set and we're in edit mode
      else if (currentValue && this.mode === 'edit' && this.gradeForm) {
        this.populateForm();
      }
    }
    
    // Watch for mode changes - when switching to edit mode with existing grade
    if (changes['mode']) {
      const previousMode = changes['mode'].previousValue;
      const currentMode = changes['mode'].currentValue;
      
      if (currentMode === 'edit' && previousMode !== 'edit' && this.grade && this.gradeForm) {
        setTimeout(() => {
          this.populateForm();
        }, 0);
      }
    }
    
    // Watch for stageId changes
    if (changes['stageId'] && this.gradeForm) {
      this.gradeForm.patchValue({ stageId: this.stageId });
    }
  }

  private initializeForm(): void {
    this.gradeForm = this.fb.group({
      stageId: [this.stageId || null, Validators.required],
      nameAr: ['', [Validators.required, Validators.maxLength(100)]],
      nameEn: ['', Validators.maxLength(100)],
      sortOrder: [0, [Validators.min(0)]],
      isActive: [true]
    });
  }

  private populateForm(): void {
    if (this.grade && this.gradeForm) {
      this.gradeForm.patchValue({
        stageId: this.grade.stageId || this.stageId || null,
        nameAr: this.grade.nameAr || '',
        nameEn: this.grade.nameEn || '',
        sortOrder: this.grade.sortOrder || 0,
        isActive: this.grade.isActive !== undefined ? this.grade.isActive : true
      }, { emitEvent: false });
    }
  }

  onSubmit(): void {
    if (this.gradeForm.invalid) {
      this.markFormGroupTouched(this.gradeForm);
      return;
    }

    this.saving.set(true);
    const formValue = this.gradeForm.value;
    const dto: GradeUpsertDto = {
      id: this.mode === 'edit' && this.grade ? this.grade.id : undefined,
      stageId: formValue.stageId,
      nameAr: formValue.nameAr.trim(),
      nameEn: formValue.nameEn?.trim() || undefined,
      sortOrder: formValue.sortOrder || 0,
      isActive: formValue.isActive
    };

    this.academicStructureService.upsertGrade(dto).subscribe({
      next: () => {
        this.saving.set(false);
        this.saved.emit();
      },
      error: (err) => {
        this.saving.set(false);
        console.error('Failed to save grade:', err);
        const errorMessage = err.error?.message || 
          this.translateService.instant('gradesAndSections.errors.saveError');
        this.toastService.error(errorMessage);
      }
    });
  }

  onDelete(): void {
    if (!this.grade || this.mode !== 'edit') {
      return;
    }

    const confirmed = confirm(
      this.translateService.instant('gradesAndSections.confirmDeleteGrade')
    );

    if (!confirmed) {
      return;
    }

    this.deleting.set(true);
    this.academicStructureService.deleteGrade(this.grade.id).subscribe({
      next: () => {
        this.deleting.set(false);
        this.deleted.emit();
      },
      error: (err) => {
        this.deleting.set(false);
        console.error('Failed to delete grade:', err);
        
        // Check for 409 Conflict (has sections)
        if (err.status === 409) {
          const errorMessage = err.error?.message || 
            this.translateService.instant('gradesAndSections.errors.cannotDeleteGradeWithSections');
          this.toastService.error(errorMessage);
        } else {
          const errorMessage = err.error?.message || 
            this.translateService.instant('gradesAndSections.errors.deleteError');
          this.toastService.error(errorMessage);
        }
      }
    });
  }

  onCancel(): void {
    this.cancelled.emit();
  }

  isFieldInvalid(fieldName: string): boolean {
    const field = this.gradeForm.get(fieldName);
    return !!(field && field.invalid && (field.dirty || field.touched));
  }

  getFieldError(fieldName: string): string {
    const field = this.gradeForm.get(fieldName);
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
