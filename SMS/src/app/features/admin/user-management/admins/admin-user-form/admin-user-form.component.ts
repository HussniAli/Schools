import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router, ActivatedRoute } from '@angular/router';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { AdminUserService } from '../../../../../core/services/admin-user.service';
import { AdminUserDetails, AdminUserUpsert } from '../../../../../core/models/admin-user.models';
import { ToastService } from '../../../../../shared/services/toast.service';
import { LanguageService } from '../../../../../shared/services/language.service';

@Component({
  selector: 'app-admin-user-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, TranslateModule],
  templateUrl: './admin-user-form.component.html',
  })
export class AdminUserFormComponent implements OnInit {
  private fb = inject(FormBuilder);
  private adminUserService = inject(AdminUserService);
  private toastService = inject(ToastService);
  private translateService = inject(TranslateService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);
  public languageService = inject(LanguageService);

  adminUserForm!: FormGroup;
  mode: 'add' | 'edit' | 'view' = 'add';
  adminUserId?: string;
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
        this.adminUserId = idParam;
        this.loadAdminUser();
      } else {
        console.error('Admin user ID is missing from route parameters');
        this.toastService.error(this.translateService.instant('adminUsers.adminUserIdMissing'));
        this.router.navigate(['/admin/users/admins']);
      }
    }
  }

  initializeForm(): void {
    this.adminUserForm = this.fb.group({
      // Personal Information
      firstName: ['', [Validators.required]],
      middleName: [''],
      lastName: ['', [Validators.required]],
      dateOfBirth: [''],
      address: [''],
      
      // Account Information
      email: ['', [Validators.required, Validators.email]],
      phoneNumber: [''],
      password: ['', this.mode === 'add' ? [Validators.required, Validators.minLength(6)] : []],
      preferredLanguage: ['en']
    });

    if (this.mode === 'view') {
      this.adminUserForm.disable();
    }
  }

  loadAdminUser(): void {
    if (!this.adminUserId) return;

    this.loading.set(true);
    this.adminUserService.getById(this.adminUserId).subscribe({
      next: (adminUser) => {
        this.adminUserForm.patchValue({
          firstName: adminUser.firstName,
          middleName: adminUser.middleName,
          lastName: adminUser.lastName,
          dateOfBirth: adminUser.dateOfBirth ? adminUser.dateOfBirth.split('T')[0] : '',
          address: adminUser.address,
          email: adminUser.email,
          phoneNumber: adminUser.phoneNumber,
          preferredLanguage: adminUser.preferredLanguage || 'en'
        });
        // Remove password requirement for edit mode
        this.adminUserForm.get('password')?.clearValidators();
        this.adminUserForm.get('password')?.updateValueAndValidity();
        this.loading.set(false);
      },
      error: (err) => {
        let errorMessage = this.translateService.instant('adminUsers.loadError');
        if (err.error?.message) {
          errorMessage = err.error.message;
        }
        this.toastService.error(errorMessage);
        this.loading.set(false);
        this.router.navigate(['/admin/users/admins']);
      }
    });
  }

  onSubmit(): void {
    if (this.mode === 'view') return;

    this.submitted.set(true);

    if (this.adminUserForm.invalid) {
      this.toastService.error(this.translateService.instant('adminUsers.fillRequiredFields'));
      return;
    }

    this.saving.set(true);

    const formValue = this.adminUserForm.value;
    const dto: AdminUserUpsert = {
      id: this.mode === 'edit' ? this.adminUserId : undefined,
      firstName: formValue.firstName,
      middleName: formValue.middleName,
      lastName: formValue.lastName,
      dateOfBirth: formValue.dateOfBirth || undefined,
      address: formValue.address,
      email: formValue.email,
      phoneNumber: formValue.phoneNumber,
      password: formValue.password || undefined,
      preferredLanguage: formValue.preferredLanguage || 'en'
    };

    this.adminUserService.upsert(dto).subscribe({
      next: (result) => {
        const message = this.mode === 'edit' 
          ? this.translateService.instant('adminUsers.updatedSuccessfully')
          : this.translateService.instant('adminUsers.createdSuccessfully');
        this.toastService.success(message);
        this.router.navigate(['/admin/users/admins']);
      },
      error: (err) => {
        let errorMessage = this.translateService.instant('adminUsers.saveError');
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
    this.router.navigate(['/admin/users/admins']);
  }

  isFieldInvalid(fieldName: string): boolean {
    const field = this.adminUserForm.get(fieldName);
    return !!(field && field.invalid && (field.touched || this.submitted()));
  }

  getFieldError(fieldName: string): string {
    const field = this.adminUserForm.get(fieldName);
    if (field && field.errors) {
      if (field.errors['required']) {
        return this.translateService.instant('adminUsers.fieldRequired');
      }
      if (field.errors['email']) {
        return this.translateService.instant('adminUsers.invalidEmail');
      }
      if (field.errors['minlength']) {
        return this.translateService.instant('adminUsers.passwordMinLength');
      }
    }
    return '';
  }
}
