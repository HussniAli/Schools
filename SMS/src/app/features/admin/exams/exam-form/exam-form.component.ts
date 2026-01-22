import { Component, OnInit, signal, inject, computed, effect, ViewChild, ElementRef, AfterViewInit, AfterViewChecked, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule, FormsModule } from '@angular/forms';
import { Router, ActivatedRoute } from '@angular/router';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import flatpickr from 'flatpickr';
import { Arabic } from 'flatpickr/dist/l10n/ar';
import { LanguageService } from '../../../../shared/services/language.service';
import { ExamService } from '../../../../core/services/exam.service';
import { CourseService } from '../../../../core/services/course.service';
import { GradeService } from '../../../../core/services/grade.service';
import { AcademicYearService } from '../../../../core/services/academic-year.service';
import { ToastService } from '../../../../shared/services/toast.service';
import { toLocalDateTimeString } from '../../../../core/utils/date.utils';
import {
  ExamDetails,
  ExamUpsertDto,
  SectionLookup
} from '../../../../core/models/exam.models';
import { LessonSelectorComponent, SelectedLesson } from '../lesson-selector/lesson-selector.component';

@Component({
  selector: 'app-exam-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, FormsModule, TranslateModule, LessonSelectorComponent],
  templateUrl: './exam-form.component.html',
  })
export class ExamFormComponent implements OnInit, AfterViewInit, AfterViewChecked, OnDestroy {
  @ViewChild('startDateInput', { static: false }) startDateInput!: ElementRef<HTMLInputElement>;
  @ViewChild('endDateInput', { static: false }) endDateInput!: ElementRef<HTMLInputElement>;
  
  private startDatePickerInstance?: flatpickr.Instance;
  private endDatePickerInstance?: flatpickr.Instance;
  private fb = inject(FormBuilder);
  private examService = inject(ExamService);
  private courseService = inject(CourseService);
  private gradeService = inject(GradeService);
  private academicYearService = inject(AcademicYearService);
  private toastService = inject(ToastService);
  private translateService = inject(TranslateService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);
  public languageService = inject(LanguageService);

  examForm!: FormGroup;
  mode: 'add' | 'edit' | 'view' = 'add';
  examId?: number;
  saving = signal(false);
  loading = signal(false);
  submitted = signal(false);

  // Dropdown data
  academicYears = signal<any[]>([]);
  semesters = signal<any[]>([]);
  courses = signal<any[]>([]);
  grades = signal<any[]>([]);
  allSections = signal<SectionLookup[]>([]);
  filteredSections = signal<SectionLookup[]>([]);

  // Selected sections
  selectedSectionIds = signal<number[]>([]);
  selectedGradeId = signal<number | undefined>(undefined);
  selectedAcademicYearId = signal<number | undefined>(undefined);
  
  // Selected lessons
  selectedLessonIds = signal<number[]>([]);
  selectedLessons = signal<SelectedLesson[]>([]);

  // Date and Time pickers - using Date objects for Flatpickr
  startDateTime: Date | null = null;
  endDateTime: Date | null = null;

  // Computed
  selectedSections = computed(() => {
    const ids = this.selectedSectionIds();
    return this.allSections().filter(s => ids.includes(s.id));
  });

  canEdit = computed(() => this.mode !== 'view');

  constructor() {
    // Load courses and sections when grade changes
    effect(() => {
      const gradeId = this.selectedGradeId();
      
      // Load courses for the selected grade
      this.loadCoursesForGrade(gradeId);
      
      // Load sections for the selected grade
      this.loadSectionsForGrade(gradeId);
      
      // Reset course selection when grade changes
      const currentCourseId = this.examForm?.get('courseId')?.value;
      if (currentCourseId) {
        this.examForm?.get('courseId')?.setValue(null);
      }
    });

    // Load semesters when academic year changes
    effect(() => {
      const yearId = this.selectedAcademicYearId();
      this.loadSemestersForYear(yearId);
    });
  }

  ngOnInit(): void {
    const routeData = this.route.snapshot.data;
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
    this.loadDropdownData();

    if (this.mode === 'edit' || this.mode === 'view') {
      const idParam = this.route.snapshot.paramMap.get('id');
      if (idParam) {
        this.examId = +idParam;
        this.loadExam();
      } else {
        this.toastService.error(this.translateService.instant('exams.messages.examIdMissing'));
        this.router.navigate(['/admin/exams']);
      }
    }
  }

