import { Component, OnInit, signal, inject, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { AcademicStructureService } from '../../../../../core/services/academic-structure.service';
import { ToastService } from '../../../../../shared/services/toast.service';
import { BreadcrumbComponent } from '../../../../../shared/components/breadcrumb/breadcrumb.component';
import { StructureTreeComponent } from './components/structure-tree/structure-tree.component';
import { GradeFormComponent } from './components/grade-form/grade-form.component';
import { SectionFormComponent } from './components/section-form/section-form.component';
import { SectionsTableComponent } from './components/sections-table/sections-table.component';
import {
  StageTreeItemDto,
  GradeTreeItemDto,
  SectionTreeItemDto,
  GradeDto,
  SectionDto,
  AcademicStructureTreeDto
} from '../../../../../core/models/academic-structure.models';

@Component({
  selector: 'app-grades-and-sections',
  standalone: true,
  imports: [
    CommonModule,
    TranslateModule,
    StructureTreeComponent,
    GradeFormComponent,
    SectionFormComponent,
    SectionsTableComponent
  ],
  templateUrl: './grades-and-sections.component.html',
  })
export class GradesAndSectionsComponent implements OnInit {
  @ViewChild(StructureTreeComponent) treeComponent!: StructureTreeComponent;
  
  private academicStructureService = inject(AcademicStructureService);
  private toastService = inject(ToastService);
  private translateService = inject(TranslateService);

  // State
  loading = signal(false);
  selectedStage = signal<StageTreeItemDto | null>(null);
  selectedGrade = signal<GradeTreeItemDto | null>(null);
  selectedSection = signal<SectionTreeItemDto | null>(null);
  
  // Form modes
  gradeFormMode = signal<'create' | 'edit' | null>(null);
  sectionFormMode = signal<'create' | 'edit' | null>(null);
  
  // Data
  currentGrade = signal<GradeDto | null>(null);
  sections = signal<SectionDto[]>([]);

  ngOnInit(): void {
    // Component initialization
  }

  onStageSelected(stage: StageTreeItemDto | null): void {
    this.selectedStage.set(stage);
    this.selectedGrade.set(null);
    this.selectedSection.set(null);
    this.gradeFormMode.set(null);
    this.sectionFormMode.set(null);
    this.currentGrade.set(null);
    this.sections.set([]);
  }

  onGradeSelected(grade: GradeTreeItemDto): void {
    this.selectedGrade.set(grade);
    this.selectedSection.set(null);
    this.sectionFormMode.set(null);
    
    // Show grade form in edit mode immediately
    // The form will populate via ngOnChanges when currentGrade is set
    this.gradeFormMode.set('edit');
    
    // Load grade details and sections
    this.loadGradeDetails(grade.id);
    this.loadSections(grade.id);
  }

  onSectionSelected(section: SectionTreeItemDto): void {
    this.selectedSection.set(section);
    
    // Hide grade form when selecting a section
    this.gradeFormMode.set(null);
    this.currentGrade.set(null);
    
    // Ensure we have the grade selected for the sections list
    // The grade should already be selected from the tree (emitted before section)
    // But if not, ensure sections list still shows by keeping grade selected
    // The tree component now emits gradeSelected before sectionSelected
    
    // Load section details
    this.loadSectionDetails(section.id);
    
    // Show section form in edit mode
    this.sectionFormMode.set('edit');
  }

  onAddGrade(): void {
    if (!this.selectedStage()) {
      this.toastService.error(
        this.translateService.instant('gradesAndSections.errors.selectStageFirst')
      );
      return;
    }
    
    this.selectedGrade.set(null);
    this.selectedSection.set(null);
    this.sectionFormMode.set(null);
    this.currentGrade.set(null);
    this.sections.set([]);
    this.gradeFormMode.set('create');
  }

  onAddSection(): void {
    if (!this.selectedGrade()) {
      this.toastService.error(
        this.translateService.instant('gradesAndSections.errors.selectGradeFirst')
      );
      return;
    }
    
    this.selectedSection.set(null);
    this.sectionFormMode.set('create');
  }

  onGradeSaved(): void {
    this.toastService.success(
      this.translateService.instant('gradesAndSections.messages.saveSuccess')
    );
    if (this.treeComponent) {
      this.treeComponent.refresh();
    }
    
    // Reload sections if grade was selected
    if (this.selectedGrade()) {
      this.loadSections(this.selectedGrade()!.id);
    }
  }

  onSectionSaved(): void {
    this.toastService.success(
      this.translateService.instant('gradesAndSections.messages.saveSuccess')
    );
    if (this.treeComponent) {
      this.treeComponent.refresh();
    }
    
    // Reload sections
    if (this.selectedGrade()) {
      this.loadSections(this.selectedGrade()!.id);
    }
  }

  onGradeDeleted(): void {
    this.toastService.success(
      this.translateService.instant('gradesAndSections.messages.deleteSuccess')
    );
    if (this.treeComponent) {
      this.treeComponent.refresh();
    }
    this.selectedGrade.set(null);
    this.selectedSection.set(null);
    this.gradeFormMode.set(null);
    this.sectionFormMode.set(null);
    this.currentGrade.set(null);
    this.sections.set([]);
  }

  onSectionDeleted(): void {
    this.toastService.success(
      this.translateService.instant('gradesAndSections.messages.deleteSuccess')
    );
    if (this.treeComponent) {
      this.treeComponent.refresh();
    }
    this.selectedSection.set(null);
    this.sectionFormMode.set(null);
    
    // Reload sections
    if (this.selectedGrade()) {
      this.loadSections(this.selectedGrade()!.id);
    }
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

  private loadGradeDetails(gradeId: number): void {
    this.academicStructureService.getGrade(gradeId).subscribe({
      next: (grade) => {
        this.currentGrade.set(grade);
        // Form will populate automatically via ngOnChanges
      },
      error: (err) => {
        console.error('Failed to load grade:', err);
        this.toastService.error(
          this.translateService.instant('gradesAndSections.errors.loadError')
        );
        this.gradeFormMode.set(null);
        this.currentGrade.set(null);
      }
    });
  }

  private loadSectionDetails(sectionId: number): void {
    this.academicStructureService.getSection(sectionId).subscribe({
      next: (section) => {
        // Update the section in the list
        const sections = this.sections();
        const index = sections.findIndex(s => s.id === section.id);
        if (index >= 0) {
          sections[index] = section;
          this.sections.set([...sections]);
        } else {
          this.sections.set([...sections, section]);
        }
      },
      error: (err) => {
        console.error('Failed to load section:', err);
        this.toastService.error(
          this.translateService.instant('gradesAndSections.errors.loadError')
        );
      }
    });
  }

  private loadSections(gradeId: number): void {
    this.academicStructureService.getSectionsByGrade(gradeId).subscribe({
      next: (sections) => {
        this.sections.set(sections);
      },
      error: (err) => {
        console.error('Failed to load sections:', err);
        this.toastService.error(
          this.translateService.instant('gradesAndSections.errors.loadError')
        );
      }
    });
  }

  getSelectedSectionDto(): SectionDto | null {
    const selectedSection = this.selectedSection();
    if (!selectedSection) {
      return null;
    }
    return this.sections().find(s => s.id === selectedSection.id) || null;
  }
}
