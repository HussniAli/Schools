import { Component, Input, Output, EventEmitter, OnInit, OnChanges, SimpleChanges, signal, computed, inject, effect } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { NgSelectModule } from '@ng-select/ng-select';
import { CourseService } from '../../../../core/services/course.service';
import { CourseDetailsDto, UnitDto, LessonDto } from '../../../../core/models/course-details.models';
import { LanguageService } from '../../../../shared/services/language.service';

export interface SelectedLesson {
  id: number;
  nameAr: string;
  nameEn?: string;
  name: string;
  unitId: number;
  unitNameAr: string;
  unitNameEn?: string;
  unitName: string;
  order: number;
}

@Component({
  selector: 'app-lesson-selector',
  standalone: true,
  imports: [CommonModule, FormsModule, TranslateModule, NgSelectModule],
  templateUrl: './lesson-selector.component.html',
  })
export class LessonSelectorComponent implements OnInit, OnChanges {
  @Input() courseId: number | null = null;
  @Input() selectedLessonIds: number[] = [];
  @Input() disabled: boolean = false;
  @Output() selectedLessonIdsChange = new EventEmitter<number[]>();
  @Output() selectedLessonsChange = new EventEmitter<SelectedLesson[]>();

  private courseService = inject(CourseService);
  private translateService = inject(TranslateService);
  public languageService = inject(LanguageService);

  loading = signal(false);
  courseDetails = signal<CourseDetailsDto | null>(null);
  units = signal<UnitDto[]>([]);
  selectedUnitIds = signal<number[]>([]);
  
  // Unit options for ng-select (without "All Units" option for multi-select)
  unitOptions = computed(() => {
    return this.units().map(unit => ({
      id: unit.id,
      name: this.getLocalizedName(unit.nameAr, unit.nameEn)
    }));
  });

  filteredLessons = computed(() => {
    const selectedIds = this.selectedUnitIds();
    if (selectedIds.length === 0) {
      // Return all lessons from all units, flattened
      const lessons: Array<{ lesson: LessonDto; unit: UnitDto }> = [];
      this.units().forEach(unit => {
        unit.lessons?.forEach(lesson => {
          lessons.push({ lesson, unit });
        });
      });
      return lessons;
    }
    // Return lessons only from the selected units
    const lessons: Array<{ lesson: LessonDto; unit: UnitDto }> = [];
    this.units().forEach(unit => {
      if (selectedIds.includes(unit.id)) {
        unit.lessons?.forEach(lesson => {
          lessons.push({ lesson, unit });
        });
      }
    });
    return lessons;
  });

  selectedLessons = computed(() => {
    const ids = this.selectedLessonIds; // This is an input, not a signal, but computed will still react to changes
    const result: SelectedLesson[] = [];
    
    this.units().forEach(unit => {
      unit.lessons?.forEach(lesson => {
        if (ids.includes(lesson.id)) {
          result.push({
            id: lesson.id,
            nameAr: lesson.nameAr,
            nameEn: lesson.nameEn,
            name: this.getLocalizedName(lesson.nameAr, lesson.nameEn),
            unitId: unit.id,
            unitNameAr: unit.nameAr,
            unitNameEn: unit.nameEn,
            unitName: this.getLocalizedName(unit.nameAr, unit.nameEn),
            order: lesson.order
          });
        }
      });
    });
    
    return result;
  });

  constructor() {
    // Watch for courseId changes via effect (for signal inputs in future)
    // For now, we handle it in ngOnChanges
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['courseId']) {
      const courseId = this.courseId;
      if (courseId) {
        this.loadCourseDetails(courseId);
      } else {
        this.units.set([]);
        this.selectedUnitIds.set([]);
      }
    }
  }

  ngOnInit(): void {
    if (this.courseId) {
      this.loadCourseDetails(this.courseId);
    }
  }

  loadCourseDetails(courseId: number): void {
    this.loading.set(true);
    this.courseService.getDetailsById(courseId).subscribe({
      next: (details) => {
        this.courseDetails.set(details);
        this.units.set(details.units || []);
        this.loading.set(false);
      },
      error: (err) => {
        console.error('Failed to load course details:', err);
        this.loading.set(false);
        this.units.set([]);
      }
    });
  }

  onUnitChange(unitIds: number[] | null): void {
    this.selectedUnitIds.set(unitIds || []);
  }

  toggleLesson(lessonId: number): void {
    if (this.disabled) return;

    const currentIds = [...this.selectedLessonIds];
    const index = currentIds.indexOf(lessonId);
    
    if (index > -1) {
      currentIds.splice(index, 1);
    } else {
      currentIds.push(lessonId);
    }

    this.selectedLessonIdsChange.emit(currentIds);
    this.emitSelectedLessons(currentIds);
  }

  isLessonSelected(lessonId: number): boolean {
    return this.selectedLessonIds.includes(lessonId);
  }

  selectAllLessons(): void {
    if (this.disabled) return;
    const allIds = this.filteredLessons().map(item => item.lesson.id);
    const newIds = [...new Set([...this.selectedLessonIds, ...allIds])];
    this.selectedLessonIdsChange.emit(newIds);
    this.emitSelectedLessons(newIds);
  }

  clearAllLessons(): void {
    if (this.disabled) return;
    
    let newIds: number[];
    const selectedUnitIds = this.selectedUnitIds();
    if (selectedUnitIds.length > 0) {
      // Clear only lessons from selected units
      const unitLessonIds = this.filteredLessons().map(item => item.lesson.id);
      newIds = this.selectedLessonIds.filter(id => !unitLessonIds.includes(id));
    } else {
      // Clear all lessons
      newIds = [];
    }
    
    this.selectedLessonIdsChange.emit(newIds);
    this.emitSelectedLessons(newIds);
  }

  removeLesson(lessonId: number): void {
    if (this.disabled) return;
    const newIds = this.selectedLessonIds.filter(id => id !== lessonId);
    this.selectedLessonIdsChange.emit(newIds);
    this.emitSelectedLessons(newIds);
  }

  private emitSelectedLessons(lessonIds: number[]): void {
    const result: SelectedLesson[] = [];
    this.units().forEach(unit => {
      unit.lessons?.forEach(lesson => {
        if (lessonIds.includes(lesson.id)) {
          result.push({
            id: lesson.id,
            nameAr: lesson.nameAr,
            nameEn: lesson.nameEn,
            name: this.getLocalizedName(lesson.nameAr, lesson.nameEn),
            unitId: unit.id,
            unitNameAr: unit.nameAr,
            unitNameEn: unit.nameEn,
            unitName: this.getLocalizedName(unit.nameAr, unit.nameEn),
            order: lesson.order
          });
        }
      });
    });
    this.selectedLessonsChange.emit(result);
  }

  getLocalizedName(nameAr: string, nameEn?: string): string {
    const lang = this.languageService.getCurrentLanguage();
    if (lang === 'en' && nameEn) {
      return nameEn;
    }
    return nameAr || nameEn || '';
  }

}