  initializeForm(): void {
    this.examForm = this.fb.group({
      academicYearId: [null, [Validators.required]],
      semesterId: [{ value: null, disabled: true }, [Validators.required]], // Disabled until year is selected
      courseId: [{ value: null, disabled: true }, [Validators.required]], // Disabled until grade is selected
      title: ['', [Validators.required, Validators.maxLength(200)]],
      examType: [0, [Validators.required]],
      description: ['', [Validators.maxLength(1000)]],
      durationMinutes: [60, [Validators.required, Validators.min(1), Validators.max(480)]],
      startDate: ['', [Validators.required]],
      endDate: ['', [Validators.required]],
      gradeFilter: [null] // For filtering sections
    });

    if (this.mode === 'view') {
      this.examForm.disable();
    }

    // Watch grade filter
    this.examForm.get('gradeFilter')?.valueChanges.subscribe(gradeId => {
      this.selectedGradeId.set(gradeId || undefined);
    });

    // Watch academic year selection
    this.examForm.get('academicYearId')?.valueChanges.subscribe(yearId => {
      this.selectedAcademicYearId.set(yearId || undefined);
    });
  }

  private flatpickrInitialized = false;

  ngAfterViewInit(): void {
    // Try to initialize Flatpickr after view is initialized
    this.tryInitFlatpickr();
  }

  ngAfterViewChecked(): void {
    // Try to initialize if not already done (in case elements are loaded later)
    if (!this.flatpickrInitialized) {
      this.tryInitFlatpickr();
    }
  }

  private tryInitFlatpickr(): void {
    if (this.flatpickrInitialized) return;
    
    if (this.startDateInput?.nativeElement && this.endDateInput?.nativeElement) {
      setTimeout(() => {
        this.initFlatpickr();
        this.flatpickrInitialized = true;
      }, 200);
    }
  }

  ngOnDestroy(): void {
    // Cleanup Flatpickr instances
    if (this.startDatePickerInstance) {
      this.startDatePickerInstance.destroy();
      this.startDatePickerInstance = undefined;
    }
    if (this.endDatePickerInstance) {
      this.endDatePickerInstance.destroy();
      this.endDatePickerInstance = undefined;
    }
    this.flatpickrInitialized = false;
  }

  private initFlatpickr(): void {
    // Check if elements exist
    if (!this.startDateInput?.nativeElement || !this.endDateInput?.nativeElement) {
      console.warn('Flatpickr input elements not found');
      return;
    }


    // Destroy existing instances if any
    if (this.startDatePickerInstance) {
      try {
        this.startDatePickerInstance.destroy();
      } catch (e) {
        // Ignore destroy errors
      }
    }
    if (this.endDatePickerInstance) {
      try {
        this.endDatePickerInstance.destroy();
      } catch (e) {
        // Ignore destroy errors
      }
    }

    const isRTL = this.languageService.isRTL();
    const locale = isRTL ? Arabic : undefined;

    // Start DateTime Picker
    try {
      const startPickerOptions: any = {
        enableTime: true,
        dateFormat: 'Y-m-d H:i',
        time_24hr: true,
        locale: locale,
        allowInput: true,
        clickOpens: true,
        minDate: 'today',
        defaultHour: 9,
        defaultMinute: 0,
        minuteIncrement: 5,
        wrap: false,
        appendTo: document.body, // Append to body to avoid covering other elements
        onChange: (selectedDates: Date[], dateStr: string) => {
          if (selectedDates.length > 0) {
            this.startDateTime = selectedDates[0];
            this.examForm.patchValue({ startDate: dateStr });
            
            // Update end date minDate to be after start date
            if (this.endDatePickerInstance) {
              this.endDatePickerInstance.set('minDate', selectedDates[0]);
            }
          }
        },
        onReady: (selectedDates: Date[], dateStr: string, instance: any) => {
          // Picker is ready
        }
      };

      this.startDatePickerInstance = flatpickr(this.startDateInput.nativeElement, startPickerOptions);
    } catch (error) {
      console.error('Error initializing start date picker:', error);
    }

    // End DateTime Picker
    try {
      const endPickerOptions: any = {
        enableTime: true,
        dateFormat: 'Y-m-d H:i',
        time_24hr: true,
        locale: locale,
        allowInput: true,
        clickOpens: true,
        minDate: this.startDateTime ? this.startDateTime : 'today',
        defaultHour: 10,
        defaultMinute: 0,
        minuteIncrement: 5,
        wrap: false,
        appendTo: document.body, // Append to body to avoid covering other elements
        onChange: (selectedDates: Date[], dateStr: string) => {
          if (selectedDates.length > 0) {
            this.endDateTime = selectedDates[0];
            this.examForm.patchValue({ endDate: dateStr });
          }
        },
        onReady: (selectedDates: Date[], dateStr: string, instance: any) => {
          // Picker is ready
        }
      };

      this.endDatePickerInstance = flatpickr(this.endDateInput.nativeElement, endPickerOptions);
    } catch (error) {
      console.error('Error initializing end date picker:', error);
    }
  }

