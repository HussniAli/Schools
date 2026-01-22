import { Component, OnInit, signal, computed, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule, Router } from '@angular/router';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { NgSelectModule } from '@ng-select/ng-select';
import { ToastService } from '../../../../../../shared/services/toast.service';
import { ConfirmationService } from '../../../../../../shared/services/confirmation.service';
import { LanguageService } from '../../../../../../shared/services/language.service';
import { QuestionService } from '../../../../../../core/services/question.service';
import { CourseService } from '../../../../../../core/services/course.service';
import { 
  QuestionListItem, 
  QuestionQueryParams, 
  PagedResult,
  QuestionType,
  DifficultyLevel,
  LessonLookup
} from '../../../../../../core/models/question.models';

@Component({
  selector: 'app-questions-list',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule, TranslateModule, NgSelectModule],
  templateUrl: './questions-list.component.html',
  })
export class QuestionsListComponent implements OnInit {
  Math = Math;
  private questionService = inject(QuestionService);
  private courseService = inject(CourseService);
  private toastService = inject(ToastService);
  private translateService = inject(TranslateService);
  private confirmationService = inject(ConfirmationService);
  private router = inject(Router);
  public languageService = inject(LanguageService);

  // State
  loading = signal(false);
  error = signal<string | null>(null);
  questionsResult = signal<PagedResult<QuestionListItem> | null>(null);

  // Filters
  page = signal(1);
  pageSize = signal(10);
  searchTerm = signal('');
  sortBy = signal<string>('CreatedAt');
  sortOrder = signal<'asc' | 'desc'>('desc');
  
  // Filter signals with getters/setters for ng-select
  private _filterCourseId = signal<number | undefined>(undefined);
  get filterCourseId(): number | undefined { return this._filterCourseId(); }
  set filterCourseId(value: number | undefined) { this._filterCourseId.set(value); }

  private _filterLessonId = signal<number | undefined>(undefined);
  get filterLessonId(): number | undefined { return this._filterLessonId(); }
  set filterLessonId(value: number | undefined) { this._filterLessonId.set(value); }

  private _filterQuestionType = signal<QuestionType | undefined>(undefined);
  get filterQuestionType(): QuestionType | undefined { return this._filterQuestionType(); }
  set filterQuestionType(value: QuestionType | undefined) { this._filterQuestionType.set(value); }

  private _filterDifficultyLevel = signal<DifficultyLevel | undefined>(undefined);
  get filterDifficultyLevel(): DifficultyLevel | undefined { return this._filterDifficultyLevel(); }
  set filterDifficultyLevel(value: DifficultyLevel | undefined) { this._filterDifficultyLevel.set(value); }

  private _filterIsActive = signal<boolean | undefined>(undefined);
  get filterIsActive(): boolean | undefined { return this._filterIsActive(); }
  set filterIsActive(value: boolean | undefined) { this._filterIsActive.set(value); }

  // Lookups
  courses = signal<{ id: number; bookName: string }[]>([]);
  lessons = signal<LessonLookup[]>([]);

  // Computed
  questions = computed(() => this.questionsResult()?.items ?? []);
  totalCount = computed(() => this.questionsResult()?.totalCount ?? 0);
  totalPages = computed(() => Math.ceil(this.totalCount() / this.pageSize()));
  hasPreviousPage = computed(() => this.page() > 1);
  hasNextPage = computed(() => this.page() < this.totalPages());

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

  ngOnInit(): void {
    this.loadCourses();
    this.loadQuestions();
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
    this.filterLessonId = undefined;
    this.loadLessons();
    this.onFilterChange();
  }

  loadLessons(): void {
    if (this.filterCourseId) {
      this.questionService.getLessonLookup(this.filterCourseId).subscribe({
        next: (lessons) => {
          this.lessons.set(lessons);
        },
        error: (error: any) => {
          this.toastService.error(this.translateService.instant('error.loadFailed'));
        }
      });
    } else {
      this.lessons.set([]);
    }
  }

