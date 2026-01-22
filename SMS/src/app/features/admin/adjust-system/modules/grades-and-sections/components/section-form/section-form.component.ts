import { Component, OnInit, Input, Output, EventEmitter, signal, inject, effect } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { AcademicStructureService } from '../../../../../../../core/services/academic-structure.service';
import { ToastService } from '../../../../../../../shared/services/toast.service';
import {
  SectionDto,
  SectionUpsertDto
} from '../../../../../../../core/models/academic-structure.models';

@Component({
  selector: 'app-section-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, TranslateModule],
  templateUrl: './section-form.component.html',
  })
export class SectionFormComponent implements OnInit {
  private fb = inject(FormBuilder);
  private academicStructureService = inject(AcademicStructureService);
  private toastService = inject(ToastService);
  private translateService = inject(TranslateService);

  @Input() gradeId: number | undefined = undefined;
  @Input() section: SectionDto | null = null;
  @Input() mode: 'create' | 'edit' = 'create';
  @Output() saved = new EventEmitter<void>();
  @Output() cancelled = new EventEmitter<void>();
  @Output() deleted = new EventEmitter<void>();

  sectionForm!: FormGroup;
  saving = signal(false);
  deleting = signal(false);

  constructor() {
    // Watch for section changes
    effect(() => {
      if (this.section && this.mode === 'edit') {
        this.populateForm();
      }
    });
  }

  ngOnInit(): void {
    this.initializeForm();
    if (this.mode === 'edit' && this.section) {
      this.populateForm();
    }
  }

  private initializeForm(): void {
    this.sectionForm = this.fb.group({
      gradeId: [this.gradeId || null, Validators.required],
      nameAr: ['', [Validators.required, Validators.maxLength(100)]],
      nameEn: ['', Validators.maxLength(100)],
      buildingName: ['', Validators.maxLength(100)],
      floorNumber: [0, [Validators.min(0)]],
      capacity: [0, [Validators.min(0)]],
      isActive: [true]
    });
  }

  private populateForm(): void {
    if (this.section) {
      this.sectionForm.patchValue({
        gradeId: this.section.gradeId,
        nameAr: this.section.nameAr,
        nameEn: this.section.nameEn || '',
        buildingName: this.section.buildingName || '',
        floorNumber: this.section.floorNumber || 0,
        capacity: this.section.capacity || 0,
        isActive: this.section.isActive
      });
    }
  }

  onSubmit(): void {
    if (this.sectionForm.invalid) {
      this.markFormGroupTouched(this.sectionForm);
      return;
    }

    this.saving.set(true);
    const formValue = this.sectionForm.value;
    const dto: SectionUpsertDto = {
      id: this.mode === 'edit' && this.section ? this.section.id : undefined,
      gradeId: formValue.gradeId,
      nameAr: formValue.nameAr.trim(),
      nameEn: formValue.nameEn?.trim() || undefined,
      buildingName: formValue.buildingName?.trim() || undefined,
      floorNumber: formValue.floorNumber || 0,
      capacity: formValue.capacity || 0,
      isActive: formValue.isActive
    };

    this.academicStructureService.upsertSection(dto).subscribe({
      next: () => {
        this.saving.set(false);
        this.saved.emit();
      },
      error: (err) => {
        this.saving.set(false);
        console.error('Failed to save section:', err);
        const errorMessage = err.error?.message || 
          this.translateService.instant('gradesAndSections.errors.saveError');
        this.toastService.error(errorMessage);
      }
    });
  }

  onDelete(): void {
    if (!this.section || this.mode !== 'edit') {
      return;
    }

    const confirmed = confirm(
      this.translateService.instant('gradesAndSections.confirmDeleteSection')
    );

    if (!confirmed) {
      return;
    }

    this.deleting.set(true);
    this.academicStructureService.deleteSection(this.section.id).subscribe({
      next: () => {
        this.deleting.set(false);
        this.deleted.emit();
      },
      error: (err) => {
        this.deleting.set(false);
        console.error('Failed to delete section:', err);
        const errorMessage = err.error?.message || 
          this.translateService.instant('gradesAndSections.errors.deleteError');
        this.toastService.error(errorMessage);
      }
    });
  }

  onCancel(): void {
    this.cancelled.emit();
  }

  isFieldInvalid(fieldName: string): boolean {
    const field = this.sectionForm.get(fieldName);
    return !!(field && field.invalid && (field.dirty || field.touched));
  }

  getFieldError(fieldName: string): string {
    const field = this.sectionForm.get(fieldName);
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