  loadDropdownData(): void {
    this.loading.set(true);

    // Load academic years
    this.academicYearService.getLookup().subscribe({
      next: (data: any) => {
        this.academicYears.set(data);
      },
      error: (err: any) => {
        this.toastService.error(this.translateService.instant('exams.messages.failedToLoadAcademicYears'));
        console.error(err);
      }
    });

    // Load grades
    this.gradeService.getLookup().subscribe({
      next: (data: any) => {
        this.grades.set(data);
        this.loading.set(false);
      },
      error: (err: any) => {
        this.toastService.error(this.translateService.instant('exams.messages.failedToLoadGrades'));
        console.error(err);
        this.loading.set(false);
      }
    });

    // Don't load courses and sections until a grade is selected
  }

  loadSemestersForYear(yearId: number | undefined): void {
    if (!yearId) {
      this.semesters.set([]);
      this.examForm.get('semesterId')?.disable();
      this.examForm.get('semesterId')?.setValue(null);
      return;
    }

    this.academicYearService.getById(yearId).subscribe({
      next: (data: any) => {
        const semestersList = data.semesters || [];
        this.semesters.set(semestersList);
        
        // Enable/disable semester control based on whether semesters are available
        if (semestersList.length > 0) {
          this.examForm.get('semesterId')?.enable();
        } else {
          this.examForm.get('semesterId')?.disable();
          this.examForm.get('semesterId')?.setValue(null);
        }
      },
      error: (err: any) => {
        this.toastService.error(this.translateService.instant('exams.messages.failedToLoadSemesters'));
        console.error(err);
        this.semesters.set([]);
        this.examForm.get('semesterId')?.disable();
      }
    });
  }

  loadCoursesForGrade(gradeId: number | undefined): void {
    // Only load if a specific grade is selected
    if (!gradeId) {
      this.courses.set([]);
      this.examForm.get('courseId')?.disable();
      this.examForm.get('courseId')?.setValue(null);
      return;
    }

    this.courseService.getLookup(gradeId).subscribe({
      next: (data: any) => {
        const coursesList = data || [];
        this.courses.set(coursesList);
        
        // Enable course control if courses are available
        if (coursesList.length > 0) {
          this.examForm.get('courseId')?.enable();
        } else {
          this.examForm.get('courseId')?.disable();
        }
      },
      error: (err: any) => {
        this.toastService.error(this.translateService.instant('exams.messages.failedToLoadCourses'));
        console.error(err);
        this.courses.set([]);
        this.examForm.get('courseId')?.disable();
      }
    });
  }

  loadSectionsForGrade(gradeId: number | undefined): void {
    // Only load if a specific grade is selected
    if (!gradeId) {
      this.allSections.set([]);
      this.filteredSections.set([]);
      return;
    }

    this.examService.getSectionLookup(gradeId).subscribe({
      next: (data: any) => {
        this.allSections.set(data);
        this.filteredSections.set(data);
      },
      error: (err: any) => {
        this.toastService.error(this.translateService.instant('exams.messages.failedToLoadSections'));
        console.error(err);
      }
    });
  }

  loadExam(): void {
    if (!this.examId) return;

    this.loading.set(true);
    this.examService.getExamById(this.examId).subscribe({
      next: (exam) => {
        this.populateForm(exam);
        this.loading.set(false);
      },
      error: (err) => {
        this.toastService.error(err.message);
        this.router.navigate(['/admin/exams']);
        this.loading.set(false);
      }
    });
  }

