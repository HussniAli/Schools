import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router, ActivatedRoute } from '@angular/router';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { StudentService } from '../../../../../core/services/student.service';
import { StudentDetails, StudentUpsert, StudentSectionUpsert, Lookup } from '../../../../../core/models/student.models';
import { StudentPhotoUploadComponent } from '../components/student-photo-upload/student-photo-upload.component';
import { ToastService } from '../../../../../shared/services/toast.service';
import { LanguageService } from '../../../../../shared/services/language.service';
import { GradeService } from '../../../../../core/services/grade.service';
import { EducationalStageService } from '../../../../../core/services/educational-stage.service';
import { AcademicYearService } from '../../../../../core/services/academic-year.service';
import { AcademicStructureService } from '../../../../../core/services/academic-structure.service';

@Component({
  selector: 'app-student-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, TranslateModule, StudentPhotoUploadComponent],
  templateUrl: './student-form.component.html',
  })
export class StudentFormComponent implements OnInit {
  private fb = inject(FormBuilder);
  private studentService = inject(StudentService);
  private gradeService = inject(GradeService);
  private stageService = inject(EducationalStageService);
  private academicYearService = inject(AcademicYearService);
  private academicStructureService = inject(AcademicStructureService);
  private toastService = inject(ToastService);
  private translateService = inject(TranslateService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);
  public languageService = inject(LanguageService);

  studentForm!: FormGroup;
  mode: 'add' | 'edit' | 'view' = 'add';
  studentId?: number;
  activeSectionId?: number;
  saving = signal(false);
  loading = signal(false);
  submitted = signal(false);

  // Lookups
  genders = signal<Lookup[]>([]);
  nationalities = signal<Lookup[]>([]);
  religions = signal<Lookup[]>([]);
  studentResidences = signal<Lookup[]>([]);
  schools = signal<{ id: number; name: string }[]>([]);
  academicYears = signal<{ id: number; name: string }[]>([]);
  semesters = signal<{ id: number; name: string; academicYearId: number }[]>([]);
  stages = signal<{ id: number; nameAr: string; name?: string }[]>([]);
  grades = signal<{ id: number; nameAr: string; name?: string; stageId: number }[]>([]);
  sections = signal<{ id: number; nameAr: string; name?: string; gradeId: number }[]>([]);

  photoUrl = signal<string | undefined>(undefined);

  ngOnInit(): void {
    const routeData = this.route.snapshot.data;
    const url = this.route.snapshot.url;
    const routePath = this.route.snapshot.routeConfig?.path || '';
    
    // Check if route path contains 'view' or 'edit', or check URL segments
    if (routePath.includes('view') || url.some(segment => segment.path === 'view')) {
      this.mode = 'view';
    } else if (routePath.includes('edit') || url.some(segment => segment.path === 'edit')) {
      this.mode = 'edit';
    } else {
      this.mode = 'add';
    }

    this.initializeForm();
    this.loadLookups();

    if (this.mode === 'edit' || this.mode === 'view') {
      const idParam = this.route.snapshot.paramMap.get('id');
      if (idParam) {
        this.studentId = +idParam;
        this.loadStudent();
      } else {
        console.error('Student ID is missing from route parameters');
        this.toastService.error('معرف الطالب غير موجود');
        this.router.navigate(['/admin/users/students']);
      }
    }
  }

