import { Component, OnInit, signal, computed, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule, Router } from '@angular/router';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { ToastService } from '../../../../../../shared/services/toast.service';
import { ConfirmationService } from '../../../../../../shared/services/confirmation.service';
import { CourseService, CourseListDto, PaginationParams, PagedResult } from '../../../../../../core/services/course.service';
import { CoursesTreeComponent } from '../components/courses-tree/courses-tree.component';

@Component({
  selector: 'app-courses-list',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule, TranslateModule, CoursesTreeComponent],
  templateUrl: './courses-list.component.html',
  })
export class CoursesListComponent implements OnInit {
  Math = Math; // Expose Math to template
  private courseService = inject(CourseService);
  private toastService = inject(ToastService);
  private translateService = inject(TranslateService);
  private confirmationService = inject(ConfirmationService);
  private router = inject(Router);

  // State signals
  loading = signal(false);
  error = signal<string | null>(null);
  courses = signal<PagedResult<CourseListDto> | null>(null);
  
  // Selected items from tree
  selectedCourse = signal<CourseListDto | null>(null);
  selectedStage = signal<{ id: number; nameAr: string } | null>(null);
  selectedGrade = signal<{ id: number; nameAr: string; stageId: number } | null>(null);

  // Query parameters
  page = signal(1);
  pageSize = signal(10);
  searchTerm = signal('');
  sortBy = signal<string>('bookNameAr');
  sortDescending = signal(false);

  // Tree modal state
  showTreeModal = signal(false);

  // Computed values
  items = computed(() => this.courses()?.items ?? []);
  totalCount = computed(() => this.courses()?.totalCount ?? 0);
  totalPages = computed(() => this.courses()?.totalPages ?? 0);
  hasPreviousPage = computed(() => this.courses()?.hasPreviousPage ?? false);
  hasNextPage = computed(() => this.courses()?.hasNextPage ?? false);

  ngOnInit(): void {
    this.loadCourses();
  }

  loadCourses(): void {
    this.loading.set(true);
    this.error.set(null);

    const params = {
      pageNumber: this.page(),
      pageSize: this.pageSize(),
      searchTerm: this.searchTerm() || undefined,
      sortBy: this.sortBy(),
      sortDescending: this.sortDescending()
    };

    this.courseService.getAll(params).subscribe({
      next: (data) => {
        this.courses.set(data);
        this.loading.set(false);
      },
      error: (err) => {
        let errorMessage = 'Failed to load courses';
        if (err.error) {
          if (typeof err.error === 'string') {
            errorMessage = err.error;
          } else if (err.error.message) {
            errorMessage = err.error.message;
          }
        }
        this.error.set(errorMessage);
        this.toastService.error(errorMessage);
        this.loading.set(false);
      }
    });
  }

  onSearch(): void {
    this.page.set(1);
    this.loadCourses();
  }

  onSearchClear(): void {
    this.searchTerm.set('');
    this.page.set(1);
    this.loadCourses();
  }

  onSort(column: string): void {
    if (this.sortBy() === column) {
      this.sortDescending.set(!this.sortDescending());
    } else {
      this.sortBy.set(column);
      this.sortDescending.set(false);
    }
    this.page.set(1);
    this.loadCourses();
  }

  onSortChange(column: string): void {
    this.sortBy.set(column);
    this.page.set(1);
    this.loadCourses();
  }

  onSortDirectionChange(descending: boolean): void {
    this.sortDescending.set(descending);
    this.page.set(1);
    this.loadCourses();
  }

  onPageSizeChange(value: number): void {
    this.pageSize.set(value);
    this.page.set(1);
    this.loadCourses();
  }

  goToPage(pageNumber: number): void {
    if (pageNumber >= 1 && pageNumber <= this.totalPages()) {
      this.page.set(pageNumber);
      this.loadCourses();
    }
  }

  goToFirstPage(): void {
    if (this.hasPreviousPage()) {
      this.goToPage(1);
    }
  }