  private formatDateForFlatpickr(date: Date): string {
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');
    const hours = String(date.getHours()).padStart(2, '0');
    const minutes = String(date.getMinutes()).padStart(2, '0');
    return `${year}-${month}-${day} ${hours}:${minutes}`;
  }

  private setDatesInForm(startDate: string, endDate: string): void {
    // Set date objects
    this.startDateTime = new Date(startDate);
    this.endDateTime = new Date(endDate);
    
    // Update form controls with formatted dates
    this.examForm.patchValue({
      startDate: this.formatDateForFlatpickr(this.startDateTime),
      endDate: this.formatDateForFlatpickr(this.endDateTime)
    });
    
    // Initialize or update Flatpickr instances
    setTimeout(() => {
      if (!this.flatpickrInitialized && this.startDateInput?.nativeElement && this.endDateInput?.nativeElement) {
        this.initFlatpickr();
        this.flatpickrInitialized = true;
      } else if (this.startDatePickerInstance && this.startDateTime) {
        this.startDatePickerInstance.setDate(this.startDateTime);
      }
      if (this.endDatePickerInstance && this.endDateTime) {
        this.endDatePickerInstance.setDate(this.endDateTime);
      }
    }, 300);
  }

  populateForm(exam: ExamDetails): void {
    // Get gradeId from the first section if available
    const gradeId = exam.sections && exam.sections.length > 0 
      ? exam.sections[0].gradeId
      : undefined;

    // Set academic year and load semesters
    this.selectedAcademicYearId.set(exam.academicYearId);
    this.examForm.patchValue({
      academicYearId: exam.academicYearId
    });

    // Load semesters for the academic year, then populate the rest
    this.academicYearService.getById(exam.academicYearId).subscribe({
      next: (yearData: any) => {
        this.semesters.set(yearData.semesters || []);
        
        if (gradeId) {
          // Set the grade
          this.examForm.patchValue({
            gradeFilter: gradeId
          });
          this.selectedGradeId.set(gradeId);

          // Load courses and sections, then populate form
          this.courseService.getLookup(gradeId).subscribe({
            next: (courses: any) => {
              this.courses.set(courses);
              
              // Load sections
              this.examService.getSectionLookup(gradeId).subscribe({
                next: (sections: any) => {
                  this.allSections.set(sections);
                  this.filteredSections.set(sections);
                  
                  // Now that data is loaded, set all form values
                  this.examForm.patchValue({
                    semesterId: exam.semesterId,
                    courseId: exam.courseId,
                    title: exam.title,
                    examType: exam.examType,
                    description: exam.description,
                    durationMinutes: exam.durationMinutes
                  });

                  // Set date and time pickers for Flatpickr
                  this.setDatesInForm(exam.startDate, exam.endDate);

                  // Set selected sections
                  this.selectedSectionIds.set(exam.sectionIds);
                  
                  // Set selected lessons
                  if (exam.lessonIds && exam.lessonIds.length > 0) {
                    this.selectedLessonIds.set(exam.lessonIds);
                  }
                },
                error: (err: any) => {
                  console.error('Failed to load sections for edit', err);
                }
              });
            },
            error: (err: any) => {
              console.error('Failed to load courses for edit', err);
            }
          });
        } else {
          // No grade, just populate basic form fields
          this.examForm.patchValue({
            semesterId: exam.semesterId,
            courseId: exam.courseId,
            title: exam.title,
            examType: exam.examType,
            description: exam.description,
            durationMinutes: exam.durationMinutes
          });

          // Set date and time pickers for Flatpickr
          this.setDatesInForm(exam.startDate, exam.endDate);
        }
      },
      error: (err: any) => {
        console.error('Failed to load semesters for edit', err);
      }
    });
  }

  toggleSection(sectionId: number): void {
    const currentIds = this.selectedSectionIds();
    if (currentIds.includes(sectionId)) {
      this.selectedSectionIds.set(currentIds.filter(id => id !== sectionId));
    } else {
      this.selectedSectionIds.set([...currentIds, sectionId]);
    }
  }

  isSectionSelected(sectionId: number): boolean {
    return this.selectedSectionIds().includes(sectionId);
  }

  selectAllSections(): void {
    const allIds = this.filteredSections().map(s => s.id);
    this.selectedSectionIds.set(allIds);
  }