  initializeForm(): void {
    this.studentForm = this.fb.group({
      // Personal Information
      firstName: ['', [Validators.required]],
      secondName: [''],
      thirdName: [''],
      fourthName: [''],
      genderId: [null, [Validators.required]],
      nationalityId: [null, [Validators.required]],
      religionId: [null],
      nationalId: ['', [Validators.required]],
      birthDate: ['', [Validators.required]],
      birthPlace: [''],
      idNumber: [''],
      idIssueDate: [''],
      idExpireDate: [''],
      idIssuePlace: [''],
      district: [''],
      street: [''],
      building: [''],
      apartment: [''],
      studentResidenceId: [null],
      email: [''],
      phoneNumber: [''],
      
      // Emergency Contact
      emergencyName: ['', [Validators.required]],
      emergencyRelation: ['', [Validators.required]],
      emergencyPhone: ['', [Validators.required]],
      emergencyAddress: [''],
      
      // Student File
      schoolId: [null, [Validators.required]],
      academicYearId: [null, [Validators.required]],
      semesterId: [null],
      stageId: [null, [Validators.required]],
      gradeId: [null, [Validators.required]],
      sectionId: [null, [Validators.required]],
      seatNumber: [''],
      enrollmentDate: ['', [Validators.required]]
    });

    // Cascade dropdowns
    this.studentForm.get('academicYearId')?.valueChanges.subscribe(academicYearId => {
      if (academicYearId) {
        this.loadSemestersByAcademicYear(academicYearId);
        this.studentForm.patchValue({ semesterId: null });
      }
    });

    this.studentForm.get('stageId')?.valueChanges.subscribe(stageId => {
      if (stageId) {
        this.loadGradesByStage(stageId);
        this.studentForm.patchValue({ gradeId: null, sectionId: null });
      }
    });

    this.studentForm.get('gradeId')?.valueChanges.subscribe(gradeId => {
      if (gradeId) {
        this.loadSectionsByGrade(gradeId);
        this.studentForm.patchValue({ sectionId: null });
      }
    });
  }

  loadLookups(): void {
    this.studentService.getGenders().subscribe(data => this.genders.set(data));
    this.studentService.getNationalities().subscribe(data => this.nationalities.set(data));
    this.studentService.getReligions().subscribe(data => this.religions.set(data));
    this.studentService.getStudentResidences().subscribe(data => this.studentResidences.set(data));
    
    // Load schools, academic years, stages
    this.loadSchools();
    this.loadAcademicYears();
    this.loadStages();
  }

  loadSchools(): void {
    // TODO: Implement school service/lookup
    this.schools.set([{ id: 1, name: 'المدرسة الافتراضية' }]);
  }

  loadAcademicYears(): void {
    this.academicYearService.getLookup('', 50).subscribe(data => {
      this.academicYears.set(data);
    });
  }

  loadStages(): void {
    this.stageService.getLookup().subscribe(data => {
      this.stages.set(data.map(s => ({ id: s.id, nameAr: s.nameAr, name: s.name })));
    });
  }

  loadGradesByStage(stageId: number): void {
    this.gradeService.getLookup(stageId).subscribe(data => {
      this.grades.set(data.map(g => ({ id: g.id, nameAr: g.nameAr, name: g.name, stageId: stageId })));
    });
  }

  loadSemestersByAcademicYear(academicYearId: number, semesterIdToSet?: number | null): void {
    if (!academicYearId) {
      this.semesters.set([]);
      return;
    }
    // TODO: Implement semester service/lookup by academic year
    // For now, try to get academic year details which might include semesters
    this.academicYearService.getById(academicYearId).subscribe({
      next: (academicYear) => {
        if (academicYear.semesters && academicYear.semesters.length > 0) {
          this.semesters.set(academicYear.semesters.map((s, index) => {
            // Use semester name if available and valid, otherwise generate a default name
            let semesterName = '';
            if (s.name && typeof s.name === 'string' && s.name.trim()) {
              const trimmedName = s.name.trim();
              // Check if the name is just a number (likely an ID mistakenly used as name)
              if (!/^\d+$/.test(trimmedName)) {
                semesterName = trimmedName;
              } else {
                // Name is just a number, use default
                semesterName = `الفصل الدراسي ${index + 1}`;
              }
            } else {
              // Generate default name: "الفصل الدراسي 1", "الفصل الدراسي 2", etc.
              semesterName = `الفصل الدراسي ${index + 1}`;
            }
            return { 
              id: s.id, 
              name: semesterName, 
              academicYearId: academicYearId 
            };
          }));
          
          // Set semesterId after semesters are loaded
          if (semesterIdToSet !== undefined && semesterIdToSet !== null) {
            // Use setTimeout to ensure the form control is ready
            setTimeout(() => {
              this.studentForm.patchValue({ semesterId: semesterIdToSet }, { emitEvent: false });
            }, 0);
          }
        } else {
          this.semesters.set([]);
        }
      },
      error: (err) => {
        console.error('Failed to load semesters:', err);
        this.semesters.set([]);
      }
    });
  }

