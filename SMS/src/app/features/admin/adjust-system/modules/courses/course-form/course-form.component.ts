import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, ActivatedRoute, Router } from '@angular/router';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { CourseService, CourseListDto, CreateCourseDto, UpdateCourseDto } from '../../../../../../core/services/course.service';
import { EducationalStageService } from '../../../../../../core/services/educational-stage.service';
import { GradeService } from '../../../../../../core/services/grade.service';
import { SubjectService } from '../../../../../../core/services/subject.service';
import { ToastService } from '../../../../../../shared/services/toast.service';
import { EducationalStageLookupDto } from '../../../../../../core/models/educational-stage.models';
import { GradeLookupDto } from '../../../../../../core/models/grade.models';
import { SubjectLookupDto } from '../../../../../../core/models/subject.models';

export enum EvaluationSystem {
  Percentage = 1,
  LetterGrade = 2,
  Points = 3
}

export enum BehavioralObjectives {
  Knowledge = 1,
  Understanding = 2,
  Application = 3,
  Analysis = 4,
  Synthesis = 5,
  Evaluation = 6
}

@Component({
  selector: 'app-course-form',
  standalone: true,
  imports: [CommonModule, RouterModule, ReactiveFormsModule, TranslateModule],
  templateUrl: './course-form.component.html',
  })
export class CourseFormComponent implements OnInit {
  private courseService = inject(CourseService);
  private educationalStageService = inject(EducationalStageService);
  private gradeService = inject(GradeService);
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
  courseId = signal<number | null>(null);

  // Form
  courseForm!: FormGroup;

  // Dropdown data
  educationalStages = signal<EducationalStageLookupDto[]>([]);
  grades = signal<GradeLookupDto[]>([]);
  subjects = signal<SubjectLookupDto[]>([]);

  // Enums for template
  EvaluationSystem = EvaluationSystem;
  BehavioralObjectives = BehavioralObjectives;

  readonly evaluationSystemOptions = [
    { value: EvaluationSystem.Percentage, labelKey: 'courses.evaluationSystemOptions.percentage' },
    { value: EvaluationSystem.LetterGrade, labelKey: 'courses.evaluationSystemOptions.letterGrade' },
    { value: EvaluationSystem.Points, labelKey: 'courses.evaluationSystemOptions.points' }
  ];

  readonly behavioralObjectivesOptions = [
    { value: BehavioralObjectives.Knowledge, labelKey: 'courses.behavioralObjectivesOptions.knowledge' },
    { value: BehavioralObjectives.Understanding, labelKey: 'courses.behavioralObjectivesOptions.understanding' },
    { value: BehavioralObjectives.Application, labelKey: 'courses.behavioralObjectivesOptions.application' },
    { value: BehavioralObjectives.Analysis, labelKey: 'courses.behavioralObjectivesOptions.analysis' },
    { value: BehavioralObjectives.Synthesis, labelKey: 'courses.behavioralObjectivesOptions.synthesis' },
    { value: BehavioralObjectives.Evaluation, labelKey: 'courses.behavioralObjectivesOptions.evaluation' }
  ];

  numberOfSemestersOptions = [1, 2, 3, 4];

  ngOnInit(): void {
    this.initializeForm();
    this.loadLookupData();
    
    // Check if we're in edit mode
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.isEditMode.set(true);
      this.courseId.set(+id);
      this.loadCourseDetails(+id);
    } else {
      // Check for query parameters (from tree selection)
      const queryParams = this.route.snapshot.queryParams;
      if (queryParams['stageId']) {
        const stageId = +queryParams['stageId'];
        // Wait for lookup data to load before patching
        setTimeout(() => {
          this.courseForm.patchValue({ educationalStageId: stageId });
          this.filterGradesByStage(stageId);
          this.courseForm.get('gradeId')?.enable();
          
          if (queryParams['gradeId']) {
            const gradeId = +queryParams['gradeId'];
            setTimeout(() => {
              this.courseForm.patchValue({ gradeId: gradeId });
            }, 100);
          }
        }, 200);
      }
    }

    // Watch for educational stage changes to filter grades
    this.courseForm.get('educationalStageId')?.valueChanges.subscribe(stageId => {
      const gradeControl = this.courseForm.get('gradeId');
      if (stageId) {
        gradeControl?.enable();
        this.filterGradesByStage(stageId);
      } else {
        this.grades.set([]);
        gradeControl?.disable();
        this.courseForm.patchValue({ gradeId: null });
      }
    });

