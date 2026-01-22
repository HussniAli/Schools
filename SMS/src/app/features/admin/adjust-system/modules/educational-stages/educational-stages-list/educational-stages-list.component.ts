import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router } from '@angular/router';
import { FormBuilder, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { EducationalStageService } from '../../../../../../core/services/educational-stage.service';
import { ToastService } from '../../../../../../shared/services/toast.service';
import {
  EducationalStageListDto,
  EducationalStageListQuery,
  AcademicYearLookup,
  PagedResult
} from '../../../../../../core/models/educational-stage.models';

@Component({
  selector: 'app-educational-stages-list',
  standalone: true,
  imports: [CommonModule, RouterModule, ReactiveFormsModule, TranslateModule],
  templateUrl: './educational-stages-list.component.html',
  })
export class EducationalStagesListComponent implements OnInit {
  private educationalStageService = inject(EducationalStageService);
  private router = inject(Router);
  private fb = inject(FormBuilder);
  private toastService = inject(ToastService);
  private translateService = inject(TranslateService);

  // State signals
  loading = signal(false);
  items = signal<EducationalStageListDto[]>([]);
  totalCount = signal(0);
  pageNumber = signal(1);
  pageSize = signal(10);

  // Filters
  filterForm!: FormGroup;
  academicYears = signal<AcademicYearLookup[]>([]);

  // Sort options
  sortByOptions = [
    { value: 'NameAr', labelKey: 'educationalStages.sortOptions.nameAr' },
    { value: 'StageOrder', labelKey: 'educationalStages.sortOptions.stageOrder' },
    { value: 'CreatedAt', labelKey: 'educationalStages.sortOptions.createdAt' }
  ];

  sortDirOptions = [
    { value: 'asc', labelKey: 'educationalStages.sortDirectionOptions.asc' },
    { value: 'desc', labelKey: 'educationalStages.sortDirectionOptions.desc' }
  ];

  ngOnInit(): void {
    this.initializeForm();
    this.loadAcademicYears();
    this.loadData();
  }

  private initializeForm(): void {
    this.filterForm = this.fb.group({
      searchTerm: [''],
      academicYearId: [null],
      sortBy: ['StageOrder'],
      sortDir: ['asc']
    });
  }

  private loadAcademicYears(): void {
    this.educationalStageService.getAcademicYearLookup().subscribe({
      next: (years) => {
        this.academicYears.set(years);
      },
      error: (err) => {
        console.error('Failed to load academic years:', err);
      }
    });
  }

  loadData(): void {
    this.loading.set(true);
    const query: EducationalStageListQuery = {
      page: this.pageNumber(),
      pageSize: this.pageSize(),
      searchTerm: this.filterForm.value.searchTerm || undefined,
      academicYearId: this.filterForm.value.academicYearId || undefined,
      sortBy: this.filterForm.value.sortBy,
      sortDir: this.filterForm.value.sortDir
    };

    this.educationalStageService.getPaged(query).subscribe({
      next: (result: PagedResult<EducationalStageListDto>) => {
        this.items.set(result.items);
        this.totalCount.set(result.totalCount);
        this.pageNumber.set(result.pageNumber);
        this.loading.set(false);
      },
      error: (err) => {
        console.error('Failed to load educational stages:', err);
        this.toastService.error(this.translateService.instant('educationalStages.loadError'));
        this.loading.set(false);
      }
    });
  }

  onSearch(): void {
    this.pageNumber.set(1);
    this.loadData();
  }

  onSearchClear(): void {
    this.filterForm.patchValue({ searchTerm: '' });
    this.onSearch();
  }

  onAcademicYearChange(): void {
    this.pageNumber.set(1);
    this.loadData();
  }

  onSortByChange(): void {
    this.loadData();
  }

  onSortDirChange(): void {
    this.loadData();
  }

  onPageSizeChange(size: number): void {
    this.pageSize.set(size);
    this.pageNumber.set(1);
    this.loadData();
  }

  onPageChange(page: number): void {
    this.pageNumber.set(page);
    this.loadData();
  }

  onEdit(id: number): void {
    this.router.navigate(['/admin/adjustsystem/educational-stages', id, 'edit']);
  }

  onDelete(id: number): void {
    if (confirm(this.translateService.instant('educationalStages.confirmDelete'))) {
      this.educationalStageService.delete(id).subscribe({
        next: () => {
          this.toastService.success(this.translateService.instant('educationalStages.deleteSuccess'));
          this.loadData();
        },
        error: (err) => {
          console.error('Failed to delete:', err);
          this.toastService.error(this.translateService.instant('educationalStages.deleteError'));
        }
      });
    }
  }

  onExportPdf(id: number): void {
    this.educationalStageService.exportPdf(id).subscribe({
      next: (blob) => {
        const url = window.URL.createObjectURL(blob);
        const link = document.createElement('a');
        link.href = url;
        link.download = `educational-stage-${id}.pdf`;
        link.click();
        window.URL.revokeObjectURL(url);
      },
      error: (err) => {
        console.error('Failed to export PDF:', err);
        this.toastService.error(this.translateService.instant('educationalStages.exportError'));
      }
    });
  }

  onExportExcel(id: number): void {
    this.educationalStageService.exportExcel(id).subscribe({
      next: (blob) => {
        const url = window.URL.createObjectURL(blob);
        const link = document.createElement('a');
        link.href = url;
        link.download = `educational-stage-${id}.xlsx`;
        link.click();
        window.URL.revokeObjectURL(url);
      },
      error: (err) => {
        console.error('Failed to export Excel:', err);
        this.toastService.error(this.translateService.instant('educationalStages.exportError'));
      }
    });
  }

  getTotalPages(): number {
    return Math.ceil(this.totalCount() / this.pageSize());
  }

  formatTime(timeStr: string): string {
    // Convert "HH:mm:ss" to "HH:mm"
    if (!timeStr) return '';
    return timeStr.substring(0, 5);
  }

  // Expose Math for template
  Math = Math;
}