  loadSectionsByGrade(gradeId: number): void {
    if (!gradeId) {
      this.sections.set([]);
      return;
    }
    this.academicStructureService.getSectionsByGrade(gradeId).subscribe({
      next: (sections) => {
        this.sections.set(sections.map(s => ({ id: s.id, nameAr: s.nameAr || '', name: s.name, gradeId: s.gradeId })));
      },
      error: (err) => {
        console.error('Failed to load sections:', err);
        this.sections.set([]);
      }
    });
  }

  loadStudent(): void {
    if (!this.studentId) return;

    this.loading.set(true);
    this.submitted.set(false); // Reset submitted flag when loading student
    this.studentService.getById(this.studentId).subscribe({
      next: (student) => {
        this.populateForm(student);
        this.photoUrl.set(student.photoUrl);
        // Store active section ID for updates
        if (student.activeStudentSection) {
          this.activeSectionId = student.activeStudentSection.id;
        }
        this.loading.set(false);
      },
      error: (err) => {
        this.toastService.error('فشل تحميل بيانات الطالب');
        this.loading.set(false);
      }
    });
  }

  populateForm(student: StudentDetails): void {
    this.submitted.set(false); // Reset submitted flag when populating form
    
    // Get semesterId from activeStudentSection first, then fallback to student.semesterId
    const activeSection = student.activeStudentSection || (student.studentSections && student.studentSections.find((ss: any) => ss.isActive));
    const semesterId = activeSection?.semesterId ?? student.semesterId;
    const academicYearId = activeSection?.academicYearId ?? student.academicYearId;
    const stageId = activeSection?.stageId ?? student.stageId;
    const gradeId = activeSection?.gradeId ?? student.gradeId;
    const sectionId = activeSection?.sectionId ?? student.sectionId;
    const schoolId = activeSection?.schoolId ?? student.schoolId;
    const seatNumber = activeSection?.seatNumber ?? student.seatNumber;
    const enrollmentDate = activeSection?.enrollmentDate ?? student.enrollmentDate;

    this.studentForm.patchValue({
      firstName: student.firstName,
      secondName: student.secondName,
      thirdName: student.thirdName,
      fourthName: student.fourthName,
      genderId: student.genderId,
      nationalityId: student.nationalityId,
      religionId: student.religionId,
      nationalId: student.nationalId,
      birthDate: student.birthDate ? student.birthDate.split('T')[0] : '',
      birthPlace: student.birthPlace,
      idNumber: student.idNumber,
      idIssueDate: student.idIssueDate ? student.idIssueDate.split('T')[0] : '',
      idExpireDate: student.idExpireDate ? student.idExpireDate.split('T')[0] : '',
      idIssuePlace: student.idIssuePlace,
      district: student.district,
      street: student.street,
      building: student.building,
      apartment: student.apartment,
      studentResidenceId: student.studentResidenceId,
      email: student.email,
      phoneNumber: student.phoneNumber,
      emergencyName: student.emergencyName,
      emergencyRelation: student.emergencyRelation,
      emergencyPhone: student.emergencyPhone,
      emergencyAddress: student.emergencyAddress,
      schoolId: schoolId,
      academicYearId: academicYearId,
      semesterId: null, // Will be set after semesters are loaded
      stageId: stageId,
      gradeId: gradeId,
      sectionId: sectionId,
      seatNumber: seatNumber,
      enrollmentDate: enrollmentDate ? (typeof enrollmentDate === 'string' ? enrollmentDate.split('T')[0] : new Date(enrollmentDate).toISOString().split('T')[0]) : ''
    });

    if (this.mode === 'view') {
      this.studentForm.disable();
    }

    // Load cascading dropdowns - semesters first, then set semesterId after loading
    if (academicYearId) {
      this.loadSemestersByAcademicYear(academicYearId, semesterId);
    }
    if (stageId) {
      this.loadGradesByStage(stageId);
    }
    if (gradeId) {
      this.loadSectionsByGrade(gradeId);
    }
  }

