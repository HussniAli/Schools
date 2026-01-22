import { Component, OnInit, OnChanges, SimpleChanges, signal, inject, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { CourseListDto } from '../../../../../../../core/services/course.service';

interface CourseTreeNode {
  id: number;
  nameAr: string;
  nameEn?: string;
  courses: CourseListDto[];
}

interface StageNode {
  id: number;
  nameAr: string;
  nameEn?: string;
  grades: GradeNode[];
}

interface GradeNode {
  id: number;
  nameAr: string;
  nameEn?: string;
  courses: CourseListDto[];
}

@Component({
  selector: 'app-courses-tree',
  standalone: true,
  imports: [CommonModule, FormsModule, TranslateModule],
  templateUrl: './courses-tree.component.html',
  })
export class CoursesTreeComponent implements OnInit, OnChanges {
  private translateService = inject(TranslateService);

  @Input() courses: CourseListDto[] = [];
  @Output() courseSelected = new EventEmitter<CourseListDto>();
  @Output() stageSelected = new EventEmitter<{ id: number; nameAr: string } | null>();
  @Output() gradeSelected = new EventEmitter<{ stage: { id: number; nameAr: string }; grade: { id: number; nameAr: string } } | null>();

  // State
  searchTerm = signal('');
  
  // Expanded states
  expandedStages = signal<Set<number>>(new Set());
  expandedGrades = signal<Set<number>>(new Set());
  
  // Selected items
  selectedCourseId = signal<number | null>(null);
  selectedStageId = signal<number | null>(null);
  selectedGradeId = signal<number | null>(null);

  // Tree data
  tree = signal<StageNode[]>([]);

  ngOnInit(): void {
    this.buildTree();
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['courses']) {
      this.buildTree();
    }
  }

  private buildTree(): void {
    const stageMap = new Map<number, StageNode>();

    // Group courses by stage and grade
    this.courses.forEach(course => {
      const stageId = course.educationalStageId;
      const gradeId = course.gradeId;

      // Get or create stage
      let stage = stageMap.get(stageId);
      if (!stage) {
        stage = {
          id: stageId,
          nameAr: course.educationalStageName,
          grades: []
        };
        stageMap.set(stageId, stage);
      }

      // Get or create grade
      let grade = stage.grades.find(g => g.id === gradeId);
      if (!grade) {
        grade = {
          id: gradeId,
          nameAr: course.gradeName,
          courses: []
        };
        stage.grades.push(grade);
      }

      // Add course to grade
      grade.courses.push(course);
    });

    // Convert to array and sort
    const treeArray = Array.from(stageMap.values()).map(stage => ({
      ...stage,
      grades: stage.grades.sort((a, b) => a.nameAr.localeCompare(b.nameAr))
    })).sort((a, b) => a.nameAr.localeCompare(b.nameAr));

    this.tree.set(treeArray);

    // Auto-expand first stage if exists
    if (treeArray.length > 0) {
      this.expandedStages.update(set => {
        const newSet = new Set(set);
        newSet.add(treeArray[0].id);
        return newSet;
      });
    }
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

  onStageClick(stage: StageNode, event: Event): void {
    event.stopPropagation();
    if (this.selectedStageId() === stage.id) {
      // Deselect if already selected
      this.selectedStageId.set(null);
      this.selectedGradeId.set(null);
      this.selectedCourseId.set(null);
      this.stageSelected.emit(null);
      this.gradeSelected.emit(null);
    } else {
      this.selectedStageId.set(stage.id);
      this.selectedGradeId.set(null);
      this.selectedCourseId.set(null);
      this.stageSelected.emit({ id: stage.id, nameAr: stage.nameAr });
      this.gradeSelected.emit(null);
      
      // Expand stage if not expanded
      if (!this.expandedStages().has(stage.id)) {
        this.toggleStage(stage.id);
      }
    }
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

  onGradeClick(grade: GradeNode, stage: StageNode, event: Event): void {
    event.stopPropagation();
    if (this.selectedGradeId() === grade.id) {
      // Deselect if already selected
      this.selectedGradeId.set(null);
      this.selectedCourseId.set(null);
      this.gradeSelected.emit(null);
    } else {
      this.selectedStageId.set(stage.id);
      this.selectedGradeId.set(grade.id);
      this.selectedCourseId.set(null);
      this.stageSelected.emit({ id: stage.id, nameAr: stage.nameAr });
      this.gradeSelected.emit({ 
        stage: { id: stage.id, nameAr: stage.nameAr }, 
        grade: { id: grade.id, nameAr: grade.nameAr } 
      });
      
      // Expand grade if not expanded
      if (!this.expandedGrades().has(grade.id)) {
        this.expandedGrades.update(set => {
          const newSet = new Set(set);
          newSet.add(grade.id);
          return newSet;
        });
      }
    }
  }

  onCourseClick(course: CourseListDto, event: Event): void {
    event.stopPropagation();
    this.selectedCourseId.set(course.id);
    // Clear stage/grade selection when course is selected
    this.selectedStageId.set(null);
    this.selectedGradeId.set(null);
    this.stageSelected.emit(null);
    this.gradeSelected.emit(null);
    this.courseSelected.emit(course);
  }

  isStageSelected(stageId: number): boolean {
    return this.selectedStageId() === stageId && this.selectedGradeId() === null;
  }

  isGradeSelected(gradeId: number): boolean {
    return this.selectedGradeId() === gradeId;
  }

  isStageExpanded(stageId: number): boolean {
    return this.expandedStages().has(stageId);
  }

  isGradeExpanded(gradeId: number): boolean {
    return this.expandedGrades().has(gradeId);
  }

  isCourseSelected(courseId: number): boolean {
    return this.selectedCourseId() === courseId;
  }

  getFilteredTree(): StageNode[] {
    const search = this.searchTerm().toLowerCase().trim();
    if (!search) {
      return this.tree();
    }

    return this.tree()
      .map(stage => {
        const matchesStage = stage.nameAr.toLowerCase().includes(search) ||
                           (stage.nameEn && stage.nameEn.toLowerCase().includes(search));
        
        const filteredGrades = stage.grades
          .map(grade => {
            const matchesGrade = grade.nameAr.toLowerCase().includes(search) ||
                                (grade.nameEn && grade.nameEn.toLowerCase().includes(search));
            
            const filteredCourses = grade.courses.filter(course =>
              course.bookNameAr.toLowerCase().includes(search) ||
              course.bookNameEn.toLowerCase().includes(search) ||
              course.subjectName.toLowerCase().includes(search)
            );

            if (matchesGrade || filteredCourses.length > 0) {
              return { ...grade, courses: filteredCourses };
            }
            return null;
          })
          .filter((g): g is GradeNode => g !== null);

        if (matchesStage || filteredGrades.length > 0) {
          return { ...stage, grades: filteredGrades };
        }
        return null;
      })
      .filter((s): s is StageNode => s !== null);
  }

  refresh(): void {
    this.buildTree();
  }
}
