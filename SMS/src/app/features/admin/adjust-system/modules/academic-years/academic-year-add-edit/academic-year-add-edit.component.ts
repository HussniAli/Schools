import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, ActivatedRoute, Router } from '@angular/router';
import { FormBuilder, FormGroup, FormArray, Validators, ReactiveFormsModule, AbstractControl, ValidationErrors } from '@angular/forms';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { AcademicYearService } from '../../../../../../core/services/academic-year.service';
import { ToastService } from '../../../../../../shared/services/toast.service';
import {
  AcademicYearDetailsDto,
  AddEditAcademicYearCommand,
  SemesterDto,
  ValidationProblemDetails
} from '../../../../../../core/models/academic-year.models';

@Component({
  selector: 'app-academic-year-add-edit',
  standalone: true,
  imports: [CommonModule, RouterModule, ReactiveFormsModule, TranslateModule],
  templateUrl: './academic-year-add-edit.component.html',
  })
export class AcademicYearAddEditComponent implements OnInit {
  private academicYearService = inject(AcademicYearService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private fb = inject(FormBuilder);
  private toastService = inject(ToastService);
  private translateService = inject(TranslateService);

  // State signals
  loading = signal(false);
  saving = signal(false);
  error = signal<string | null>(null);
  validationErrors = signal<Record<string, string[]>>({});
  isEditMode = signal(false);
  academicYearId = signal<number | null>(null);

  // Form
  academicYearForm!: FormGroup;

  get semestersFormArray(): FormArray {
    return this.academicYearForm.get('semesters') as FormArray;
  }

  ngOnInit(): void {
    this.initializeForm();
    
    // Check if we're in edit mode
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.isEditMode.set(true);
      this.academicYearId.set(+id);
      this.loadAcademicYear(+id);
    }
  }

  private initializeForm(): void {
    this.academicYearForm = this.fb.group({
      name: ['', [Validators.required, Validators.maxLength(200)]],
      startDate: ['', [Validators.required]],
      endDate: ['', [Validators.required]],
      isCurrentYear: [false],
      semesters: this.fb.array([])
    });

    // Add custom validator for date range
    this.academicYearForm.addValidators(this.dateRangeValidator);
  }

  private dateRangeValidator = (control: AbstractControl): ValidationErrors | null => {
    const form = control as FormGroup;
    const startDate = form.get('startDate')?.value;
    const endDate = form.get('endDate')?.value;

    if (startDate && endDate && new Date(startDate) > new Date(endDate)) {
      return { dateRange: true };
    }
    return null;
  }

  private loadAcademicYear(id: number): void {
    this.loading.set(true);
    this.error.set(null);

    this.academicYearService.getById(id).subscribe({
      next: (data: AcademicYearDetailsDto) => {
        this.populateForm(data);
        this.loading.set(false);
      },
      error: (err) => {
        if (err.status === 404) {
          this.error.set(this.translateService.instant('academicYears.notFound'));
        } else {
          this.error.set(err.message || this.translateService.instant('academicYears.loadError'));
        }
        this.loading.set(false);
      }
    });
  }

  private populateForm(data: AcademicYearDetailsDto): void {
    // Format dates for input (YYYY-MM-DD)
    const formatDateForInput = (dateString: string): string => {
      const date = new Date(dateString);
      return date.toISOString().split('T')[0];
    };

    this.academicYearForm.patchValue({
      name: data.name,
      startDate: formatDateForInput(data.startDate),
      endDate: formatDateForInput(data.endDate),
      isCurrentYear: data.isCurrentYear
    });

    // Clear existing semesters and add loaded ones
    this.semestersFormArray.clear();
    data.semesters.forEach(semester => {
      this.addSemester({
        id: semester.id,
        name: semester.name,
        startDate: formatDateForInput(semester.startDate),
        endDate: formatDateForInput(semester.endDate),
        academicYearId: semester.academicYearId
      });
    });
  }

