import { Component, OnInit, signal, computed, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, ActivatedRoute, Router, Params } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { AcademicYearService } from '../../../../../../core/services/academic-year.service';
import {
  AcademicYearListItemDto,
  GetYearsQuery,
  SortBy,
  SortDir,
  PagedResult
} from '../../../../../../core/models/academic-year.models';

@Component({
  selector: 'app-academic-years-list',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule, TranslateModule],
  templateUrl: './academic-years-list.component.html',
  })
export class AcademicYearsListComponent implements OnInit {
  private academicYearService = inject(AcademicYearService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private translateService = inject(TranslateService);

  // State signals
  loading = signal(false);
  error = signal<string | null>(null);
  academicYears = signal<PagedResult<AcademicYearListItemDto> | null>(null);

  // Query parameters
  page = signal(1);
  pageSize = signal(10);
  searchTerm = signal('');
  sortBy = signal<SortBy>('StartDate');
  sortDir = signal<SortDir>('desc');
  isCurrentYear = signal<boolean | undefined>(undefined);

  // Computed values
  items = computed(() => this.academicYears()?.items ?? []);
  totalCount = computed(() => this.academicYears()?.totalCount ?? 0);
  totalPages = computed(() => this.academicYears()?.totalPages ?? 0);
  hasPreviousPage = computed(() => this.academicYears()?.hasPreviousPage ?? false);
  hasNextPage = computed(() => this.academicYears()?.hasNextPage ?? false);

  // Sort options with translation keys
  sortByOptions: { value: SortBy; labelKey: string }[] = [
    { value: 'Name', labelKey: 'academicYears.sortOptions.name' },
    { value: 'StartDate', labelKey: 'academicYears.sortOptions.startDate' },
    { value: 'EndDate', labelKey: 'academicYears.sortOptions.endDate' },
    { value: 'IsCurrentYear', labelKey: 'academicYears.sortOptions.isCurrentYear' }
  ];

  sortDirOptions: { value: SortDir; labelKey: string }[] = [
    { value: 'asc', labelKey: 'academicYears.sortDirectionOptions.asc' },
    { value: 'desc', labelKey: 'academicYears.sortDirectionOptions.desc' }
  ];

  // Filter options with translation keys
  currentYearFilterOptions: { value: string; labelKey: string }[] = [
    { value: '', labelKey: 'academicYears.filterOptions.all' },
    { value: 'true', labelKey: 'academicYears.filterOptions.currentYearOnly' },
    { value: 'false', labelKey: 'academicYears.filterOptions.nonCurrentYearOnly' }
  ];

  ngOnInit(): void {
    // Subscribe to query parameters
    this.route.queryParams.subscribe(params => {
      this.updateFromQueryParams(params);
      this.loadAcademicYears();
    });
  }

  private updateFromQueryParams(params: Params): void {
    this.page.set(+(params['page'] || 1));
    this.pageSize.set(+(params['pageSize'] || 10));
    this.searchTerm.set(params['searchTerm'] || '');
    this.sortBy.set((params['sortBy'] || 'StartDate') as SortBy);
    this.sortDir.set((params['sortDir'] || 'desc') as SortDir);
    
    if (params['isCurrentYear'] !== undefined && params['isCurrentYear'] !== null && params['isCurrentYear'] !== '') {
      this.isCurrentYear.set(params['isCurrentYear'] === 'true' || params['isCurrentYear'] === true);
    } else {
      this.isCurrentYear.set(undefined);
    }
  }

  private buildQueryParams(): Params {
    const params: Params = {
      page: this.page(),
      pageSize: this.pageSize(),
      sortBy: this.sortBy(),
      sortDir: this.sortDir()
    };

    if (this.searchTerm().trim()) {
      params['searchTerm'] = this.searchTerm().trim();
    }

    if (this.isCurrentYear() !== undefined) {
      params['isCurrentYear'] = this.isCurrentYear();
    }

    return params;
  }

  private updateQueryParams(): void {
    const params = this.buildQueryParams();
    // Explicitly remove params that are undefined/null/empty to ensure they're removed from URL
    const queryParams: Params = {};
    
    if (params['page']) queryParams['page'] = params['page'];
    if (params['pageSize']) queryParams['pageSize'] = params['pageSize'];
    if (params['sortBy']) queryParams['sortBy'] = params['sortBy'];
    if (params['sortDir']) queryParams['sortDir'] = params['sortDir'];
    if (params['searchTerm']) queryParams['searchTerm'] = params['searchTerm'];
    if (params['isCurrentYear'] !== undefined) queryParams['isCurrentYear'] = params['isCurrentYear'];
    
    this.router.navigate([], {
      relativeTo: this.route,
      queryParams: queryParams,
      queryParamsHandling: ''
    });
  }

  loadAcademicYears(): void {
    this.loading.set(true);
    this.error.set(null);

    const query: GetYearsQuery = {
      page: this.page(),
      pageSize: this.pageSize(),
      sortBy: this.sortBy(),
      sortDir: this.sortDir()
    };

    if (this.searchTerm().trim()) {
      query.searchTerm = this.searchTerm().trim();
    }

    if (this.isCurrentYear() !== undefined) {
      query.isCurrentYear = this.isCurrentYear();
    }

    this.academicYearService.getYears(query).subscribe({
      next: (result) => {
        this.academicYears.set(result);
        this.loading.set(false);
      },
      error: (err) => {
        this.error.set(err.message || 'Failed to load academic years');
        this.loading.set(false);
      }
    });
  }

  onSearch(): void {
    this.page.set(1); // Reset to first page on search
    this.updateQueryParams();
  }

  onSearchTermChange(value: string): void {
    this.searchTerm.set(value);
    // If search term is cleared, immediately update query params and reload
    if (!value.trim()) {
      this.page.set(1);
      this.updateQueryParams();
    }
  }

  onSearchClear(): void {
    this.searchTerm.set('');
    this.page.set(1);
    this.updateQueryParams();
  }

  onSortByChange(value: SortBy): void {
    this.sortBy.set(value);
    this.page.set(1); // Reset to first page on sort change
    this.updateQueryParams();
  }

  onSortDirChange(value: SortDir): void {
    this.sortDir.set(value);
    this.page.set(1); // Reset to first page on sort change
    this.updateQueryParams();
  }

  onCurrentYearFilterChange(value: string): void {
    if (value === '') {
      this.isCurrentYear.set(undefined);
    } else {
      this.isCurrentYear.set(value === 'true');
    }
    this.page.set(1); // Reset to first page on filter change
    this.updateQueryParams();
  }

  onPageSizeChange(value: number): void {
    this.pageSize.set(value);
    this.page.set(1); // Reset to first page on page size change
    this.updateQueryParams();
  }

  goToPage(pageNumber: number): void {
    if (pageNumber >= 1 && pageNumber <= this.totalPages()) {
      this.page.set(pageNumber);
      this.updateQueryParams();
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

  formatDate(dateString: string): string {
    const date = new Date(dateString);
    return date.toLocaleDateString('en-US', {
      year: 'numeric',
      month: 'short',
      day: 'numeric'
    });
  }

  getSortIcon(column: SortBy): string {
    if (this.sortBy() !== column) {
      return 'bi-arrow-down-up';
    }
    return this.sortDir() === 'asc' ? 'bi-arrow-up' : 'bi-arrow-down';
  }

  onSortClick(column: SortBy): void {
    if (this.sortBy() === column) {
      // Toggle sort direction
      this.onSortDirChange(this.sortDir() === 'asc' ? 'desc' : 'asc');
    } else {
      // Set new sort column
      this.onSortByChange(column);
    }
  }

  // Expose Math for use in template
  Math = Math;
}
