import { Component, OnInit, signal, computed, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { SubjectService } from '../../../../../../core/services/subject.service';
import { ToastService } from '../../../../../../shared/services/toast.service';
import { ConfirmationService } from '../../../../../../shared/services/confirmation.service';
import {
  SubjectListDto,
  PaginationParams,
  PagedResult,
  SubjectType
} from '../../../../../../core/models/subject.models';

@Component({
  selector: 'app-subjects-list',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule, TranslateModule],
  templateUrl: './subjects-list.component.html',
  })
export class SubjectsListComponent implements OnInit {
  private subjectService = inject(SubjectService);
  private toastService = inject(ToastService);
  private translateService = inject(TranslateService);
  private confirmationService = inject(ConfirmationService);

  // State signals
  loading = signal(false);
  error = signal<string | null>(null);
  subjects = signal<PagedResult<SubjectListDto> | null>(null);

  // Query parameters
  page = signal(1);
  pageSize = signal(10);
  searchTerm = signal('');
  sortBy = signal<string>('code');
  sortDescending = signal(false);

  // Computed values
  items = computed(() => this.subjects()?.items ?? []);
  totalCount = computed(() => this.subjects()?.totalCount ?? 0);
  totalPages = computed(() => this.subjects()?.totalPages ?? 0);
  hasPreviousPage = computed(() => this.subjects()?.hasPreviousPage ?? false);
  hasNextPage = computed(() => this.subjects()?.hasNextPage ?? false);

  // SubjectType enum for template
  SubjectType = SubjectType;

  ngOnInit(): void {
    this.loadSubjects();
  }

  loadSubjects(): void {
    this.loading.set(true);
    this.error.set(null);

    const params: PaginationParams = {
      pageNumber: this.page(),
      pageSize: this.pageSize(),
      searchTerm: this.searchTerm().trim() || undefined,
      sortBy: this.sortBy(),
      sortDescending: this.sortDescending()
    };

    this.subjectService.getAll(params).subscribe({
      next: (result) => {
        this.subjects.set(result);
        this.loading.set(false);
      },
      error: (err) => {
        let errorMessage = 'Failed to load subjects';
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
        this.toastService.error(this.translateService.instant('subjects.errors.loadError'));
        this.loading.set(false);
      }
    });
  }

  onSearch(): void {
    this.page.set(1);
    this.loadSubjects();
  }

  onSearchClear(): void {
    this.searchTerm.set('');
    this.page.set(1);
    this.loadSubjects();
  }

  onSort(column: string): void {
    if (this.sortBy() === column) {
      this.sortDescending.set(!this.sortDescending());
    } else {
      this.sortBy.set(column);
      this.sortDescending.set(false);
    }
    this.page.set(1);
    this.loadSubjects();
  }

  onPageSizeChange(value: number): void {
    this.pageSize.set(value);
    this.page.set(1);
    this.loadSubjects();
  }

  goToPage(pageNumber: number): void {
    if (pageNumber >= 1 && pageNumber <= this.totalPages()) {
      this.page.set(pageNumber);
      this.loadSubjects();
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

  onAdd(): void {
    // Navigation handled by routerLink in template
  }

  onEdit(subject: SubjectListDto): void {
    // Navigation handled by routerLink in template
  }

  async onDelete(subject: SubjectListDto): Promise<void> {
    const confirmed = await this.confirmationService.confirmDelete(
      subject.nameAr,
      'subjects.confirmDelete'
    );

    if (!confirmed) {
      return;
    }

    this.loading.set(true);
    this.subjectService.delete(subject.id).subscribe({
      next: () => {
        this.toastService.success(this.translateService.instant('subjects.messages.deleteSuccess'));
        this.loadSubjects();
      },
      error: (err) => {
        let errorMessage = 'Failed to delete subject';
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
        this.toastService.error(errorMessage);
        this.loading.set(false);
      }
    });
  }


  onExportPdf(): void {
    // TODO: Implement PDF export
    this.toastService.info('PDF export functionality coming soon');
  }

  onExportExcel(): void {
    // TODO: Implement Excel export
    this.toastService.info('Excel export functionality coming soon');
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

  // Expose Math for use in template
  Math = Math;
}
