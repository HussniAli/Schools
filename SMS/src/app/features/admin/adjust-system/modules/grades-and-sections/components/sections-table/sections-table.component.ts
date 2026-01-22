import { Component, Input, Output, EventEmitter, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { AcademicStructureService } from '../../../../../../../core/services/academic-structure.service';
import { ToastService } from '../../../../../../../shared/services/toast.service';
import { SectionDto, SectionTreeItemDto } from '../../../../../../../core/models/academic-structure.models';

@Component({
  selector: 'app-sections-table',
  standalone: true,
  imports: [CommonModule, TranslateModule],
  templateUrl: './sections-table.component.html',
  })
export class SectionsTableComponent {
  private academicStructureService = inject(AcademicStructureService);
  private toastService = inject(ToastService);
  private translateService = inject(TranslateService);

  @Input() sections: SectionDto[] = [];
  @Input() gradeId: number | undefined = undefined;
  @Output() sectionSelected = new EventEmitter<SectionTreeItemDto>();
  @Output() sectionDeleted = new EventEmitter<void>();

  deletingId = signal<number | null>(null);

  onEdit(section: SectionDto): void {
    const sectionTreeItem: SectionTreeItemDto = {
      id: section.id,
      gradeId: section.gradeId,
      nameAr: section.nameAr,
      nameEn: section.nameEn,
      name: section.name || section.nameAr, // Use name if available, fallback to nameAr
      isActive: section.isActive
    };
    this.sectionSelected.emit(sectionTreeItem);
  }

  onDelete(section: SectionDto): void {
    const confirmed = confirm(
      this.translateService.instant('gradesAndSections.confirmDeleteSection')
    );

    if (!confirmed) {
      return;
    }

    this.deletingId.set(section.id);
    this.academicStructureService.deleteSection(section.id).subscribe({
      next: () => {
        this.deletingId.set(null);
        this.toastService.success(
          this.translateService.instant('gradesAndSections.messages.deleteSuccess')
        );
        this.sectionDeleted.emit();
      },
      error: (err) => {
        this.deletingId.set(null);
        console.error('Failed to delete section:', err);
        const errorMessage = err.error?.message || 
          this.translateService.instant('gradesAndSections.errors.deleteError');
        this.toastService.error(errorMessage);
      }
    });
  }

  isDeleting(sectionId: number): boolean {
    return this.deletingId() === sectionId;
  }
}