  goToPreviousPage(): void {
    if (this.hasPreviousPage()) {
      this.goToPage(this.page() - 1);
    }
  }

  goToNextPage(): void {
    if (this.hasNextPage()) {
      this.goToPage(this.page() + 1);
    }
  }

  goToLastPage(): void {
    if (this.hasNextPage()) {
      this.goToPage(this.totalPages());
    }
  }

  onEdit(course: CourseListDto): void {
    // Navigation handled by routerLink in template
  }

  async onDelete(course: CourseListDto): Promise<void> {
    const confirmed = await this.confirmationService.confirmDelete(
      course.bookNameAr,
      'courses.confirmDelete'
    );

    if (!confirmed) {
      return;
    }

    this.loading.set(true);
    this.courseService.delete(course.id).subscribe({
      next: () => {
        this.toastService.success(this.translateService.instant('courses.messages.deleteSuccess'));
        this.loadCourses();
      },
      error: (err) => {
        let errorMessage = 'Failed to delete course';
        if (err.error) {
          if (typeof err.error === 'string') {
            errorMessage = err.error;
          } else if (err.error.message) {
            errorMessage = err.error.message;
          }
        }
        this.toastService.error(errorMessage);
        this.loading.set(false);
      }
    });
  }

  onExportPdf(): void {
    // TODO: Implement PDF export
    this.toastService.info(this.translateService.instant('common.comingSoon'));
  }

  onExportExcel(): void {
    // TODO: Implement Excel export
    this.toastService.info(this.translateService.instant('common.comingSoon'));
  }

  onPrint(): void {
    window.print();
  }

  getSortIcon(column: string): string {
    if (this.sortBy() !== column) {
      return 'bi-arrow-down-up';
    }
    return this.sortDescending() ? 'bi-arrow-down' : 'bi-arrow-up';
  }

  onCourseSelectedFromTree(course: CourseListDto): void {
    this.selectedCourse.set(course);
    // Scroll to the course in the table
    setTimeout(() => {
      const element = document.getElementById(`course-${course.id}`);
      if (element) {
        element.scrollIntoView({ behavior: 'smooth', block: 'center' });
        element.classList.add('highlight-row');
        setTimeout(() => {
          element.classList.remove('highlight-row');
        }, 2000);
      }
    }, 100);
  }

  isCourseSelected(courseId: number): boolean {
    return this.selectedCourse()?.id === courseId;
  }

  onStageSelectedFromTree(stage: { id: number; nameAr: string } | null): void {
    this.selectedStage.set(stage);
    this.selectedGrade.set(null);
    this.selectedCourse.set(null);
  }

  onGradeSelectedFromTree(data: { stage: { id: number; nameAr: string }; grade: { id: number; nameAr: string } } | null): void {
    if (data) {
      this.selectedStage.set(data.stage);
      this.selectedGrade.set({ ...data.grade, stageId: data.stage.id });
      this.selectedCourse.set(null);
    } else {
      this.selectedGrade.set(null);
    }
  }

  onAddCourse(): void {
    const grade = this.selectedGrade();
    const stage = this.selectedStage();
    
    if (grade) {
      // Navigate to add course with grade pre-selected
      this.router.navigate(['/admin/adjustsystem/courses/add'], {
        queryParams: { gradeId: grade.id, stageId: grade.stageId }
      });
    } else if (stage) {
      // Navigate to add course with stage pre-selected
      this.router.navigate(['/admin/adjustsystem/courses/add'], {
        queryParams: { stageId: stage.id }
      });
    } else {
      // Navigate to add course without pre-selection
      this.router.navigate(['/admin/adjustsystem/courses/add']);
    }
  }

  onShowTree(): void {
    this.showTreeModal.set(true);
  }

  onCloseTreeModal(): void {
    this.showTreeModal.set(false);
  }

  onTreeCourseSelected(course: CourseListDto): void {
    this.onCourseSelectedFromTree(course);
    this.onCloseTreeModal();
  }
}
