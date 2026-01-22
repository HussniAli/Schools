import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, ActivatedRoute, Router } from '@angular/router';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { FeeService } from '../../../../../../core/services/fee.service';
import { ToastService } from '../../../../../../shared/services/toast.service';
import {
  FeeDetailsDto,
  CreateFeeDto,
  UpdateFeeDto,
  FeeType
} from '../../../../../../core/models/fee.models';

@Component({
  selector: 'app-fee-form',
  standalone: true,
  imports: [CommonModule, RouterModule, ReactiveFormsModule, TranslateModule],
  templateUrl: './fee-form.component.html',
  })
export class FeeFormComponent implements OnInit {
  private feeService = inject(FeeService);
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
  feeId = signal<number | null>(null);

  // Form
  feeForm!: FormGroup;

  // FeeType enum for template
  FeeType = FeeType;
  feeTypeOptions = [
    { value: FeeType.Registration, labelKey: 'fees.feeTypeOptions.registration' },
    { value: FeeType.Monthly, labelKey: 'fees.feeTypeOptions.monthly' },
    { value: FeeType.Annual, labelKey: 'fees.feeTypeOptions.annual' },
    { value: FeeType.Exam, labelKey: 'fees.feeTypeOptions.exam' },
    { value: FeeType.Activity, labelKey: 'fees.feeTypeOptions.activity' },
    { value: FeeType.Transportation, labelKey: 'fees.feeTypeOptions.transportation' },
    { value: FeeType.Other, labelKey: 'fees.feeTypeOptions.other' }
  ];

  ngOnInit(): void {
    this.initializeForm();
    
    // Check if we're in edit mode
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.isEditMode.set(true);
      this.feeId.set(+id);
      this.loadFeeDetails(+id);
    }
  }

  private initializeForm(): void {
    this.feeForm = this.fb.group({
      nameAr: ['', [Validators.required, Validators.maxLength(200)]],
      nameEn: ['', [Validators.required, Validators.maxLength(200)]],
      amount: [0, [Validators.required, Validators.min(0.01)]],
      feeType: [FeeType.Registration, Validators.required],
      isActive: [true]
    });
  }

  private loadFeeDetails(id: number): void {
    this.loading.set(true);
    this.error.set(null);

    this.feeService.getById(id).subscribe({
      next: (data: FeeDetailsDto) => {
        this.initializeForm();
        this.feeForm.patchValue({
          nameAr: data.nameAr,
          nameEn: data.nameEn,
          amount: data.amount,
          feeType: data.feeType,
          isActive: data.isActive
        });
        this.loading.set(false);
      },
      error: (err) => {
        let errorMessage = 'Failed to load fee';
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
    if (this.feeForm.invalid) {
      this.markFormGroupTouched(this.feeForm);
      return;
    }

    this.saving.set(true);
    this.error.set(null);

    const formValue = this.feeForm.value;

    if (this.isEditMode()) {
      const dto: UpdateFeeDto = {
        id: this.feeId()!,
        nameAr: formValue.nameAr.trim(),
        nameEn: formValue.nameEn.trim(),
        amount: formValue.amount,
        feeType: formValue.feeType,
        isActive: formValue.isActive
      };

      this.feeService.update(this.feeId()!, dto).subscribe({
        next: () => {
          this.saving.set(false);
          this.toastService.success(this.translateService.instant('fees.messages.updateSuccess'));
          this.router.navigate(['/admin/adjustsystem/fees']);
        },
        error: (err) => {
          this.saving.set(false);
          let errorMessage = 'Failed to update fee';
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
      const dto: CreateFeeDto = {
        nameAr: formValue.nameAr.trim(),
        nameEn: formValue.nameEn.trim(),
        amount: formValue.amount,
        feeType: formValue.feeType,
        isActive: formValue.isActive
      };

      this.feeService.create(dto).subscribe({
        next: () => {
          this.saving.set(false);
          this.toastService.success(this.translateService.instant('fees.messages.createSuccess'));
          this.router.navigate(['/admin/adjustsystem/fees']);
        },
        error: (err) => {
          this.saving.set(false);
          let errorMessage = 'Failed to create fee';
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
    this.router.navigate(['/admin/adjustsystem/fees']);
  }

  private markFormGroupTouched(formGroup: FormGroup): void {
    Object.keys(formGroup.controls).forEach(key => {
      const control = formGroup.get(key);
      control?.markAsTouched();
    });
  }

  getFieldError(fieldName: string): string | null {
    const field = this.feeForm.get(fieldName);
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
    const field = this.feeForm.get(fieldName);
    return !!(field?.invalid && field.touched);
  }
}