  loadQuestions(): void {
    this.loading.set(true);
    this.error.set(null);

    const queryParams: QuestionQueryParams = {
      pageNumber: this.page(),
      pageSize: this.pageSize(),
      searchTerm: this.searchTerm() || undefined,
      sortBy: this.sortBy(),
      sortOrder: this.sortOrder(),
      courseId: this.filterCourseId,
      lessonId: this.filterLessonId,
      questionType: this.filterQuestionType,
      difficultyLevel: this.filterDifficultyLevel,
      isActive: this.filterIsActive
    };

    this.questionService.getQuestions(queryParams).subscribe({
      next: (result) => {
        this.questionsResult.set(result);
        this.loading.set(false);
      },
      error: (error: any) => {
        this.error.set(error.message || this.translateService.instant('error.loadFailed'));
        this.loading.set(false);
      }
    });
  }

  onSearch(): void {
    this.page.set(1);
    this.loadQuestions();
  }

  onSearchClear(): void {
    this.searchTerm.set('');
    this.onSearch();
  }

  onFilterChange(): void {
    this.page.set(1);
    this.loadQuestions();
  }

  onClearFilters(): void {
    this.searchTerm.set('');
    this.filterCourseId = undefined;
    this.filterLessonId = undefined;
    this.filterQuestionType = undefined;
    this.filterDifficultyLevel = undefined;
    this.filterIsActive = undefined;
    this.lessons.set([]);
    this.page.set(1);
    this.loadQuestions();
  }

  onSortChange(field: string): void {
    if (this.sortBy() === field) {
      this.sortOrder.set(this.sortOrder() === 'asc' ? 'desc' : 'asc');
    } else {
      this.sortBy.set(field);
      this.sortOrder.set('asc');
    }
    this.loadQuestions();
  }

  onPageChange(newPage: number): void {
    this.page.set(newPage);
    this.loadQuestions();
  }

  onPageSizeChange(newSize: number): void {
    this.pageSize.set(newSize);
    this.page.set(1);
    this.loadQuestions();
  }

  onAdd(): void {
    this.router.navigate(['/admin/adjustsystem/questions/add']);
  }

  onEdit(id: number): void {
    this.router.navigate(['/admin/adjustsystem/questions/edit', id]);
  }

  onView(id: number): void {
    this.router.navigate(['/admin/adjustsystem/questions/view', id]);
  }

  async onDelete(question: QuestionListItem): Promise<void> {
    const confirmed = await this.confirmationService.confirmDelete(
      question.questionText.substring(0, 50) + '...'
    );

    if (confirmed) {
      this.loading.set(true);
      this.questionService.delete(question.id).subscribe({
        next: () => {
          this.toastService.success(this.translateService.instant('questions.messages.deletedSuccessfully'));
          this.loadQuestions();
          this.loading.set(false);
        },
        error: (error: any) => {
          this.toastService.error(error.error?.message || this.translateService.instant('error.deleteFailed'));
          this.loading.set(false);
        }
      });
    }
  }

  getQuestionTypeLabel(type: QuestionType): string {
    return this.questionTypeOptions.find(o => o.value === type)?.label || '';
  }

  getDifficultyLevelLabel(level: DifficultyLevel): string {
    return this.difficultyLevelOptions.find(o => o.value === level)?.label || '';
  }

  getQuestionTypeBadgeClass(type: QuestionType): string {
    switch (type) {
      case QuestionType.MCQ:
        return 'badge bg-primary';
      case QuestionType.TrueFalse:
        return 'badge bg-info';
      case QuestionType.Essay:
        return 'badge bg-warning text-dark';
      default:
        return 'badge bg-secondary';
    }
  }

  getDifficultyBadgeClass(level: DifficultyLevel): string {
    switch (level) {
      case DifficultyLevel.Easy:
        return 'badge bg-success';
      case DifficultyLevel.Medium:
        return 'badge bg-warning text-dark';
      case DifficultyLevel.Hard:
        return 'badge bg-danger';
      default:
        return 'badge bg-secondary';
    }
  }
}
