import { Component, OnInit, signal, computed, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule, Router } from '@angular/router';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { ToastService } from '../../../../../shared/services/toast.service';
import { ConfirmationService } from '../../../../../shared/services/confirmation.service';
import { LanguageService } from '../../../../../shared/services/language.service';
import { AdminUserService } from '../../../../../core/services/admin-user.service';
import { AdminUserListItem, PaginationParams, PagedResult } from '../../../../../core/models/admin-user.models';

@Component({
  selector: 'app-admin-users-list',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule, TranslateModule],
  templateUrl: './admin-users-list.component.html',
  })
export class AdminUsersListComponent implements OnInit {
  Math = Math;
  private adminUserService = inject(AdminUserService);
  private toastService = inject(ToastService);
  private translateService = inject(TranslateService);
  private confirmationService = inject(ConfirmationService);
  private router = inject(Router);
  public languageService = inject(LanguageService);

  loading = signal(false);
  error = signal<string | null>(null);
  adminUsers = signal<PagedResult<AdminUserListItem> | null>(null);

  page = signal(1);
  pageSize = signal(10);
  searchTerm = signal('');
  sortBy = signal<string>('fullName');
  sortDescending = signal(false);

  items = computed(() => this.adminUsers()?.items ?? []);
  totalCount = computed(() => this.adminUsers()?.totalCount ?? 0);
  totalPages = computed(() => Math.ceil(this.totalCount() / this.pageSize()));
  hasPreviousPage = computed(() => this.page() > 1);
  hasNextPage = computed(() => this.page() < this.totalPages());

  ngOnInit(): void {
    this.loadAdminUsers();
  }

  loadAdminUsers(): void {
    this.loading.set(true);
    this.error.set(null);

    const params: PaginationParams = {
      pageNumber: this.page(),
      pageSize: this.pageSize(),
      searchTerm: this.searchTerm() || undefined,
      sortBy: this.sortBy(),
      sortDescending: this.sortDescending()
    };

    this.adminUserService.getAll(params).subscribe({
      next: (data) => {
        this.adminUsers.set(data);
        this.loading.set(false);
      },
      error: (err) => {
        let errorMessage = 'Failed to load admin users';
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
    this.loadAdminUsers();
  }

  onSearchClear(): void {
    this.searchTerm.set('');
    this.page.set(1);
    this.loadAdminUsers();
  }

  onSortChange(field: string): void {
    this.sortBy.set(field);
    this.page.set(1);
    this.loadAdminUsers();
  }

  onSortDirectionChange(descending: boolean): void {
    this.sortDescending.set(descending);
    this.page.set(1);
    this.loadAdminUsers();
  }

  onPageChange(newPage: number): void {
    if (newPage >= 1 && newPage <= this.totalPages()) {
      this.page.set(newPage);
      this.loadAdminUsers();
    }
  }

  onPageSizeChange(newSize: number): void {
    this.pageSize.set(newSize);
    this.page.set(1);
    this.loadAdminUsers();
  }

  onAdd(): void {
    this.router.navigate(['/admin/users/admins/add']);
  }

  onEdit(id: string): void {
    this.router.navigate(['/admin/users/admins/edit', id]);
  }

  onDelete(id: string): void {
    this.confirmationService.confirm({
      textKey: 'adminUsers.confirmDelete',
      confirmButtonTextKey: 'common.delete',
      cancelButtonTextKey: 'common.cancel',
      icon: 'warning'
    }).then((confirmed) => {
      if (confirmed) {
        this.adminUserService.delete(id).subscribe({
          next: () => {
            this.toastService.success(this.translateService.instant('adminUsers.deletedSuccessfully'));
            this.loadAdminUsers();
          },
          error: (err) => {
            let errorMessage = 'Failed to delete admin user';
            if (err.error?.message) {
              errorMessage = err.error.message;
            }
            this.toastService.error(errorMessage);
          }
        });
      }
    });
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
