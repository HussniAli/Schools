import { Component, OnInit, signal, inject, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { AcademicStructureService } from '../../../../../../../core/services/academic-structure.service';
import {
  AcademicStructureTreeDto,
  StageTreeItemDto,
  GradeTreeItemDto,
  SectionTreeItemDto
} from '../../../../../../../core/models/academic-structure.models';

@Component({
  selector: 'app-structure-tree',
  standalone: true,
  imports: [CommonModule, FormsModule, TranslateModule],
  templateUrl: './structure-tree.component.html',
  })
export class StructureTreeComponent implements OnInit {
  private academicStructureService = inject(AcademicStructureService);
  private translateService = inject(TranslateService);

  @Output() stageSelected = new EventEmitter<StageTreeItemDto | null>();
  @Output() gradeSelected = new EventEmitter<GradeTreeItemDto>();
  @Output() sectionSelected = new EventEmitter<SectionTreeItemDto>();

  // State
  loading = signal(false);
  tree = signal<AcademicStructureTreeDto>({ stages: [] });
  searchTerm = signal('');
  
  // Expanded states
  expandedStages = signal<Set<number>>(new Set());
  expandedGrades = signal<Set<number>>(new Set());
  
  // Selected items
  selectedStageId = signal<number | null>(null);
  selectedGradeId = signal<number | null>(null);
  selectedSectionId = signal<number | null>(null);

  ngOnInit(): void {
    this.loadTree();
  }

  loadTree(): void {
    this.loading.set(true);
    this.academicStructureService.getTree().subscribe({
      next: (data) => {
        this.tree.set(data);
        // Auto-expand first stage if exists
        if (data.stages.length > 0) {
          this.expandedStages.update(set => {
            set.add(data.stages[0].id);
            return new Set(set);
          });
        }
        this.loading.set(false);
      },
      error: (err) => {
        console.error('Failed to load tree:', err);
        this.loading.set(false);
      }
    });
  }

  toggleStage(stageId: number): void {
    this.expandedStages.update(set => {
      const newSet = new Set(set);
      if (newSet.has(stageId)) {
        newSet.delete(stageId);
      } else {
        newSet.add(stageId);
      }
      return newSet;
    });
  }

  toggleGrade(stageId: number, gradeId: number, event: Event): void {
    event.stopPropagation();
    this.expandedGrades.update(set => {
      const newSet = new Set(set);
      if (newSet.has(gradeId)) {
        newSet.delete(gradeId);
      } else {
        newSet.add(gradeId);
      }
      return newSet;
    });
  }

  onStageClick(stage: StageTreeItemDto): void {
    this.selectedStageId.set(stage.id);
    this.selectedGradeId.set(null);
    this.selectedSectionId.set(null);
    this.stageSelected.emit(stage);
    
    // Expand stage if not expanded
    if (!this.expandedStages().has(stage.id)) {
      this.toggleStage(stage.id);
    }
  }

  onGradeClick(grade: GradeTreeItemDto, event: Event): void {
    event.stopPropagation();
    this.selectedGradeId.set(grade.id);
    this.selectedSectionId.set(null);
    this.gradeSelected.emit(grade);
    
    // Expand grade if not expanded
    if (!this.expandedGrades().has(grade.id)) {
      this.expandedGrades.update(set => {
        const newSet = new Set(set);
        newSet.add(grade.id);
        return newSet;
      });
    }
  }

  onSectionClick(section: SectionTreeItemDto, grade: GradeTreeItemDto, event: Event): void {
    event.stopPropagation();
    this.selectedSectionId.set(section.id);
    // Also ensure grade is selected so sections list shows
    this.selectedGradeId.set(grade.id);
    // Emit grade first to ensure parent component has it selected
    this.gradeSelected.emit(grade);
    // Then emit section
    this.sectionSelected.emit(section);
  }

  isStageExpanded(stageId: number): boolean {
    return this.expandedStages().has(stageId);
  }

  isGradeExpanded(gradeId: number): boolean {
    return this.expandedGrades().has(gradeId);
  }

  isStageSelected(stageId: number): boolean {
    return this.selectedStageId() === stageId && this.selectedGradeId() === null;
  }

  isGradeSelected(gradeId: number): boolean {
    return this.selectedGradeId() === gradeId;
  }

  isSectionSelected(sectionId: number): boolean {
    return this.selectedSectionId() === sectionId;
  }

  getFilteredStages(): StageTreeItemDto[] {
    const search = this.searchTerm().toLowerCase().trim();
    if (!search) {
      return this.tree().stages;
    }

    return this.tree().stages
      .map(stage => {
        const matchesStage = stage.name.toLowerCase().includes(search) ||
                           stage.nameAr.toLowerCase().includes(search) ||
                           (stage.nameEn && stage.nameEn.toLowerCase().includes(search));
        
        const filteredGrades = stage.grades
          .map(grade => {
            const matchesGrade = grade.name.toLowerCase().includes(search) ||
                                grade.nameAr.toLowerCase().includes(search) ||
                                (grade.nameEn && grade.nameEn.toLowerCase().includes(search));
            
            const filteredSections = grade.sections.filter(section =>
              section.name.toLowerCase().includes(search) ||
              section.nameAr.toLowerCase().includes(search) ||
              (section.nameEn && section.nameEn.toLowerCase().includes(search))
            );

            if (matchesGrade || filteredSections.length > 0) {
              return { ...grade, sections: filteredSections };
            }
            return null;
          })
          .filter((g): g is GradeTreeItemDto => g !== null);

        if (matchesStage || filteredGrades.length > 0) {
          return { ...stage, grades: filteredGrades };
        }
        return null;
      })
      .filter((s): s is StageTreeItemDto => s !== null);
  }

  refresh(): void {
    this.loadTree();
  }
}