  clearAllSections(): void {
    this.selectedSectionIds.set([]);
  }

  removeSection(sectionId: number): void {
    this.selectedSectionIds.set(
      this.selectedSectionIds().filter(id => id !== sectionId)
    );
  }

  onSubmit(publish: boolean = false): void {
    this.submitted.set(true);

    if (this.examForm.invalid) {
      this.toastService.error(this.translateService.instant('exams.messages.fillRequiredFields'));
      return;
    }

    if (this.selectedSectionIds().length === 0) {
      this.toastService.error(this.translateService.instant('exams.messages.selectAtLeastOneSection'));
      return;
    }

    // Validate date and time
    if (!this.startDateTime || !this.endDateTime) {
      this.toastService.error(this.translateService.instant('exams.messages.fillRequiredFields'));
      return;
    }

    // Use getRawValue() to include disabled controls
    const formValue = this.examForm.getRawValue();
    
    const dto: ExamUpsertDto = {
      courseId: formValue.courseId,
      academicYearId: formValue.academicYearId,
      semesterId: formValue.semesterId,
      title: formValue.title,
      examType: formValue.examType,
      description: formValue.description,
      durationMinutes: formValue.durationMinutes,
      startDate: toLocalDateTimeString(this.startDateTime),
      endDate: toLocalDateTimeString(this.endDateTime),
      sectionIds: this.selectedSectionIds(),
      lessonIds: this.selectedLessonIds()
    };

    // Validate dates
    if (this.startDateTime >= this.endDateTime) {
      this.toastService.error(this.translateService.instant('exams.messages.endDateMustBeAfterStartDate'));
      return;
    }

    this.saving.set(true);

    const operation$ = this.mode === 'edit' && this.examId
      ? this.examService.updateExam(this.examId, dto)
      : this.examService.createExam(dto);

    operation$.subscribe({
      next: (exam) => {
        const successMessage = this.mode === 'edit'
          ? this.translateService.instant('exams.messages.examUpdated')
          : this.translateService.instant('exams.messages.examCreated');
        this.toastService.success(successMessage);

        if (publish && !exam.isPublished) {
          this.publishExam(exam.id);
        } else {
          this.router.navigate(['/admin/exams']);
        }
      },
      error: (err) => {
        this.toastService.error(err.message);
        this.saving.set(false);
      }
    });
  }

  publishExam(examId: number): void {
    this.examService.publishExam(examId).subscribe({
      next: () => {
        this.toastService.success(this.translateService.instant('exams.messages.examPublished'));
        this.router.navigate(['/admin/exams']);
        this.saving.set(false);
      },
      error: (err) => {
        this.toastService.error(err.message);
        this.router.navigate(['/admin/exams']);
        this.saving.set(false);
      }
    });
  }

  onCancel(): void {
    this.router.navigate(['/admin/exams']);
  }

  // Form validation helpers
  isFieldInvalid(fieldName: string): boolean {
    const field = this.examForm.get(fieldName);
    return !!(field && field.invalid && (field.dirty || field.touched || this.submitted()));
  }

  getFieldError(fieldName: string): string {
    const field = this.examForm.get(fieldName);
    if (!field || !field.errors) return '';

    if (field.errors['required']) return this.translateService.instant('exams.validation.required');
    if (field.errors['maxlength']) return `${this.translateService.instant('exams.validation.maxLength')} ${field.errors['maxlength'].requiredLength}`;
    if (field.errors['min']) return `${this.translateService.instant('exams.validation.min')} ${field.errors['min'].min}`;
    if (field.errors['max']) return `${this.translateService.instant('exams.validation.max')} ${field.errors['max'].max}`;

    return this.translateService.instant('exams.validation.invalid');
  }

  get pageTitle(): string {
    if (this.mode === 'view') return this.translateService.instant('exams.viewExam');
    if (this.mode === 'edit') return this.translateService.instant('exams.editExam');
    return this.translateService.instant('exams.createExam');
  }

  // Helper method to get localized name
  getLocalizedName(localized?: string, nameAr?: string, nameEn?: string): string {
    const lang = this.languageService.getCurrentLanguage();
    // If localized name is provided, use it
    if (localized) {
      return localized;
    }
    // Otherwise, use current language to determine which name to show
    if (lang === 'en') {
      return nameEn || nameAr || '';
    }
    return nameAr || nameEn || '';
  }
}
