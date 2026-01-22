import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, ActivatedRoute, Router } from '@angular/router';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { SubjectService } from '../../../../../../core/services/subject.service';
import { ToastService } from '../../../../../../shared/services/toast.service';
import {
  SubjectDetailsDto,
  CreateSubjectDto,
  UpdateSubjectDto,
  SubjectType
} from '../../../../../../core/models/subject.models';

@Component({
  selector: 'app-subject-form',
  standalone: true,
  imports: [CommonModule, RouterModule, ReactiveFormsModule, TranslateModule],
  templateUrl: './subject-form.component.html',
  })
export class SubjectFormComponent implements OnInit {
  private subjectService = inject(SubjectService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private toastService = inject(ToastService);
  private translateService = inject(TranslateService);
  private fb = inject(FormBuilder);

  // State signals
  loading = signal(false);
  saving = signal(false);
  error = signal<string | null>(null);
  isEditMode = signal(false);
  subjectId = signal<number | null>(null);

  // Form
  subjectForm!: FormGroup;

  // SubjectType enum for template
  SubjectType = SubjectType;
  subjectTypeOptions = [
    { value: SubjectType.Scientific, labelKey: 'subjects.subjectTypeOptions.scientific' },
    { value: SubjectType.Literary, labelKey: 'subjects.subjectTypeOptions.literary' }
  ];

  ngOnInit(): void {
    this.initializeForm();
    
    // Check if we're in edit mode
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.isEditMode.set(true);
      this.subjectId.set(+id);
      this.loadSubjectDetails(+id);
    }
  }

  private initializeForm(): void {
    this.subjectForm = this.fb.group({
      code: ['', [Validators.required, Validators.maxLength(50)]],
      nameAr: ['', [Validators.required, Validators.maxLength(200)]],
      nameEn: ['', [Validators.required, Validators.maxLength(200)]],
      shortName: ['', [Validators.required, Validators.maxLength(50)]],
      subjectType: [SubjectType.Scientific, Validators.required],
      subSubjectsCount: [0, [Validators.required, Validators.min(0)]],
      isActive: [true],
      descriptionEn: [''],
      descriptionAr: ['']
    });
  }

  private loadSubjectDetails(id: number): void {
    this.loading.set(true);
    this.error.set(null);

    this.subjectService.getById(id).subscribe({
      next: (data: SubjectDetailsDto) => {
        this.initializeForm();
        this.subjectForm.patchValue({
          code: data.code,
          nameAr: data.nameAr,
          nameEn: data.nameEn,
          shortName: data.shortName,
          subjectType: data.subjectType,
          subSubjectsCount: data.subSubjectsCount,
          isActive: data.isActive,
          descriptionEn: data.descriptionEn || '',
          descriptionAr: data.descriptionAr || ''
        });
        this.loading.set(false);
      },
      error: (err) => {
        let errorMessage = 'Failed to load subject';
        if (err.error) {
          if (typeof err.error === 'string') {
            errorMessage = err.error;
          } else if (err.error.message) {
            errorMessage = err.error.message;
          } else if (err.error.errors && Array.isArray(err.error.errors) && err.error.errors.length > 0) {
            errorMessage = err.error.errors[0];
          }
        } else if (err.message) {
          errorMessage = err.message;
        }
        this.error.set(errorMessage);
        this.toastService.error(errorMessage);
        this.loading.set(false);
      }
    });
  }

  onSubmit(): void {
    if (this.subjectForm.invalid) {
      this.markFormGroupTouched(this.subjectForm);
      return;
    }

    this.saving.set(true);
    this.error.set(null);

    const formValue = this.subjectForm.value;

    if (this.isEditMode()) {
      const dto: UpdateSubjectDto = {
        id: this.subjectId()!,
        code: formValue.code.trim(),
        nameAr: formValue.nameAr.trim(),
        nameEn: formValue.nameEn.trim(),
        shortName: formValue.shortName.trim(),
        subjectType: formValue.subjectType,
        subSubjectsCount: formValue.subSubjectsCount,
        isActive: formValue.isActive,
        descriptionEn: formValue.descriptionEn?.trim() || undefined,
        descriptionAr: formValue.descriptionAr?.trim() || undefined
      };

      this.subjectService.update(this.subjectId()!, dto).subscribe({
        next: () => {
          this.saving.set(false);
          this.toastService.success(this.translateService.instant('subjects.messages.updateSuccess'));
          this.router.navigate(['/admin/adjustsystem/subjects']);
        },
        error: (err) => {
          this.saving.set(false);
          let errorMessage = 'Failed to update subject';
          if (err.error) {
            if (typeof err.error === 'string') {
              errorMessage = err.error;
            } else if (err.error.message) {
              errorMessage = err.error.message;
            } else if (err.error.errors && Array.isArray(err.error.errors) && err.error.errors.length > 0) {
              errorMessage = err.error.errors[0];
            }
          } else if (err.message) {
            errorMessage = err.message;
          }
          this.error.set(errorMessage);
          this.toastService.error(errorMessage);
        }
      });
    } else {
      const dto: CreateSubjectDto = {
        code: formValue.code.trim(),
        nameAr: formValue.nameAr.trim(),
        nameEn: formValue.nameEn.trim(),
        shortName: formValue.shortName.trim(),
        subjectType: formValue.subjectType,
        subSubjectsCount: formValue.subSubjectsCount,
        isActive: formValue.isActive,
        descriptionEn: formValue.descriptionEn?.trim() || undefined,
        descriptionAr: formValue.descriptionAr?.trim() || undefined
      };

      this.subjectService.create(dto).subscribe({
        next: () => {
          this.saving.set(false);
          this.toastService.success(this.translateService.instant('subjects.messages.createSuccess'));
          this.router.navigate(['/admin/adjustsystem/subjects']);
        },
        error: (err) => {
          this.saving.set(false);
          let errorMessage = 'Failed to create subject';
          if (err.error) {
            if (typeof err.error === 'string') {
              errorMessage = err.error;
            } else if (err.error.message) {
              errorMessage = err.error.message;
            } else if (err.error.errors && Array.isArray(err.error.errors) && err.error.errors.length > 0) {
              errorMessage = err.error.errors[0];
            }
          } else if (err.message) {
            errorMessage = err.message;
          }
          this.error.set(errorMessage);
          this.toastService.error(errorMessage);
        }
      });
    }
  }

  onCancel(): void {
    this.router.navigate(['/admin/adjustsystem/subjects']);
  }

  private markFormGroupTouched(formGroup: FormGroup): void {
    Object.keys(formGroup.controls).forEach(key => {
      const control = formGroup.get(key);
      control?.markAsTouched();
    });
  }

  getFieldError(fieldName: string): string | null {
    const field = this.subjectForm.get(fieldName);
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
    }
    return null;
  }

  isFieldInvalid(fieldName: string): boolean {
    const field = this.subjectForm.get(fieldName);
    return !!(field?.invalid && field.touched);
  }

}
