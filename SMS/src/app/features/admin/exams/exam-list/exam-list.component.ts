import { Component, OnInit, signal, computed, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule, Router } from '@angular/router';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { NgSelectModule } from '@ng-select/ng-select';
import { ToastService } from '../../../../shared/services/toast.service';
import { ConfirmationService } from '../../../../shared/services/confirmation.service';
import { LanguageService } from '../../../../shared/services/language.service';
import { ExamService } from '../../../../core/services/exam.service';
import { CourseService } from '../../../../core/services/course.service';
import { GradeService } from '../../../../core/services/grade.service';
import { 
  ExamListItem, 
  ExamQueryParams, 
  PagedResult 
} from '../../../../core/models/exam.models';

@Component({
  selector: 'app-exam-list',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule, TranslateModule, NgSelectModule],
  templateUrl: './exam-list.component.html',
  })
export class ExamListComponent implements OnInit {
  Math = Math;
  private examService = inject(ExamService);
  private courseService = inject(CourseService);
  private gradeService = inject(GradeService);
  private toastService = inject(ToastService);
  private translateService = inject(TranslateService);
  private confirmationService = inject(ConfirmationService);
  private router = inject(Router);
  public languageService = inject(LanguageService);

  // State
  loading = signal(false);
  error = signal<string | null>(null);
  examsResult = signal<PagedResult<ExamListItem> | null>(null);

  // Filters
  page = signal(1);
  pageSize = signal(10);
  searchTerm = signal('');
  sortBy = signal<string>('StartDate');
  sortOrder = signal<'asc' | 'desc'>('desc');
  
  // Filter signals with getters/setters for ng-select
  private _filterCourseId = signal<number | undefined>(undefined);
  private _filterGradeId = signal<number | undefined>(undefined);
  private _filterIsPublished = signal<boolean | undefined>(undefined);

  get filterCourseId() { return this._filterCourseId(); }
  set filterCourseId(value: number | undefined) { this._filterCourseId.set(value); }

  get filterGradeId() { return this._filterGradeId(); }
  set filterGradeId(value: number | undefined) { this._filterGradeId.set(value); }

  get filterIsPublished() { return this._filterIsPublished(); }
  set filterIsPublished(value: boolean | undefined) { this._filterIsPublished.set(value); }

  // Dropdown data
  courses = signal<any[]>([]);
  grades = signal<any[]>([]);
  loadingFilters = signal(false);

  // Status options for ng-select
  statusOptions: { value: boolean; label: string }[] = [];

  // Computed values
  exams = computed(() => this.examsResult()?.items ?? []);
  totalCount = computed(() => this.examsResult()?.totalCount ?? 0);
  totalPages = computed(() => Math.ceil(this.totalCount() / this.pageSize()));
  hasPreviousPage = computed(() => this.page() > 1);
  hasNextPage = computed(() => this.page() < this.totalPages());

  ngOnInit(): void {
    // Initialize status options with translations
    this.statusOptions = [
      { value: false, label: this.translateService.instant('exams.filters.draft') },
      { value: true, label: this.translateService.instant('exams.filters.published') }
    ];

    this.loadFilterData();
    this.loadExams();
  }

  private loadFilterData(): void {
    this.loadingFilters.set(true);
    
    // Load courses using lookup endpoint
    this.courseService.getLookup().subscribe({
      next: (data: any) => {
        this.courses.set(data || []);
      },
      error: (err: any) => {
        console.error('Failed to load courses', err);
      }
    });

    // Load grades
    this.gradeService.getLookup().subscribe({
      next: (data: any) => {
        this.grades.set(data);
        this.loadingFilters.set(false);
      },
      error: (err: any) => {
        console.error('Failed to load grades', err);
        this.loadingFilters.set(false);
      }
    });
  }