  onSubmit(): void {
    this.submitted.set(true);
    
    if (this.studentForm.invalid) {
      this.markFormGroupTouched(this.studentForm);
      return;
    }

    this.saving.set(true);
    const formValue = this.studentForm.value;
    
    // Helper function to convert empty strings to undefined
    const toUndefined = (value: any): any => {
      if (value === null || value === '' || value === undefined) {
        return undefined;
      }
      return value;
    };
    
    const dto: StudentUpsert = {
      id: this.mode === 'edit' ? this.studentId : undefined,
      firstName: formValue.firstName.trim(),
      secondName: toUndefined(formValue.secondName?.trim()),
      thirdName: toUndefined(formValue.thirdName?.trim()),
      fourthName: toUndefined(formValue.fourthName?.trim()),
      genderId: formValue.genderId,
      nationalityId: formValue.nationalityId,
      religionId: toUndefined(formValue.religionId),
      nationalId: formValue.nationalId.trim(),
      birthDate: formValue.birthDate || undefined,
      birthPlace: toUndefined(formValue.birthPlace?.trim()),
      idNumber: toUndefined(formValue.idNumber?.trim()),
      idIssueDate: toUndefined(formValue.idIssueDate),
      idExpireDate: toUndefined(formValue.idExpireDate),
      idIssuePlace: toUndefined(formValue.idIssuePlace?.trim()),
      district: toUndefined(formValue.district?.trim()),
      street: toUndefined(formValue.street?.trim()),
      building: toUndefined(formValue.building?.trim()),
      apartment: toUndefined(formValue.apartment?.trim()),
      studentResidenceId: toUndefined(formValue.studentResidenceId),
      emergencyName: formValue.emergencyName.trim(),
      emergencyRelation: formValue.emergencyRelation.trim(),
      emergencyPhone: formValue.emergencyPhone.trim(),
      emergencyAddress: toUndefined(formValue.emergencyAddress?.trim()),
      studentSection: {
        id: this.mode === 'edit' ? this.activeSectionId : undefined,
        studentId: this.mode === 'edit' && this.studentId ? this.studentId : 0, // Will be set by backend
        schoolId: formValue.schoolId!,
        academicYearId: formValue.academicYearId!,
        semesterId: toUndefined(formValue.semesterId),
        stageId: formValue.stageId!,
        gradeId: formValue.gradeId!,
        sectionId: formValue.sectionId!,
        seatNumber: toUndefined(formValue.seatNumber?.trim()),
        enrollmentDate: formValue.enrollmentDate!,
        isActive: true
      },
      email: toUndefined(formValue.email?.trim()),
      phoneNumber: toUndefined(formValue.phoneNumber?.trim())
    };

    this.studentService.upsert(dto).subscribe({
      next: (result) => {
        this.saving.set(false);
        this.toastService.success(
          this.mode === 'edit' ? 'تم تحديث بيانات الطالب بنجاح' : 'تم إضافة الطالب بنجاح'
        );
        this.router.navigate(['/admin/users/students']);
      },
      error: (err) => {
        this.saving.set(false);
        const errorMessage = err.error?.message || 'فشل حفظ بيانات الطالب';
        this.toastService.error(errorMessage);
      }
    });
  }

  onCancel(): void {
    this.router.navigate(['/admin/users/students']);
  }

  onPhotoUploaded(url: string): void {
    this.photoUrl.set(url);
  }

  isFieldInvalid(fieldName: string): boolean {
    const field = this.studentForm.get(fieldName);
    // Only show errors if form has been submitted
    return !!(field && field.invalid && this.submitted());
  }

  getFieldError(fieldName: string): string {
    const field = this.studentForm.get(fieldName);
    // Only show errors if form has been submitted
    if (field && field.errors && this.submitted()) {
      if (field.errors['required']) {
        return 'هذا الحقل مطلوب';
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
