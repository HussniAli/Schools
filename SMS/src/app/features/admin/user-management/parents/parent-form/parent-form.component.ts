import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router, ActivatedRoute } from '@angular/router';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { NgSelectModule } from '@ng-select/ng-select';
import { ParentService } from '../../../../../core/services/parent.service';
import { StudentService } from '../../../../../core/services/student.service';
import { ParentDetails, ParentUpsert, Lookup } from '../../../../../core/models/parent.models';
import { StudentLookup } from '../../../../../core/models/student.models';
import { ToastService } from '../../../../../shared/services/toast.service';
import { LanguageService } from '../../../../../shared/services/language.service';

@Component({
  selector: 'app-parent-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, TranslateModule, NgSelectModule],
  templateUrl: './parent-form.component.html',
  })
export class ParentFormComponent implements OnInit {
  private fb = inject(FormBuilder);
  private parentService = inject(ParentService);
  private studentService = inject(StudentService);
  private toastService = inject(ToastService);
  private translateService = inject(TranslateService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);
  public languageService = inject(LanguageService);

  parentForm!: FormGroup;
  mode: 'add' | 'edit' | 'view' = 'add';
  parentId?: number;
  saving = signal(false);
  loading = signal(false);
  submitted = signal(false);

  // Lookups
  genders = signal<Lookup[]>([]);
  nationalities = signal<Lookup[]>([]);
  students = signal<(StudentLookup & { displayLabel?: string })[]>([]);

  photoUrl = signal<string | undefined>(undefined);

  ngOnInit(): void {
    const routePath = this.route.snapshot.routeConfig?.path || '';
    const url = this.route.snapshot.url;
    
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
        this.parentId = +idParam;
        this.loadParent();
      } else {
        console.error('Parent ID is missing from route parameters');
        this.toastService.error('معرف الوالد غير موجود');
        this.router.navigate(['/admin/users/parents']);
      }
    }
  }

  initializeForm(): void {
    this.parentForm = this.fb.group({
      // Personal Information
      firstName: ['', [Validators.required]],
      secondName: [''],
      thirdName: [''],
      fourthName: [''],
      genderId: [null, [Validators.required]],
      nationalityId: [null, [Validators.required]],
      nationalId: ['', [Validators.required]],
      address: [''],
      email: [''],
      phoneNumber: [''],
      studentIds: [[]]
    });

    if (this.mode === 'view') {
      this.parentForm.disable();
    }
  }

  loadLookups(): void {
    this.parentService.getGenders().subscribe(data => this.genders.set(data));
    this.parentService.getNationalities().subscribe(data => this.nationalities.set(data));
    this.studentService.getLookup().subscribe(data => {
      // Add displayLabel for ng-select
      const studentsWithLabel = data.map(s => ({
        ...s,
        displayLabel: `${s.studentNumber} - ${s.fullName}`
      }));
      this.students.set(studentsWithLabel);
    });
  }

  loadParent(): void {
    if (!this.parentId) return;

    this.loading.set(true);
    this.parentService.getById(this.parentId).subscribe({
      next: (parent) => {
        this.populateForm(parent);
        this.photoUrl.set(parent.photoUrl);
        this.loading.set(false);
      },
      error: (err) => {
        let errorMessage = 'Failed to load parent';
        if (err.error?.message) {
          errorMessage = err.error.message;
        }
        this.toastService.error(errorMessage);
        this.loading.set(false);
        this.router.navigate(['/admin/users/parents']);
      }
    });
  }

  populateForm(parent: ParentDetails): void {
    this.parentForm.patchValue({
      firstName: parent.firstName,
      secondName: parent.secondName,
      thirdName: parent.thirdName,
      fourthName: parent.fourthName,
      genderId: parent.genderId,
      nationalityId: parent.nationalityId,
      nationalId: parent.nationalId,
      address: parent.address,
      email: parent.email,
      phoneNumber: parent.phoneNumber,
      studentIds: parent.students?.map(s => s.studentId) || []
    });
  }

  onSubmit(): void {
    if (this.mode === 'view') return;

    this.submitted.set(true);

    if (this.parentForm.invalid) {
      this.toastService.error('يرجى إصلاح الأخطاء في النموذج');
      return;
    }

    this.saving.set(true);

    const formValue = this.parentForm.value;
    const dto: ParentUpsert = {
      id: this.mode === 'edit' ? this.parentId : undefined,
      firstName: formValue.firstName,
      secondName: formValue.secondName || undefined,
      thirdName: formValue.thirdName || undefined,
      fourthName: formValue.fourthName || undefined,
      genderId: formValue.genderId,
      nationalityId: formValue.nationalityId,
      nationalId: formValue.nationalId,
      address: formValue.address || undefined,
      email: formValue.email || undefined,
      phoneNumber: formValue.phoneNumber || undefined,
      studentIds: formValue.studentIds && formValue.studentIds.length > 0 ? formValue.studentIds : undefined
    };

    this.parentService.upsert(dto).subscribe({
      next: (result) => {
        this.toastService.success(
          this.mode === 'edit' 
            ? this.translateService.instant('parents.updatedSuccessfully')
            : this.translateService.instant('parents.createdSuccessfully')
        );
        this.saving.set(false);
        this.router.navigate(['/admin/users/parents']);
      },
      error: (err) => {
        let errorMessage = 'Failed to save parent';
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
    this.router.navigate(['/admin/users/parents']);
  }

  onEdit(): void {
    if (this.parentId) {
      this.router.navigate(['/admin/users/parents/edit', this.parentId]);
    }
  }

  getPhotoUrl(photoUrl?: string): string {
    if (photoUrl) {
      return photoUrl.startsWith('http') ? photoUrl : `https://localhost:44329${photoUrl}`;
    }
    return '/assets/images/default-avatar.svg';
  }

  onPhotoUploaded(photoUrl: string): void {
    this.photoUrl.set(photoUrl);
  }

  getStudentById(studentId: number): (StudentLookup & { displayLabel?: string }) | undefined {
    return this.students().find((s: StudentLookup & { displayLabel?: string }) => s.id === studentId);
  }

  getSelectedStudents(): (StudentLookup & { displayLabel?: string })[] {
    const studentIds = this.parentForm.get('studentIds')?.value || [];
    return studentIds
      .map((id: number) => this.getStudentById(id))
      .filter((s: (StudentLookup & { displayLabel?: string }) | undefined): s is (StudentLookup & { displayLabel?: string }) => s !== undefined);
  }
}
