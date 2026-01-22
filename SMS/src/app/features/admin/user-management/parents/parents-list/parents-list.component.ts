import { Component, OnInit, signal, computed, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule, Router } from '@angular/router';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { ToastService } from '../../../../../shared/services/toast.service';
import { ConfirmationService } from '../../../../../shared/services/confirmation.service';
import { LanguageService } from '../../../../../shared/services/language.service';
import { ParentService } from '../../../../../core/services/parent.service';
import { ParentListItem, PaginationParams, PagedResult } from '../../../../../core/models/parent.models';

@Component({
  selector: 'app-parents-list',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule, TranslateModule],
  templateUrl: './parents-list.component.html',
  })
export class ParentsListComponent implements OnInit {
  Math = Math;
  private parentService = inject(ParentService);
  private toastService = inject(ToastService);
  private translateService = inject(TranslateService);
  private confirmationService = inject(ConfirmationService);
  private router = inject(Router);
  public languageService = inject(LanguageService);

  loading = signal(false);
  error = signal<string | null>(null);
  parents = signal<PagedResult<ParentListItem> | null>(null);

  page = signal(1);
  pageSize = signal(10);
  searchTerm = signal('');
  sortBy = signal<string>('parentNumber');
  sortDescending = signal(false);

  items = computed(() => this.parents()?.items ?? []);
  totalCount = computed(() => this.parents()?.totalCount ?? 0);
  totalPages = computed(() => Math.ceil(this.totalCount() / this.pageSize()));
  hasPreviousPage = computed(() => this.page() > 1);
  hasNextPage = computed(() => this.page() < this.totalPages());

  ngOnInit(): void {
    this.loadParents();
  }

  loadParents(): void {
    this.loading.set(true);
    this.error.set(null);

    const params: PaginationParams = {
      pageNumber: this.page(),
      pageSize: this.pageSize(),
      searchTerm: this.searchTerm() || undefined,
      sortBy: this.sortBy(),
      sortDescending: this.sortDescending()
    };

    this.parentService.getPaged(params).subscribe({
      next: (data) => {
        this.parents.set(data);
        this.loading.set(false);
      },
      error: (err) => {
        let errorMessage = 'Failed to load parents';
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
    this.loadParents();
  }

  onSearchClear(): void {
    this.searchTerm.set('');
    this.page.set(1);
    this.loadParents();
  }

  onSortChange(field: string): void {
    this.sortBy.set(field);
    this.page.set(1);
    this.loadParents();
  }

  onSortDirectionChange(descending: boolean): void {
    this.sortDescending.set(descending);
    this.page.set(1);
    this.loadParents();
  }

  onPageChange(newPage: number): void {
    if (newPage >= 1 && newPage <= this.totalPages()) {
      this.page.set(newPage);
      this.loadParents();
    }
  }

  onPageSizeChange(newSize: number): void {
    this.pageSize.set(newSize);
    this.page.set(1);
    this.loadParents();
  }

  onAdd(): void {
    this.router.navigate(['/admin/users/parents/add']);
  }

  onEdit(id: number): void {
    this.router.navigate(['/admin/users/parents/edit', id]);
  }

  onView(id: number): void {
    this.router.navigate(['/admin/users/parents/view', id]);
  }

  onDelete(id: number): void {
    this.confirmationService.confirm({
      textKey: 'parents.confirmDelete',
      confirmButtonTextKey: 'common.delete',
      cancelButtonTextKey: 'common.cancel',
      icon: 'warning'
    }).then((confirmed) => {
      if (confirmed) {
        this.parentService.delete(id).subscribe({
          next: () => {
            this.toastService.success(this.translateService.instant('parents.deletedSuccessfully'));
            this.loadParents();
          },
          error: (err) => {
            let errorMessage = 'Failed to delete parent';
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
    this.toastService.info('قريباً: تصدير PDF');
  }

  onExportExcel(): void {
    // TODO: Implement Excel export
    this.toastService.info('قريباً: تصدير Excel');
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
