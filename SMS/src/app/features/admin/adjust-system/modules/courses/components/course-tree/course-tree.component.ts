import { Component, OnInit, OnChanges, SimpleChanges, signal, inject, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { UnitDto, LessonDto } from '../../../../../../../core/models/course-details.models';

@Component({
  selector: 'app-course-tree',
  standalone: true,
  imports: [CommonModule, FormsModule, TranslateModule],
  templateUrl: './course-tree.component.html',
  })
export class CourseTreeComponent implements OnInit, OnChanges {
  private translateService = inject(TranslateService);

  @Input() units: UnitDto[] = [];
  @Output() unitSelected = new EventEmitter<UnitDto>();
  @Output() lessonSelected = new EventEmitter<{ unit: UnitDto; lesson: LessonDto }>();

  // State
  searchTerm = signal('');
  
  // Expanded states
  expandedUnits = signal<Set<number>>(new Set());
  
  // Selected items
  selectedUnitId = signal<number | null>(null);
  selectedLessonId = signal<number | null>(null);

  ngOnInit(): void {
    // Auto-expand all units by default
    if (this.units.length > 0) {
      this.expandedUnits.set(new Set(this.units.map(u => u.id)));
    }
  }

  ngOnChanges(changes: SimpleChanges): void {
    // Update expanded units when units input changes
    if (changes['units'] && this.units.length > 0) {
      const currentExpanded = this.expandedUnits();
      const newExpanded = new Set<number>();
      
      this.units.forEach(unit => {
        if (currentExpanded.has(unit.id)) {
          newExpanded.add(unit.id);
        }
      });
      
      // If no units were expanded, expand all
      if (newExpanded.size === 0) {
        this.units.forEach(unit => newExpanded.add(unit.id));
      }
      
      this.expandedUnits.set(newExpanded);
    }
  }

  toggleUnit(unitId: number): void {
    this.expandedUnits.update(set => {
      const newSet = new Set(set);
      if (newSet.has(unitId)) {
        newSet.delete(unitId);
      } else {
        newSet.add(unitId);
      }
      return newSet;
    });
  }

  onUnitClick(unit: UnitDto, event: Event): void {
    event.stopPropagation();
    this.selectedUnitId.set(unit.id);
    this.selectedLessonId.set(null);
    this.unitSelected.emit(unit);
    
    // Expand unit if not expanded
    if (!this.expandedUnits().has(unit.id)) {
      this.expandedUnits.update(set => {
        const newSet = new Set(set);
        newSet.add(unit.id);
        return newSet;
      });
    }
  }

  onLessonClick(lesson: LessonDto, unit: UnitDto, event: Event): void {
    event.stopPropagation();
    this.selectedLessonId.set(lesson.id);
    // Also ensure unit is selected
    this.selectedUnitId.set(unit.id);
    // Emit unit first to ensure parent component has it selected
    this.unitSelected.emit(unit);
    // Then emit lesson
    this.lessonSelected.emit({ unit, lesson });
  }

  isUnitExpanded(unitId: number): boolean {
    return this.expandedUnits().has(unitId);
  }

  isUnitSelected(unitId: number): boolean {
    return this.selectedUnitId() === unitId && this.selectedLessonId() === null;
  }

  isLessonSelected(lessonId: number): boolean {
    return this.selectedLessonId() === lessonId;
  }

  getFilteredUnits(): UnitDto[] {
    const search = this.searchTerm().toLowerCase().trim();
    if (!search) {
      return this.units;
    }

    return this.units
      .map(unit => {
        const matchesUnit = unit.nameAr.toLowerCase().includes(search) ||
                           (unit.nameEn && unit.nameEn.toLowerCase().includes(search));
        
        const filteredLessons = unit.lessons.filter(lesson =>
          lesson.nameAr.toLowerCase().includes(search) ||
          (lesson.nameEn && lesson.nameEn.toLowerCase().includes(search))
        );

        if (matchesUnit || filteredLessons.length > 0) {
          return { ...unit, lessons: filteredLessons };
        }
        return null;
      })
      .filter((u): u is UnitDto => u !== null);
  }

  refresh(): void {
    // Reset selection
    this.selectedUnitId.set(null);
    this.selectedLessonId.set(null);
  }
}