  addSemester(semester?: Partial<SemesterDto>): void {
    const semesterGroup = this.fb.group({
      id: [semester?.id || 0],
      name: [semester?.name || '', [Validators.required]],
      startDate: [semester?.startDate || '', [Validators.required]],
      endDate: [semester?.endDate || '', [Validators.required]],
      academicYearId: [semester?.academicYearId || 0]
    });

    // Add date range validator for semester
    semesterGroup.addValidators((control: AbstractControl): ValidationErrors | null => {
      const form = control as FormGroup;
      const startDate = form.get('startDate')?.value;
      const endDate = form.get('endDate')?.value;
      if (startDate && endDate && new Date(startDate) > new Date(endDate)) {
        return { dateRange: true };
      }
      return null;
    });

    this.semestersFormArray.push(semesterGroup);
  }

  removeSemester(index: number): void {
    this.semestersFormArray.removeAt(index);
  }

  onSubmit(): void {
    if (this.academicYearForm.invalid) {
      this.markFormGroupTouched(this.academicYearForm);
      return;
    }

    this.saving.set(true);
    this.error.set(null);
    this.validationErrors.set({});

    const formValue = this.academicYearForm.value;
    const command: AddEditAcademicYearCommand = {
      id: this.isEditMode() ? (this.academicYearId() || 0) : 0,
      name: formValue.name.trim(),
      startDate: formValue.startDate,
      endDate: formValue.endDate,
      isCurrentYear: formValue.isCurrentYear || false,
      semesters: formValue.semesters.map((s: any) => ({
        id: s.id || 0,
        name: s.name.trim(),
        startDate: s.startDate,
        endDate: s.endDate,
        academicYearId: this.isEditMode() ? (this.academicYearId() || 0) : 0
      }))
    };

    this.academicYearService.addEdit(command).subscribe({
      next: (result) => {
        this.saving.set(false);
        // Show success toast
        const successMessage = this.isEditMode() 
          ? this.translateService.instant('academicYears.editSuccess')
          : this.translateService.instant('academicYears.addSuccess');
        this.toastService.success(successMessage);
        // Navigate back to list - use absolute path
        this.router.navigate(['/academic-years']);
      },
      error: (err: ValidationProblemDetails) => {
        this.saving.set(false);
        if (err.errors) {
          this.validationErrors.set(err.errors);
        } else {
          const errorMessage = err.title || this.translateService.instant('academicYears.saveError');
          this.error.set(errorMessage);
          this.toastService.error(errorMessage);
        }
      }
    });
  }

  onCancel(): void {
    // Navigate back to list - use absolute path
    this.router.navigate(['/academic-years']);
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
    const field = this.academicYearForm.get(fieldName);
    if (field?.errors && field.touched) {
      if (field.errors['required']) {
        return this.translateService.instant('common.fieldRequired');
      }
      if (field.errors['maxlength']) {
        return this.translateService.instant('common.maxLength', { max: field.errors['maxlength'].requiredLength });
      }
    }
    
    // Check validation errors from server
    const serverErrors = this.validationErrors();
    if (serverErrors[fieldName] && serverErrors[fieldName].length > 0) {
      return serverErrors[fieldName][0];
    }
    
    return null;
  }

  getSemesterFieldError(index: number, fieldName: string): string | null {
    const semesterGroup = this.semestersFormArray.at(index) as FormGroup;
    const field = semesterGroup?.get(fieldName);
    if (field?.errors && field.touched) {
      if (field.errors['required']) {
        return this.translateService.instant('common.fieldRequired');
      }
      if (field.errors['dateRange']) {
        return this.translateService.instant('academicYears.dateRangeError');
      }
    }
    return null;
  }

  isFieldInvalid(fieldName: string): boolean {
    const field = this.academicYearForm.get(fieldName);
    return !!(field?.invalid && field.touched);
  }

  isSemesterFieldInvalid(index: number, fieldName: string): boolean {
    const semesterGroup = this.semestersFormArray.at(index) as FormGroup;
    const field = semesterGroup?.get(fieldName);
    return !!(field?.invalid && field.touched);
  }
}
