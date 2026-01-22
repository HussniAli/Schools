import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { SchoolInfoService } from '../../../../../core/services/school-info.service';
import { ToastService } from '../../../../../shared/services/toast.service';
import { LanguageService } from '../../../../../shared/services/language.service';
import { SchoolInfoDto, CreateSchoolInfoDto } from '../../../../../core/models/school-info.models';
import { SchoolLogoUploadComponent } from './components/school-logo-upload/school-logo-upload.component';
import { AcademicYearService } from '../../../../../core/services/academic-year.service';
import { HttpClient } from '@angular/common/http';
import { API_CONFIG } from '../../../../../core/config/api.config';
import { of } from 'rxjs';
import { map, catchError } from 'rxjs/operators';

@Component({
  selector: 'app-school-data',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, TranslateModule, SchoolLogoUploadComponent],
  templateUrl: './school-data.component.html',
  })
export class SchoolDataComponent implements OnInit {
  private schoolInfoService = inject(SchoolInfoService);
  private fb = inject(FormBuilder);
  private toastService = inject(ToastService);
  private translateService = inject(TranslateService);
  public languageService = inject(LanguageService);

  // State signals
  loading = signal(false);
  saving = signal(false);
  error = signal<string | null>(null);
  schoolId = signal<number | null>(null);
  schoolInfo = signal<SchoolInfoDto | null>(null);

  // Form
  schoolForm!: FormGroup;
  logoUrl = signal<string | null>(null);
  pendingLogoFile: File | null = null;

  // Lookups
  academicYears = signal<{ id: number; name: string }[]>([]);
  semesters = signal<{ id: number; name: string; academicYearId: number }[]>([]);
  
  private academicYearService = inject(AcademicYearService);
  private http = inject(HttpClient);

  ngOnInit(): void {
    this.initializeForm();
    this.loadLookups();
    this.loadSchoolInfo();
  }

  private initializeForm(): void {
    this.schoolForm = this.fb.group({
      // Basic Information
      schoolNumber: ['', [Validators.required, Validators.maxLength(50)]],
      schoolName: ['', [Validators.required, Validators.maxLength(200)]],
      shortName: ['', [Validators.maxLength(50)]],
      commercialRegisterNumber: ['', [Validators.maxLength(50)]],
      nationalCompanyNumber: ['', [Validators.maxLength(50)]],
      taxNumber: ['', [Validators.maxLength(50)]],
      companyNationality: ['', [Validators.maxLength(100)]],
      establishmentDate: [null],

      // Address Information
      city: ['', [Validators.maxLength(100)]],
      district: ['', [Validators.maxLength(100)]],
      streetName: ['', [Validators.maxLength(200)]],
      phone: ['', [Validators.maxLength(50)]],
      fax: ['', [Validators.maxLength(50)]],
      website: ['', [Validators.maxLength(200)]],
      email: ['', [Validators.email, Validators.maxLength(100)]],

      // Responsible Person Information
      responsibleName: ['', [Validators.maxLength(100)]],
      responsiblePhone: ['', [Validators.maxLength(50)]],
      responsibleEmail: ['', [Validators.email, Validators.maxLength(100)]],
      branchNumber: ['', [Validators.maxLength(50)]],

      // Current Academic Period
      currentAcademicYearId: [null],
      currentSemesterId: [null]
    });

    // Cascade dropdowns - when academic year changes, load its semesters
    this.schoolForm.get('currentAcademicYearId')?.valueChanges.subscribe(academicYearId => {
      if (academicYearId) {
        this.loadSemestersByAcademicYear(academicYearId);
        // Reset semester selection when academic year changes
        this.schoolForm.patchValue({ currentSemesterId: null }, { emitEvent: false });
      } else {
        this.semesters.set([]);
        this.schoolForm.patchValue({ currentSemesterId: null }, { emitEvent: false });
      }
    });
  }

  loadLookups(): void {
    this.loadAcademicYears();
  }

  loadAcademicYears(): void {
    this.academicYearService.getLookup('', 50).subscribe({
      next: (data) => {
        this.academicYears.set(data);
      },
      error: (err) => {
        console.error('Failed to load academic years:', err);
      }
    });
  }

  loadSemestersByAcademicYear(academicYearId: number): void {
    const baseUrl = API_CONFIG.baseUrl;
    this.http.get<{ id: number; name: string; startDate: string; endDate: string; academicYearId: number }[]>(`${baseUrl}/academic-years/${academicYearId}`)
      .pipe(
        map((dto: any) => {
          // Extract semesters from AcademicYearDetailsDto
          if (dto && dto.semesters && Array.isArray(dto.semesters)) {
            return dto.semesters.map((sem: any) => ({
              id: sem.id,
              name: sem.name,
              academicYearId: academicYearId
            }));
          }
          return [];
        }),
        catchError((error) => {
          console.error('Failed to load semesters:', error);
          return of([]);
        })
      )
      .subscribe({
        next: (semesters) => {
          this.semesters.set(semesters);
        }
      });
  }

