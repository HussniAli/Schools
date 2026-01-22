import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router, ActivatedRoute } from '@angular/router';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { TeacherService } from '../../../../../core/services/teacher.service';
import { TeacherDetails, TeacherUpsert } from '../../../../../core/models/teacher.models';
import { ToastService } from '../../../../../shared/services/toast.service';
import { LanguageService } from '../../../../../shared/services/language.service';

@Component({
  selector: 'app-teacher-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, TranslateModule],
  templateUrl: './teacher-form.component.html',
  })
export class TeacherFormComponent implements OnInit {
  private fb = inject(FormBuilder);
  private teacherService = inject(TeacherService);
  private toastService = inject(ToastService);
  private translateService = inject(TranslateService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);
  public languageService = inject(LanguageService);

  teacherForm!: FormGroup;
  mode: 'add' | 'edit' | 'view' = 'add';
  teacherId?: number;
  saving = signal(false);
  loading = signal(false);
  submitted = signal(false);

  ngOnInit(): void {
    const url = this.route.snapshot.url;
    const routePath = this.route.snapshot.routeConfig?.path || '';
    
    if (routePath.includes('view') || url.some(segment => segment.path === 'view')) {
      this.mode = 'view';
    } else if (routePath.includes('edit') || url.some(segment => segment.path === 'edit')) {
      this.mode = 'edit';
    } else {
      this.mode = 'add';
    }

    this.initializeForm();

    if (this.mode === 'edit' || this.mode === 'view') {
      const idParam = this.route.snapshot.paramMap.get('id');
      if (idParam) {
        this.teacherId = +idParam;
        this.loadTeacher();
      } else {
        console.error('Teacher ID is missing from route parameters');
        this.toastService.error(this.translateService.instant('teachers.teacherIdMissing'));
        this.router.navigate(['/admin/users/teachers']);
      }
    }
  }

  initializeForm(): void {
    this.teacherForm = this.fb.group({
      // Personal Information
      firstName: ['', [Validators.required]],
      middleName: [''],
      lastName: ['', [Validators.required]],
      dateOfBirth: [''],
      address: [''],
      
      // Professional Information
      employeeNumber: ['', [Validators.required]],
      specialization: [''],
      hireDate: [''],
      qualifications: [''],
      
      // Contact Information
      email: ['', [Validators.email]],
      phoneNumber: ['']
    });

    if (this.mode === 'view') {
      this.teacherForm.disable();
    }
  }

  loadTeacher(): void {
    if (!this.teacherId) return;

    this.loading.set(true);
    this.teacherService.getById(this.teacherId).subscribe({
      next: (teacher) => {
        this.teacherForm.patchValue({
          firstName: teacher.firstName,
          middleName: teacher.middleName,
          lastName: teacher.lastName,
          dateOfBirth: teacher.dateOfBirth ? teacher.dateOfBirth.split('T')[0] : '',
          address: teacher.address,
          employeeNumber: teacher.employeeNumber,
          specialization: teacher.specialization,
          hireDate: teacher.hireDate ? teacher.hireDate.split('T')[0] : '',
          qualifications: teacher.qualifications,
          email: teacher.email,
          phoneNumber: teacher.phoneNumber
        });
        this.loading.set(false);
      },
      error: (err) => {
        let errorMessage = this.translateService.instant('teachers.loadError');
        if (err.error?.message) {
          errorMessage = err.error.message;
        }
        this.toastService.error(errorMessage);
        this.loading.set(false);
        this.router.navigate(['/admin/users/teachers']);
      }
    });
  }

  onSubmit(): void {
    if (this.mode === 'view') return;

    this.submitted.set(true);

    if (this.teacherForm.invalid) {
      this.toastService.error(this.translateService.instant('teachers.fillRequiredFields'));
      return;
    }

    this.saving.set(true);

    const formValue = this.teacherForm.value;
    const dto: TeacherUpsert = {
      id: this.mode === 'edit' ? this.teacherId : undefined,
      firstName: formValue.firstName,
      middleName: formValue.middleName,
      lastName: formValue.lastName,
      dateOfBirth: formValue.dateOfBirth || undefined,
      address: formValue.address,
      employeeNumber: formValue.employeeNumber,
      specialization: formValue.specialization,
      hireDate: formValue.hireDate || undefined,
      qualifications: formValue.qualifications,
      email: formValue.email,
      phoneNumber: formValue.phoneNumber
    };

    this.teacherService.upsert(dto).subscribe({
      next: (result) => {
        const message = this.mode === 'edit' 
          ? this.translateService.instant('teachers.updatedSuccessfully')
          : this.translateService.instant('teachers.createdSuccessfully');
        this.toastService.success(message);
        this.router.navigate(['/admin/users/teachers']);
      },
      error: (err) => {
        let errorMessage = this.translateService.instant('teachers.saveError');
        if (err.error?.message) {
          errorMessage = err.error.message;
        } else if (err.error?.errors && Array.isArray(err.error.errors)) {
          errorMessage = err.error.errors.join(', ');
        }
        this.toastService.error(errorMessage);
        this.saving.set(false);
      }
    });
  }

  onCancel(): void {
    this.router.navigate(['/admin/users/teachers']);
  }

  isFieldInvalid(fieldName: string): boolean {
    const field = this.teacherForm.get(fieldName);
    return !!(field && field.invalid && (field.touched || this.submitted()));
  }

  getFieldError(fieldName: string): string {
    const field = this.teacherForm.get(fieldName);
    if (field && field.errors) {
      if (field.errors['required']) {
        return this.translateService.instant('teachers.fieldRequired');
      }
      if (field.errors['email']) {
        return this.translateService.instant('teachers.invalidEmail');
      }
    }
    return '';
  }
}