    // Initially disable grade control until educational stage is selected (unless pre-filled)
    if (!this.route.snapshot.queryParams['stageId']) {
      this.courseForm.get('gradeId')?.disable();
    }
  }

  private initializeForm(): void {
    this.courseForm = this.fb.group({
      educationalStageId: [null, Validators.required],
      gradeId: [null, Validators.required],
      subjectId: [null, Validators.required],
      bookNameAr: ['', [Validators.required, Validators.maxLength(200)]],
      bookNameEn: ['', [Validators.required, Validators.maxLength(200)]],
      evaluationSystem: [EvaluationSystem.Percentage, Validators.required],
      behavioralObjectives: [BehavioralObjectives.Knowledge, Validators.required],
      numberOfSemesters: [1, [Validators.required, Validators.min(1), Validators.max(4)]],
      isActive: [true]
    });
  }

  private loadLookupData(): void {
    // Load educational stages using lookup endpoint
    this.educationalStageService.getLookup().subscribe({
      next: (stages) => {
        this.educationalStages.set(stages);
      },
      error: (err) => {
        console.error('Error loading educational stages:', err);
      }
    });

    // Load subjects
    this.subjectService.getLookup().subscribe({
      next: (subjects) => {
        this.subjects.set(subjects);
      },
      error: (err) => {
        console.error('Error loading subjects:', err);
      }
    });
  }

  private filterGradesByStage(stageId: number): void {
    this.gradeService.getLookup(stageId).subscribe({
      next: (grades) => {
        this.grades.set(grades);
      },
      error: (err) => {
        console.error('Error loading grades by stage:', err);
        this.grades.set([]);
      }
    });
  }

  /**
   * Convert string evaluation system value to enum number
   */
  private convertEvaluationSystem(value: string | number): number {
    if (typeof value === 'number') {
      return value;
    }
    const lowerValue = value.toLowerCase();
    switch (lowerValue) {
      case 'percentage':
        return EvaluationSystem.Percentage;
      case 'lettergrade':
        return EvaluationSystem.LetterGrade;
      case 'points':
        return EvaluationSystem.Points;
      default:
        return EvaluationSystem.Percentage; // default fallback
    }
  }

  /**
   * Convert string behavioral objectives value to enum number
   */
  private convertBehavioralObjectives(value: string | number): number {
    if (typeof value === 'number') {
      return value;
    }
    const lowerValue = value.toLowerCase();
    switch (lowerValue) {
      case 'knowledge':
        return BehavioralObjectives.Knowledge;
      case 'understanding':
        return BehavioralObjectives.Understanding;
      case 'application':
        return BehavioralObjectives.Application;
      case 'analysis':
        return BehavioralObjectives.Analysis;
      case 'synthesis':
        return BehavioralObjectives.Synthesis;
      case 'evaluation':
        return BehavioralObjectives.Evaluation;
      default:
        return BehavioralObjectives.Knowledge; // default fallback
    }
  }

  private loadCourseDetails(id: number): void {
    this.loading.set(true);
    this.error.set(null);

    this.courseService.getById(id).subscribe({
      next: (data: CourseListDto) => {
        // Filter grades for the selected stage
        this.filterGradesByStage(data.educationalStageId);
        
        // Enable grade control if educational stage is selected
        if (data.educationalStageId) {
          this.courseForm.get('gradeId')?.enable();
        }
        this.courseForm.patchValue({
          educationalStageId: data.educationalStageId,
          gradeId: data.gradeId,
          subjectId: data.subjectId,
          bookNameAr: data.bookNameAr,
          bookNameEn: data.bookNameEn,
          evaluationSystem: this.convertEvaluationSystem(data.evaluationSystem as any),
          behavioralObjectives: this.convertBehavioralObjectives(data.behavioralObjectives as any),
          numberOfSemesters: data.numberOfSemesters,
          isActive: data.isActive
        });
        this.loading.set(false);
      },
      error: (err) => {
        let errorMessage = 'Failed to load course';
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
    if (this.courseForm.invalid) {
      this.markFormGroupTouched(this.courseForm);
      return;
    }

    this.saving.set(true);
    this.error.set(null);

    const formValue = this.courseForm.value;

    if (this.isEditMode()) {
      const dto: UpdateCourseDto = {
        id: this.courseId()!,
        educationalStageId: formValue.educationalStageId,
        gradeId: formValue.gradeId,
        subjectId: formValue.subjectId,
        bookNameAr: formValue.bookNameAr.trim(),
        bookNameEn: formValue.bookNameEn.trim(),
        evaluationSystem: formValue.evaluationSystem,
        behavioralObjectives: formValue.behavioralObjectives,
        numberOfSemesters: formValue.numberOfSemesters,
        isActive: formValue.isActive
      };

      this.courseService.update(this.courseId()!, dto).subscribe({
        next: () => {
          this.saving.set(false);
          this.toastService.success(this.translateService.instant('courses.messages.updateSuccess'));
          this.router.navigate(['/admin/adjustsystem/courses']);
        },
        error: (err) => {
          this.saving.set(false);
          let errorMessage = 'Failed to update course';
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
      const dto: CreateCourseDto = {
        educationalStageId: formValue.educationalStageId,
        gradeId: formValue.gradeId,
        subjectId: formValue.subjectId,
        bookNameAr: formValue.bookNameAr.trim(),
        bookNameEn: formValue.bookNameEn.trim(),
        evaluationSystem: formValue.evaluationSystem,
        behavioralObjectives: formValue.behavioralObjectives,
        numberOfSemesters: formValue.numberOfSemesters,
        isActive: formValue.isActive
      };

      this.courseService.create(dto).subscribe({
        next: () => {
          this.saving.set(false);
          this.toastService.success(this.translateService.instant('courses.messages.createSuccess'));
          this.router.navigate(['/admin/adjustsystem/courses']);
        },
        error: (err) => {
          this.saving.set(false);
          let errorMessage = 'Failed to create course';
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
    this.router.navigate(['/admin/adjustsystem/courses']);
  }

  private markFormGroupTouched(formGroup: FormGroup): void {
    Object.keys(formGroup.controls).forEach(key => {
      const control = formGroup.get(key);
      control?.markAsTouched();
    });
  }

  getFieldError(fieldName: string): string | null {
    const field = this.courseForm.get(fieldName);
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
      if (field.errors['max']) {
        return this.translateService.instant('common.maxValue', { max: field.errors['max'].max });
      }
    }
    return null;
  }

  isFieldInvalid(fieldName: string): boolean {
    const field = this.courseForm.get(fieldName);
    return !!(field?.invalid && field.touched);
  }
}
