import { Component, OnInit, signal, computed, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule, Router } from '@angular/router';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { ToastService } from '../../../../../shared/services/toast.service';
import { ConfirmationService } from '../../../../../shared/services/confirmation.service';
import { LanguageService } from '../../../../../shared/services/language.service';
import { TeacherService } from '../../../../../core/services/teacher.service';
import { TeacherListItem, PaginationParams, PagedResult } from '../../../../../core/models/teacher.models';

@Component({
  selector: 'app-teachers-list',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule, TranslateModule],
  templateUrl: './teachers-list.component.html',
  })
export class TeachersListComponent implements OnInit {
  Math = Math;
  private teacherService = inject(TeacherService);
  private toastService = inject(ToastService);
  private translateService = inject(TranslateService);
  private confirmationService = inject(ConfirmationService);
  private router = inject(Router);
  public languageService = inject(LanguageService);

  loading = signal(false);
  error = signal<string | null>(null);
  teachers = signal<PagedResult<TeacherListItem> | null>(null);

  page = signal(1);
  pageSize = signal(10);
  searchTerm = signal('');
  sortBy = signal<string>('employeeNumber');
  sortDescending = signal(false);

  items = computed(() => this.teachers()?.items ?? []);
  totalCount = computed(() => this.teachers()?.totalCount ?? 0);
  totalPages = computed(() => Math.ceil(this.totalCount() / this.pageSize()));
  hasPreviousPage = computed(() => this.page() > 1);
  hasNextPage = computed(() => this.page() < this.totalPages());

  ngOnInit(): void {
    this.loadTeachers();
  }

  loadTeachers(): void {
    this.loading.set(true);
    this.error.set(null);

    const params: PaginationParams = {
      pageNumber: this.page(),
      pageSize: this.pageSize(),
      searchTerm: this.searchTerm() || undefined,
      sortBy: this.sortBy(),
      sortDescending: this.sortDescending()
    };

    this.teacherService.getPaged(params).subscribe({
      next: (data) => {
        this.teachers.set(data);
        this.loading.set(false);
      },
      error: (err) => {
        let errorMessage = this.translateService.instant('teachers.loadError');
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
    this.loadTeachers();
  }

  onSearchClear(): void {
    this.searchTerm.set('');
    this.page.set(1);
    this.loadTeachers();
  }

  onSortChange(field: string): void {
    this.sortBy.set(field);
    this.page.set(1);
    this.loadTeachers();
  }

  onSortDirectionChange(descending: boolean): void {
    this.sortDescending.set(descending);
    this.page.set(1);
    this.loadTeachers();
  }

  onPageChange(newPage: number): void {
    if (newPage >= 1 && newPage <= this.totalPages()) {
      this.page.set(newPage);
      this.loadTeachers();
    }
  }

  onPageSizeChange(newSize: number): void {
    this.pageSize.set(newSize);
    this.page.set(1);
    this.loadTeachers();
  }

  onAdd(): void {
    this.router.navigate(['/admin/users/teachers/add']);
  }

  onEdit(id: number): void {
    this.router.navigate(['/admin/users/teachers/edit', id]);
  }

  onView(id: number): void {
    this.router.navigate(['/admin/users/teachers/view', id]);
  }

  onDelete(id: number): void {
    this.confirmationService.confirm({
      textKey: 'teachers.confirmDelete',
      confirmButtonTextKey: 'common.delete',
      cancelButtonTextKey: 'common.cancel',
      icon: 'warning'
    }).then((confirmed) => {
      if (confirmed) {
        this.teacherService.delete(id).subscribe({
          next: () => {
            this.toastService.success(this.translateService.instant('teachers.deletedSuccessfully'));
            this.loadTeachers();
          },
          error: (err) => {
            let errorMessage = this.translateService.instant('teachers.deleteError');
            if (err.error?.message) {
              errorMessage = err.error.message;
            }
            this.toastService.error(errorMessage);
          }
        });
      }
    });
  }

  getPhotoUrl(photoUrl?: string): string {
    if (photoUrl) {
      return photoUrl.startsWith('http') ? photoUrl : `https://localhost:44329${photoUrl}`;
    }
    return '/assets/images/default-avatar.svg';
  }

  onExportPdf(): void {
    // TODO: Implement PDF export
    this.toastService.info(this.translateService.instant('teachers.exportPdfComingSoon'));
  }

  onExportExcel(): void {
    // TODO: Implement Excel export
    this.toastService.info(this.translateService.instant('teachers.exportExcelComingSoon'));
  }

  onPrint(): void {
    window.print();
  }

  getPageNumbers(): number[] {
    const total = this.totalPages();
    const current = this.page();
    const maxPages = 5;
    const start = Math.max(1, Math.min(current - 2, total - maxPages + 1));
    const end = Math.min(start + maxPages - 1, total);
    const pages: number[] = [];
    for (let i = start; i <= end; i++) {
      pages.push(i);
    }
    return pages;
  }
}