  loadSchoolInfo(): void {
    this.loading.set(true);
    this.error.set(null);

    this.schoolInfoService.getSchoolInfo().subscribe({
      next: (data) => {
        this.schoolInfo.set(data);
        this.schoolId.set(data.id);
        this.logoUrl.set(data.logoUrl || null);
        this.populateForm(data);
        this.loading.set(false);
      },
      error: (err) => {
        console.error('Failed to load school info:', err);
        // If not found (404), that's okay - it means we're creating new
        if (err.status === 404 || err.status === 400) {
          this.loading.set(false);
          // Clear error for 404 - it's expected when school doesn't exist yet
          this.error.set(null);
        } else {
          const errorMessage = err.error?.message || err.error?.title || this.translateService.instant('schoolData.messages.loadError');
          this.error.set(errorMessage);
          this.loading.set(false);
        }
      }
    });
  }

  private populateForm(data: SchoolInfoDto): void {
    // Convert establishment date from string to Date object if exists
    let establishmentDateValue = null;
    if (data.establishmentDate) {
      const date = new Date(data.establishmentDate);
      if (!isNaN(date.getTime())) {
        establishmentDateValue = date.toISOString().split('T')[0];
      }
    }

    this.schoolForm.patchValue({
      schoolNumber: data.schoolNumber || '',
      schoolName: data.schoolName || '',
      shortName: data.shortName || '',
      commercialRegisterNumber: data.commercialRegisterNumber || '',
      nationalCompanyNumber: data.nationalCompanyNumber || '',
      taxNumber: data.taxNumber || '',
      companyNationality: data.companyNationality || '',
      establishmentDate: establishmentDateValue,

      city: data.city || '',
      district: data.district || '',
      streetName: data.streetName || '',
      phone: data.phone || '',
      fax: data.fax || '',
      website: data.website || '',
      email: data.email || '',

      responsibleName: data.responsibleName || '',
      responsiblePhone: data.responsiblePhone || '',
      responsibleEmail: data.responsibleEmail || '',
      branchNumber: data.branchNumber || '',

      currentAcademicYearId: data.currentAcademicYearId || null,
      currentSemesterId: data.currentSemesterId || null
    });

    // If academic year is set, load its semesters
    if (data.currentAcademicYearId) {
      this.loadSemestersByAcademicYear(data.currentAcademicYearId);
    }
  }

  onLogoUploaded(logoUrl: string): void {
    this.logoUrl.set(logoUrl || null);
  }

  onSubmit(): void {
    if (this.schoolForm.invalid) {
      this.markFormGroupTouched(this.schoolForm);
      return;
    }

    this.saving.set(true);
    this.error.set(null);

    const formValue = this.schoolForm.value;
    const dto: CreateSchoolInfoDto = {
      schoolNumber: formValue.schoolNumber.trim(),
      schoolName: formValue.schoolName.trim(),
      shortName: formValue.shortName?.trim() || undefined,
      commercialRegisterNumber: formValue.commercialRegisterNumber?.trim() || undefined,
      nationalCompanyNumber: formValue.nationalCompanyNumber?.trim() || undefined,
      taxNumber: formValue.taxNumber?.trim() || undefined,
      companyNationality: formValue.companyNationality?.trim() || undefined,
      establishmentDate: formValue.establishmentDate || undefined,

      city: formValue.city?.trim() || undefined,
      district: formValue.district?.trim() || undefined,
      streetName: formValue.streetName?.trim() || undefined,
      phone: formValue.phone?.trim() || undefined,
      fax: formValue.fax?.trim() || undefined,
      website: formValue.website?.trim() || undefined,
      email: formValue.email?.trim() || undefined,

      responsibleName: formValue.responsibleName?.trim() || undefined,
      responsiblePhone: formValue.responsiblePhone?.trim() || undefined,
      responsibleEmail: formValue.responsibleEmail?.trim() || undefined,
      branchNumber: formValue.branchNumber?.trim() || undefined,

      currentAcademicYearId: formValue.currentAcademicYearId || undefined,
      currentSemesterId: formValue.currentSemesterId || undefined
    };

    this.schoolInfoService.saveSchoolInfo(dto).subscribe({
      next: (result) => {
        this.schoolInfo.set(result);
        this.schoolId.set(result.id);
        // Update logo URL if exists
        if (result.logoUrl) {
          this.logoUrl.set(result.logoUrl);
        }
        this.saving.set(false);
        const successMessage = this.translateService.instant('schoolData.messages.saveSuccess');
        this.toastService.success(successMessage);
      },
      error: (err: any) => {
        this.saving.set(false);
        const errorMessage = err.error?.title || err.error?.message || this.translateService.instant('schoolData.messages.saveError');
        this.error.set(errorMessage);
        this.toastService.error(errorMessage);
      }
    });
  }

  private markFormGroupTouched(formGroup: FormGroup): void {
    Object.keys(formGroup.controls).forEach(key => {
      const control = formGroup.get(key);
      control?.markAsTouched();
    });
  }

  getFieldError(fieldName: string): string | null {
    const field = this.schoolForm.get(fieldName);
    if (field?.errors && field.touched) {
      if (field.errors['required']) {
        return this.translateService.instant('common.fieldRequired');
      }
      if (field.errors['maxlength']) {
        return this.translateService.instant('common.maxLength', { max: field.errors['maxlength'].requiredLength });
      }
      if (field.errors['email']) {
        return this.translateService.instant('common.invalidEmail');
      }
    }
    return null;
  }

  isFieldInvalid(fieldName: string): boolean {
    const field = this.schoolForm.get(fieldName);
    return !!(field?.invalid && field.touched);
  }
}