  loadExams(): void {
    this.loading.set(true);
    this.error.set(null);

    const queryParams: ExamQueryParams = {
      pageNumber: this.page(),
      pageSize: this.pageSize(),
      searchTerm: this.searchTerm() || undefined,
      sortBy: this.sortBy(),
      sortOrder: this.sortOrder(),
      courseId: this._filterCourseId(),
      gradeId: this._filterGradeId(),
      isPublished: this._filterIsPublished()
    };

    this.examService.getExams(queryParams).subscribe({
      next: (data) => {
        this.examsResult.set(data);
        this.loading.set(false);
      },
      error: (err) => {
        this.error.set(err.message);
        this.toastService.error(err.message);
        this.loading.set(false);
      }
    });
  }

  onSearch(): void {
    this.page.set(1);
    this.loadExams();
  }

  onSearchClear(): void {
    this.searchTerm.set('');
    this.page.set(1);
    this.loadExams();
  }

  onFilterChange(): void {
    this.page.set(1);
    this.loadExams();
  }

  onClearFilters(): void {
    this._filterCourseId.set(undefined);
    this._filterGradeId.set(undefined);
    this._filterIsPublished.set(undefined);
    this.page.set(1);
    this.loadExams();
  }

  onSortChange(field: string): void {
    if (this.sortBy() === field) {
      // Toggle sort order
      this.sortOrder.set(this.sortOrder() === 'asc' ? 'desc' : 'asc');
    } else {
      this.sortBy.set(field);
      this.sortOrder.set('asc');
    }
    this.page.set(1);
    this.loadExams();
  }

  onPageChange(newPage: number): void {
    if (newPage >= 1 && newPage <= this.totalPages()) {
      this.page.set(newPage);
      this.loadExams();
    }
  }

  onPageSizeChange(newSize: number): void {
    this.pageSize.set(newSize);
    this.page.set(1);
    this.loadExams();
  }

  onAdd(): void {
    this.router.navigate(['/admin/exams/add']);
  }

  onEdit(id: number): void {
    this.router.navigate(['/admin/exams/edit', id]);
  }

  onView(id: number): void {
    this.router.navigate(['/admin/exams/view', id]);
  }

  onManageQuestions(id: number): void {
    this.router.navigate(['/admin/exams', id, 'questions']);
  }

  async onPublish(exam: ExamListItem): Promise<void> {
    if (exam.isPublished) {
      this.toastService.info(this.translateService.instant('exams.messages.examPublished'));
      return;
    }

    const confirmed = await this.confirmationService.confirm({
      title: this.translateService.instant('exams.messages.confirmPublishTitle'),
      text: this.translateService.instant('exams.messages.confirmPublish'),
      icon: 'warning',
      confirmButtonText: this.translateService.instant('exams.actions.publish'),
      confirmButtonColor: '#28a745'
    });

    if (confirmed) {
      this.examService.publishExam(exam.id).subscribe({
        next: () => {
          this.toastService.success(this.translateService.instant('exams.messages.examPublished'));
          this.loadExams();
        },
        error: (err: any) => {
          this.toastService.error(err.message);
        }
      });
    }
  }

  async onDelete(exam: ExamListItem): Promise<void> {
    const confirmed = await this.confirmationService.confirm({
      title: this.translateService.instant('exams.messages.confirmDeleteTitle'),
      text: this.translateService.instant('exams.messages.confirmDelete'),
      icon: 'warning',
      confirmButtonText: this.translateService.instant('exams.actions.delete'),
      confirmButtonColor: '#dc3545'
    });

    if (confirmed) {
      this.examService.deleteExam(exam.id).subscribe({
        next: () => {
          this.toastService.success(this.translateService.instant('exams.messages.examDeleted'));
          this.loadExams();
        },
        error: (err: any) => {
          this.toastService.error(err.message);
        }
      });
    }
  }

  getStatusBadgeClass(isPublished: boolean): string {
    return isPublished ? 'badge bg-success' : 'badge bg-warning text-dark';
  }

  getStatusText(isPublished: boolean): string {
    return this.translateService.instant(isPublished ? 'exams.filters.published' : 'exams.filters.draft');
  }

  formatDate(dateString: string): string {
    const date = new Date(dateString);
    return date.toLocaleDateString('en-US', { 
      year: 'numeric', 
      month: 'short', 
      day: 'numeric',
      hour: '2-digit',
      minute: '2-digit'
    });
  }
}
