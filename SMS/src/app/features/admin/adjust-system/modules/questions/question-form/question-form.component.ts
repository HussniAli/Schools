import { Component, OnInit, signal, inject, computed, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule, FormArray, AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';
import { Router, ActivatedRoute } from '@angular/router';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { NgSelectModule } from '@ng-select/ng-select';
import { QuillModule } from 'ngx-quill';
import { QuillEditorComponent } from 'ngx-quill';
import { firstValueFrom } from 'rxjs';
import { ToastService } from '../../../../../../shared/services/toast.service';
import { LanguageService } from '../../../../../../shared/services/language.service';
import { QuestionService } from '../../../../../../core/services/question.service';
import { CourseService } from '../../../../../../core/services/course.service';
import { GradeService } from '../../../../../../core/services/grade.service';
import {
  QuestionDetails,
  QuestionUpsertDto,
  QuestionOptionUpsert,
  LessonLookup,
  QuestionType,
  DifficultyLevel
} from '../../../../../../core/models/question.models';

@Component({
  selector: 'app-question-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, TranslateModule, NgSelectModule, QuillModule],
  templateUrl: './question-form.component.html',
  })
export class QuestionFormComponent implements OnInit {
  private fb = inject(FormBuilder);
  private questionService = inject(QuestionService);
  private courseService = inject(CourseService);
  private gradeService = inject(GradeService);
  private toastService = inject(ToastService);
  private translateService = inject(TranslateService);
  public router = inject(Router);
  private route = inject(ActivatedRoute);
  public languageService = inject(LanguageService);

  questionForm!: FormGroup;
  mode: 'add' | 'edit' | 'view' = 'add';
  questionId?: number;
  saving = signal(false);
  loading = signal(false);
  submitted = signal(false);
  isLoadingQuestion = false; // Flag to prevent questionType change handler during load

  @ViewChild('editor', { static: false }) editorComponent?: QuillEditorComponent;

  // Quill editor configuration - Simplified for easy use
  quillModules = {
    toolbar: {
      container: [
        ['bold', 'italic', 'underline'],
        [{ 'list': 'ordered'}, { 'list': 'bullet' }],
        [{ 'align': [] }],
        ['link', 'image']
      ],
      handlers: {
        'image': this.imageHandler.bind(this)
      }
    }
  };

  // Lookups
  courses = signal<{ id: number; bookName: string }[]>([]);
  lessons = signal<LessonLookup[]>([]);

  QuestionType = QuestionType;
  DifficultyLevel = DifficultyLevel;

  questionTypeOptions = [
    { value: QuestionType.MCQ, label: 'Multiple Choice' },
    { value: QuestionType.TrueFalse, label: 'True/False' },
    { value: QuestionType.Essay, label: 'Essay' }
  ];

  difficultyLevelOptions = [
    { value: DifficultyLevel.Easy, label: 'Easy' },
    { value: DifficultyLevel.Medium, label: 'Medium' },
    { value: DifficultyLevel.Hard, label: 'Hard' }
  ];

  // Computed
  get optionsFormArray(): FormArray {
    return this.questionForm.get('options') as FormArray;
  }

  get questionType(): QuestionType {
    return this.questionForm.get('questionType')?.value;
  }

  requiresOptions = computed(() => {
    const type = this.questionType;
    return type === QuestionType.MCQ || type === QuestionType.TrueFalse;
  });

  ngOnInit(): void {
    const routePath = this.route.snapshot.routeConfig?.path || '';
    if (routePath.includes('view')) {
      this.mode = 'view';
    } else if (routePath.includes('edit')) {
      this.mode = 'edit';
    } else {
      this.mode = 'add';
    }

    this.initializeForm();
    this.loadCourses();

    if (this.mode === 'edit' || this.mode === 'view') {
      const idParam = this.route.snapshot.paramMap.get('id');
      if (idParam) {
        this.questionId = +idParam;
        this.loadQuestion();
      }
    } else {
      // In add mode, ensure lessonId is disabled initially (until course is selected)
      this.questionForm.get('lessonId')?.disable();
    }
  }

  initializeForm(): void {
    // Initialize lessonId as disabled (will be enabled when course is selected)
    const lessonIdControl = this.fb.control({ value: null, disabled: true }, [Validators.required]);
    
    this.questionForm = this.fb.group({
      courseId: [null], // For filtering lessons
      lessonId: lessonIdControl,
      questionText: ['', [this.htmlContentValidator()]], // Custom validator for HTML content
      questionType: [QuestionType.MCQ, [Validators.required]],
      defaultMark: [1, [Validators.required, Validators.min(0.01), Validators.max(100)]],
      difficultyLevel: [DifficultyLevel.Medium, [Validators.required]],
      isActive: [true],
      options: this.fb.array([])
    });

    // Watch question type changes
    this.questionForm.get('questionType')?.valueChanges.subscribe(type => {
      this.onQuestionTypeChange(type);
    });

    // Watch course changes
    this.questionForm.get('courseId')?.valueChanges.subscribe(() => {
      this.onCourseChange();
    });

    // Ensure form validation works properly
    // Mark form as touched when user interacts to show validation errors
    this.questionForm.valueChanges.subscribe(() => {
      // Form value changed, validation will update automatically
      // Debug: Log form state on value change
      console.log('Form Value Changed - Valid:', this.questionForm.valid, 'Invalid:', this.questionForm.invalid);
    });
    
    // Debug: Log form status changes
    this.questionForm.statusChanges.subscribe(status => {
      console.log('Form Status Changed:', status);
      if (status === 'INVALID') {
        console.log('Form is INVALID. Checking controls...');
        Object.keys(this.questionForm.controls).forEach(key => {
          const control = this.questionForm.get(key);
          if (control && control.invalid) {
            console.log(`Invalid control [${key}]:`, control.errors);
          }
        });
      }
    });

    // Handle view mode - disable all form controls
    if (this.mode === 'view') {
      this.questionForm.disable();
    }
  }

  onQuestionTypeChange(type: QuestionType): void {
    // Skip if we're loading a question (to prevent clearing options)
    if (this.isLoadingQuestion) {
      return;
    }

    const optionsArray = this.optionsFormArray;
    
    if (type === QuestionType.MCQ) {
      // MCQ needs at least 2 options
      while (optionsArray.length < 2) {
        this.addOption();
      }
    } else if (type === QuestionType.TrueFalse) {
      // TrueFalse needs exactly 2 options
      while (optionsArray.length < 2) {
        this.addOption();
      }
      while (optionsArray.length > 2) {
        optionsArray.removeAt(optionsArray.length - 1);
      }
      // Set default True/False text only if options are empty
      if (optionsArray.length === 2 && !optionsArray.at(0)?.value.optionText) {
        optionsArray.at(0)?.patchValue({ optionText: 'True', order: 1 });
        optionsArray.at(1)?.patchValue({ optionText: 'False', order: 2 });
      }
    } else {
      // Essay - remove all options
      while (optionsArray.length > 0) {
        optionsArray.removeAt(0);
      }
    }
  }

  addOption(): void {
    const optionsArray = this.optionsFormArray;
    const newOption = this.fb.group({
      id: [null],
      optionText: ['', [Validators.required, Validators.maxLength(500)]],
      order: [optionsArray.length + 1, [Validators.required]],
      isCorrect: [false]
    });
    optionsArray.push(newOption);
  }

  removeOption(index: number): void {
    const optionsArray = this.optionsFormArray;
    if (optionsArray.length > index) {
      optionsArray.removeAt(index);
      // Reorder remaining options
      optionsArray.controls.forEach((control, i) => {
        control.patchValue({ order: i + 1 }, { emitEvent: false });
      });
    }
  }

  loadCourses(): void {
    this.courseService.getLookup().subscribe({
      next: (courses) => {
        this.courses.set(courses.map(c => ({
          id: c.id,
          bookName: c.bookName
        })));
      },
      error: (error: any) => {
        this.toastService.error(this.translateService.instant('error.loadFailed'));
      }
    });
  }

  onCourseChange(): void {
    const courseId = this.questionForm.get('courseId')?.value;
    const lessonControl = this.questionForm.get('lessonId');
    
    if (courseId) {
      // Enable lesson selection when course is selected
      if (this.mode !== 'view') {
        lessonControl?.enable();
      }
      this.loadLessons(courseId);
    } else {
      // Disable lesson selection when no course is selected
      this.lessons.set([]);
      this.questionForm.patchValue({ lessonId: null });
      if (this.mode !== 'view') {
        lessonControl?.disable();
      }
    }
  }

  loadLessons(courseId: number): Promise<void> {
    return new Promise((resolve, reject) => {
      this.questionService.getLessonLookup(courseId).subscribe({
        next: (lessons) => {
          this.lessons.set(lessons);
          resolve();
        },
        error: (error: any) => {
          this.toastService.error(this.translateService.instant('error.loadFailed'));
          reject(error);
        }
      });
    });
  }

  // Helper method to convert string enum values to numbers
  private convertQuestionTypeToNumber(type: any): QuestionType {
    if (typeof type === 'number') return type;
    if (typeof type === 'string') {
      const lower = type.toLowerCase();
      if (lower === 'mcq' || lower === '1') return QuestionType.MCQ;
      if (lower === 'truefalse' || lower === 'true/false' || lower === '2') return QuestionType.TrueFalse;
      if (lower === 'essay' || lower === '3') return QuestionType.Essay;
    }
    return QuestionType.MCQ; // Default
  }

  // Helper method to convert string difficulty level to number
  private convertDifficultyLevelToNumber(level: any): DifficultyLevel {
    if (typeof level === 'number') return level;
    if (typeof level === 'string') {
      const lower = level.toLowerCase();
      if (lower === 'easy' || lower === '1') return DifficultyLevel.Easy;
      if (lower === 'medium' || lower === '2') return DifficultyLevel.Medium;
      if (lower === 'hard' || lower === '3') return DifficultyLevel.Hard;
    }
    return DifficultyLevel.Medium; // Default
  }

  async loadQuestion(): Promise<void> {
    if (!this.questionId) return;

    this.loading.set(true);
    this.isLoadingQuestion = true; // Set flag to prevent questionType change handler
    
    try {
      const question = await firstValueFrom(this.questionService.getById(this.questionId));
      if (!question) {
        throw new Error('Question not found');
      }

      // First, load lessons for the question's course and wait for it to complete
      await this.loadLessons(question.courseId);
      
      // Convert enum strings to numbers
      const questionTypeNum = this.convertQuestionTypeToNumber(question.questionType);
      const difficultyLevelNum = this.convertDifficultyLevelToNumber(question.difficultyLevel);
      
      // Now set all form values - ensure enum values are properly converted to numbers
      // ng-select requires exact value matching, so we need to ensure types match
      this.questionForm.patchValue({
        courseId: question.courseId,
        lessonId: question.lessonId,
        questionText: question.questionText || '',
        questionType: questionTypeNum, // Converted to number
        defaultMark: Number(question.defaultMark) || 1, // Ensure it's a number
        difficultyLevel: difficultyLevelNum, // Converted to number
        isActive: question.isActive !== undefined ? question.isActive : true
      }, { emitEvent: false });

      // Populate options AFTER questionType is set
      const optionsArray = this.optionsFormArray;
      optionsArray.clear();
      
      if (question.options && question.options.length > 0) {
        // Sort options by order to ensure correct display
        const sortedOptions = [...question.options].sort((a, b) => a.order - b.order);
        sortedOptions.forEach((option: any) => {
          const optionGroup = this.fb.group({
            id: [option.id],
            optionText: [option.optionText || '', [Validators.required, Validators.maxLength(500)]],
            order: [option.order || 0, [Validators.required]],
            isCorrect: [option.isCorrect || false]
          });
          optionsArray.push(optionGroup);
        });
      } else if (questionTypeNum === QuestionType.MCQ || questionTypeNum === QuestionType.TrueFalse) {
        // If no options but MCQ/TrueFalse, add default options
        if (questionTypeNum === QuestionType.MCQ) {
          while (optionsArray.length < 2) {
            this.addOption();
          }
        } else if (questionTypeNum === QuestionType.TrueFalse) {
          while (optionsArray.length < 2) {
            this.addOption();
          }
          optionsArray.at(0)?.patchValue({ optionText: 'True', order: 1 }, { emitEvent: false });
          optionsArray.at(1)?.patchValue({ optionText: 'False', order: 2 }, { emitEvent: false });
        }
      }

      // Force change detection after a brief delay to ensure ng-select updates
      // This ensures ng-select has time to process the items array
      setTimeout(() => {
        // Re-patch values to trigger ng-select update with converted enum values
        this.questionForm.patchValue({
          questionType: questionTypeNum,
          difficultyLevel: difficultyLevelNum,
          defaultMark: Number(question.defaultMark),
          lessonId: question.lessonId
        }, { emitEvent: false, onlySelf: false });
        
        this.isLoadingQuestion = false; // Re-enable questionType change handler
      }, 150);

      if (this.mode === 'view') {
        this.questionForm.disable();
      } else {
        // Ensure form is enabled in edit/add mode
        this.questionForm.enable();
        // Re-apply course-based lesson disabling if needed
        const courseId = this.questionForm.get('courseId')?.value;
        if (courseId) {
          this.questionForm.get('lessonId')?.enable();
        } else {
          this.questionForm.get('lessonId')?.disable();
        }
      }

      this.loading.set(false);
    } catch (error: any) {
      this.toastService.error(this.translateService.instant('error.loadFailed'));
      this.isLoadingQuestion = false;
      this.loading.set(false);
    }
  }

  onSubmit(): void {
    this.submitted.set(true);

    // Debug: Log form state
    console.log('=== Form Submit Debug ===');
    console.log('Form Valid:', this.questionForm.valid);
    console.log('Form Invalid:', this.questionForm.invalid);
    console.log('Saving:', this.saving());
    console.log('Form Errors:', this.questionForm.errors);
    
    // Log each control's state
    Object.keys(this.questionForm.controls).forEach(key => {
      const control = this.questionForm.get(key);
      if (control) {
        console.log(`Control [${key}]:`, {
          valid: control.valid,
          invalid: control.invalid,
          disabled: control.disabled,
          errors: control.errors,
          value: control.value
        });
      }
    });
    
    // Log FormArray controls
    const optionsArray = this.optionsFormArray;
    console.log('Options Array:', {
      length: optionsArray.length,
      valid: optionsArray.valid,
      invalid: optionsArray.invalid,
      errors: optionsArray.errors
    });
    optionsArray.controls.forEach((control, index) => {
      console.log(`Option [${index}]:`, {
        valid: control.valid,
        invalid: control.invalid,
        errors: control.errors,
        value: control.value
      });
    });
    
    console.log('Button Disabled Condition:', {
      saving: this.saving(),
      formInvalid: this.questionForm.invalid,
      willBeDisabled: this.saving() || this.questionForm.invalid
    });
    console.log('=== End Debug ===');

    if (this.questionForm.invalid) {
      this.toastService.error(this.translateService.instant('questions.messages.fillRequiredFields'));
      return;
    }

    // Validate options for MCQ/TrueFalse
    if (this.requiresOptions()) {
      const optionsArray = this.optionsFormArray;
      if (optionsArray.length === 0) {
        this.toastService.error(this.translateService.instant('questions.messages.optionsRequired'));
        return;
      }

      const hasCorrectAnswer = optionsArray.value.some((opt: any) => opt.isCorrect);
      if (!hasCorrectAnswer) {
        this.toastService.error(this.translateService.instant('questions.messages.correctAnswerRequired'));
        return;
      }

      if (this.questionType === QuestionType.TrueFalse && optionsArray.length !== 2) {
        this.toastService.error(this.translateService.instant('questions.messages.trueFalseRequiresTwoOptions'));
        return;
      }
    }

    const formValue = this.questionForm.value;
    const dto: QuestionUpsertDto = {
      lessonId: formValue.lessonId,
      questionText: formValue.questionText,
      questionType: formValue.questionType,
      defaultMark: formValue.defaultMark,
      difficultyLevel: formValue.difficultyLevel,
      isActive: formValue.isActive,
      options: formValue.options || []
    };

    this.saving.set(true);

    if (this.mode === 'add') {
      this.questionService.create(dto).subscribe({
        next: () => {
          this.toastService.success(this.translateService.instant('questions.messages.createdSuccessfully'));
          this.router.navigate(['/admin/adjustsystem/questions']);
          this.saving.set(false);
        },
        error: (error: any) => {
          console.error('Create error:', error);
          const errorMessage = error.error?.message || 
                              (Array.isArray(error.error?.errors) ? error.error.errors.join(', ') : '') ||
                              error.message || 
                              this.translateService.instant('error.saveFailed');
          this.toastService.error(errorMessage);
          this.saving.set(false);
        }
      });
    } else {
      this.questionService.update(this.questionId!, dto).subscribe({
        next: () => {
          this.toastService.success(this.translateService.instant('questions.messages.updatedSuccessfully'));
          this.router.navigate(['/admin/adjustsystem/questions']);
          this.saving.set(false);
        },
        error: (error: any) => {
          console.error('=== UPDATE ERROR ===');
          console.error('Full error object:', error);
          console.error('Error status:', error.status);
          console.error('Error statusText:', error.statusText);
          console.error('Error error:', error.error);
          console.error('Error message:', error.message);
          console.error('Error error.message:', error.error?.message);
          console.error('Error error.errors:', error.error?.errors);
          console.error('Stringified error:', JSON.stringify(error, null, 2));
          console.error('===================');
          
          // Extract error message from various possible locations
          let errorMessage = '';
          if (error.error) {
            if (Array.isArray(error.error.errors) && error.error.errors.length > 0) {
              errorMessage = error.error.errors.join(', ');
            } else if (error.error.message) {
              errorMessage = error.error.message;
            } else if (typeof error.error === 'string') {
              errorMessage = error.error;
            }
          }
          
          if (!errorMessage && error.message) {
            errorMessage = error.message;
          }
          
          if (!errorMessage) {
            errorMessage = this.translateService.instant('error.saveFailed');
          }
          
          this.toastService.error(errorMessage);
          this.saving.set(false);
        }
      });
    }
  }

  onCancel(): void {
    this.router.navigate(['/admin/adjustsystem/questions']);
  }

  onEdit(): void {
    if (this.questionId) {
      this.router.navigate(['/admin/adjustsystem/questions/edit', this.questionId]);
    }
  }

  getQuestionTypeLabel(type: QuestionType): string {
    return this.questionTypeOptions.find(o => o.value === type)?.label || '';
  }

  getDifficultyLevelLabel(level: DifficultyLevel): string {
    return this.difficultyLevelOptions.find(o => o.value === level)?.label || '';
  }

  // Custom validator for HTML content (checks if there's actual text or images, not just empty HTML)
  private htmlContentValidator(): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      if (!control.value) {
        return { required: true };
      }
      
      const htmlValue = String(control.value);
      
      // Check if there are images in the content
      const hasImages = /<img[^>]*>/i.test(htmlValue);
      
      // Strip HTML tags and check if there's actual text content
      const textContent = htmlValue.replace(/<[^>]*>/g, '').trim();
      
      // Content is valid if it has either text OR images
      if (!textContent && !hasImages) {
        return { required: true };
      }
      
      // Check max length (2MB = ~2,000,000 characters to accommodate compressed base64 images)
      // This matches the backend validation limit
      const maxLength = 2000000; // 2MB of base64 content
      if (htmlValue.length > maxLength) {
        console.warn('Question text exceeds max length:', {
          currentLength: htmlValue.length,
          maxLength: maxLength,
          currentSizeMB: (htmlValue.length / 1024 / 1024).toFixed(2),
          hasImages: hasImages,
          imageCount: (htmlValue.match(/<img[^>]*>/gi) || []).length
        });
        return { maxlength: { requiredLength: maxLength, actualLength: htmlValue.length } };
      }
      
      // Additional check: warn if content is getting large (approaching backend limit)
      // Backend limit is now 2MB, but we should still warn users
      if (htmlValue.length > 1000000) { // 1MB
        console.warn('Large content detected - approaching backend limit:', {
          currentLength: htmlValue.length,
          currentSizeMB: (htmlValue.length / 1024 / 1024).toFixed(2),
          remainingMB: ((maxLength - htmlValue.length) / 1024 / 1024).toFixed(2)
        });
      }
      
      return null;
    };
  }

  // Handle Quill editor content changes to ensure form control is updated
  onEditorContentChanged(event: any): void {
    if (event && event.html !== undefined) {
      // Update form control value - Quill should handle this automatically with formControlName
      // But we ensure it's synced and validation is updated
      const currentValue = this.questionForm.get('questionText')?.value || '';
      if (event.html !== currentValue) {
        this.questionForm.patchValue({ questionText: event.html }, { emitEvent: true, onlySelf: false });
        // Ensure validation runs after content change
        this.questionForm.get('questionText')?.updateValueAndValidity({ emitEvent: true });
        
        // Debug: Log editor content change
        const htmlLength = event.html?.length || 0;
        const hasImages = /<img[^>]*>/i.test(event.html || '');
        const imageCount = (event.html?.match(/<img[^>]*>/gi) || []).length;
        
        console.log('Editor Content Changed:', {
          htmlLength: htmlLength,
          hasText: event.html?.replace(/<[^>]*>/g, '').trim().length > 0,
          hasImages: hasImages,
          imageCount: imageCount,
          questionTextValid: this.questionForm.get('questionText')?.valid,
          questionTextErrors: this.questionForm.get('questionText')?.errors,
          formValid: this.questionForm.valid,
          exceedsMaxLength: htmlLength > 500000
        });
        
        // Warn if content is getting large
        if (htmlLength > 100000) {
          console.warn('Large content detected:', {
            length: htmlLength,
            imageCount: imageCount,
            estimatedSizeKB: Math.round(htmlLength / 1024)
          });
        }
      }
    }
  }

  // Debug method to check button state
  debugButtonState(): void {
    console.log('=== Button Click Debug ===');
    console.log('Saving:', this.saving());
    console.log('Form Invalid:', this.questionForm.invalid);
    console.log('Form Valid:', this.questionForm.valid);
    console.log('Button Will Be Disabled:', this.saving() || this.questionForm.invalid);
    
    // Check each required field
    console.log('Required Fields Check:');
    console.log('  - lessonId:', {
      value: this.questionForm.get('lessonId')?.value,
      valid: this.questionForm.get('lessonId')?.valid,
      disabled: this.questionForm.get('lessonId')?.disabled,
      errors: this.questionForm.get('lessonId')?.errors
    });
    console.log('  - questionText:', {
      value: this.questionForm.get('questionText')?.value?.substring(0, 50) + '...',
      valid: this.questionForm.get('questionText')?.valid,
      disabled: this.questionForm.get('questionText')?.disabled,
      errors: this.questionForm.get('questionText')?.errors
    });
    console.log('  - questionType:', {
      value: this.questionForm.get('questionType')?.value,
      valid: this.questionForm.get('questionType')?.valid,
      errors: this.questionForm.get('questionType')?.errors
    });
    console.log('  - defaultMark:', {
      value: this.questionForm.get('defaultMark')?.value,
      valid: this.questionForm.get('defaultMark')?.valid,
      errors: this.questionForm.get('defaultMark')?.errors
    });
    console.log('  - difficultyLevel:', {
      value: this.questionForm.get('difficultyLevel')?.value,
      valid: this.questionForm.get('difficultyLevel')?.valid,
      errors: this.questionForm.get('difficultyLevel')?.errors
    });
    
    // Check options if required
    if (this.requiresOptions()) {
      console.log('  - options:', {
        length: this.optionsFormArray.length,
        valid: this.optionsFormArray.valid,
        errors: this.optionsFormArray.errors
      });
    }
    
    console.log('=== End Button Debug ===');
  }

  // Compress image before embedding to reduce base64 size
  private compressImage(file: File): Promise<string> {
    return new Promise((resolve, reject) => {
      const reader = new FileReader();
      reader.onload = (e: any) => {
        const img = new Image();
        img.onload = () => {
          // Calculate new dimensions (max width/height: 800px, maintain aspect ratio)
          // Reduced from 1200px to 800px for better compression
          const maxDimension = 800;
          let width = img.width;
          let height = img.height;
          
          if (width > maxDimension || height > maxDimension) {
            if (width > height) {
              height = (height / width) * maxDimension;
              width = maxDimension;
            } else {
              width = (width / height) * maxDimension;
              height = maxDimension;
            }
          }
          
          // Create canvas and compress
          const canvas = document.createElement('canvas');
          canvas.width = width;
          canvas.height = height;
          const ctx = canvas.getContext('2d');
          
          if (!ctx) {
            reject(new Error('Could not get canvas context'));
            return;
          }
          
          // Draw image on canvas with compression
          ctx.drawImage(img, 0, 0, width, height);
          
          // Convert to base64 with quality compression (0.6 = 60% quality for better compression)
          // Use JPEG for better compression (even if original was PNG)
          const quality = 0.6;
          const compressedBase64 = canvas.toDataURL('image/jpeg', quality);
          
          console.log('Image compressed:', {
            originalSize: file.size,
            originalSizeKB: Math.round(file.size / 1024),
            compressedSize: compressedBase64.length,
            compressedSizeKB: Math.round(compressedBase64.length / 1024),
            compressionRatio: Math.round((1 - compressedBase64.length / file.size) * 100) + '%',
            dimensions: `${width}x${height}`
          });
          
          resolve(compressedBase64);
        };
        img.onerror = () => {
          reject(new Error('Failed to load image'));
        };
        img.src = e.target.result;
      };
      reader.onerror = () => {
        reject(new Error('Failed to read file'));
      };
      reader.readAsDataURL(file);
    });
  }

  // Image handler for Quill editor - Simple and user-friendly
  imageHandler(): void {
    const input = document.createElement('input');
    input.setAttribute('type', 'file');
    input.setAttribute('accept', 'image/*');
    input.setAttribute('style', 'display: none;');
    document.body.appendChild(input);
    input.click();

    input.onchange = () => {
      const file = input.files?.[0];
      if (file) {
        // Check file size (max 5MB)
        if (file.size > 5 * 1024 * 1024) {
          this.toastService.error(this.translateService.instant('questions.messages.imageTooLarge'));
          if (document.body.contains(input)) {
            document.body.removeChild(input);
          }
          return;
        }

        // Check file type
        if (!file.type.match(/^image\/(jpeg|jpg|png|gif|webp)$/)) {
          this.toastService.error(this.translateService.instant('questions.messages.invalidImageType'));
          if (document.body.contains(input)) {
            document.body.removeChild(input);
          }
          return;
        }

        // Show loading message
        this.toastService.info(this.translateService.instant('questions.messages.loadingImage'));

        // Compress and convert image to base64
        this.compressImage(file).then((compressedBase64: string) => {
          const imageUrl = compressedBase64;
          
          // Get Quill editor instance
          const quill = this.editorComponent?.quillEditor;
          if (quill) {
            const range = quill.getSelection(true) || { index: quill.getLength(), length: 0 };
            quill.insertEmbed(range.index, 'image', imageUrl, 'user');
            quill.setSelection(range.index + 1);
            
            // Manually trigger form control update after image insertion
            setTimeout(() => {
              const htmlContent = quill.root.innerHTML;
              this.questionForm.patchValue({ questionText: htmlContent }, { emitEvent: true, onlySelf: false });
              // Trigger validation update
              this.questionForm.get('questionText')?.updateValueAndValidity({ emitEvent: true });
            }, 50);
            
            this.toastService.success(this.translateService.instant('questions.messages.imageAddedSuccessfully'));
          } else {
            // Fallback: find editor in DOM
            setTimeout(() => {
              const editorElement = document.querySelector('.ql-editor') as any;
              if (editorElement?.__quill) {
                const quill = editorElement.__quill;
                const range = quill.getSelection(true) || { index: quill.getLength(), length: 0 };
                quill.insertEmbed(range.index, 'image', imageUrl, 'user');
                quill.setSelection(range.index + 1);
                
                // Manually trigger form control update after image insertion
                setTimeout(() => {
                  const htmlContent = quill.root.innerHTML;
                  this.questionForm.patchValue({ questionText: htmlContent }, { emitEvent: true, onlySelf: false });
                  // Trigger validation update
                  this.questionForm.get('questionText')?.updateValueAndValidity({ emitEvent: true });
                }, 50);
                
                this.toastService.success(this.translateService.instant('questions.messages.imageAddedSuccessfully'));
              }
            }, 100);
          }
          if (document.body.contains(input)) {
            document.body.removeChild(input);
          }
        }).catch((error: any) => {
          console.error('Image compression error:', error);
          this.toastService.error(this.translateService.instant('questions.messages.imageLoadError'));
          if (document.body.contains(input)) {
            document.body.removeChild(input);
          }
        });
      } else {
        if (document.body.contains(input)) {
          document.body.removeChild(input);
        }
      }
    };

    // Clean up if user cancels
    input.oncancel = () => {
      if (document.body.contains(input)) {
        document.body.removeChild(input);
      }
    };
  }
}
