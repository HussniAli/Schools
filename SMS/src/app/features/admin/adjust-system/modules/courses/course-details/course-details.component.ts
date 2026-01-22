import { Component, OnInit, signal, inject, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, ActivatedRoute, Router } from '@angular/router';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { CourseService } from '../../../../../../core/services/course.service';
import { CourseDetailsDto, UnitDto, LessonDto } from '../../../../../../core/models/course-details.models';
import { ToastService } from '../../../../../../shared/services/toast.service';
import { CourseTreeComponent } from '../components/course-tree/course-tree.component';
import { UnitFormComponent } from '../components/unit-form/unit-form.component';
import { LessonFormComponent } from '../components/lesson-form/lesson-form.component';

@Component({
  selector: 'app-course-details',
  standalone: true,
  imports: [CommonModule, RouterModule, TranslateModule, CourseTreeComponent, UnitFormComponent, LessonFormComponent],
  templateUrl: './course-details.component.html',
  })
export class CourseDetailsComponent implements OnInit {
  @ViewChild(CourseTreeComponent) treeComponent!: CourseTreeComponent;
  
  private courseService = inject(CourseService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private toastService = inject(ToastService);
  private translateService = inject(TranslateService);

  loading = signal(false);
  error = signal<string | null>(null);
  course = signal<CourseDetailsDto | null>(null);
  
  // Selected items
  selectedUnit = signal<UnitDto | null>(null);
  selectedLesson = signal<LessonDto | null>(null);
  
  // Form modes
  unitFormMode = signal<'create' | 'edit' | null>(null);
  lessonFormMode = signal<'create' | 'edit' | null>(null);
  
  // Current unit/lesson data
  currentUnit = signal<UnitDto | null>(null);

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.loadCourseDetails(+id);
    } else {
      this.error.set('Invalid course ID');
      this.router.navigate(['/admin/adjustsystem/courses']);
    }
  }

  private loadCourseDetails(id: number): void {
    this.loading.set(true);
    this.error.set(null);

    // Try to get details with units and lessons, fallback to basic if endpoint doesn't exist
    this.courseService.getDetailsById(id).subscribe({
      next: (data: CourseDetailsDto) => {
        this.course.set(data);
        this.loading.set(false);
      },
      error: (err) => {
        // Fallback to basic course info if details endpoint doesn't exist
        this.courseService.getById(id).subscribe({
          next: (basicData) => {
            // Convert CourseListDto to CourseDetailsDto with empty units
            const detailsData: CourseDetailsDto = {
              ...basicData,
              units: []
            };
            this.course.set(detailsData);
            this.loading.set(false);
          },
          error: (fallbackErr) => {
            this.handleError(fallbackErr);
          }
        });
      }
    });
  }

  onUnitSelected(unit: UnitDto): void {
    this.selectedUnit.set(unit);
    this.selectedLesson.set(null);
    this.lessonFormMode.set(null);
    
    // Show unit form in edit mode immediately
    this.unitFormMode.set('edit');
    this.currentUnit.set(unit);
  }

  onLessonSelected(data: { unit: UnitDto; lesson: LessonDto }): void {
    this.selectedUnit.set(data.unit);
    this.selectedLesson.set(data.lesson);
    
    // Hide unit form when selecting a lesson
    this.unitFormMode.set(null);
    this.currentUnit.set(null);
    
    // Show lesson form in edit mode
    this.lessonFormMode.set('edit');
  }

  onAddUnit(): void {
    if (!this.course()) {
      this.toastService.error(
        this.translateService.instant('courses.errors.courseNotLoaded')
      );
      return;
    }
    
    this.selectedUnit.set(null);
    this.selectedLesson.set(null);
    this.lessonFormMode.set(null);
    this.currentUnit.set(null);
    this.unitFormMode.set('create');
  }

  onAddLesson(): void {
    if (!this.selectedUnit()) {
      this.toastService.error(
        this.translateService.instant('courses.errors.selectUnitFirst')
      );
      return;
    }
    
    this.selectedLesson.set(null);
    this.lessonFormMode.set('create');
  }

  onUnitSaved(): void {
    this.toastService.success(
      this.translateService.instant('courses.messages.saveSuccess')
    );
    
    // Reload unit if it was selected
    if (this.selectedUnit()) {
      const unitId = this.selectedUnit()!.id;
      this.refreshCourseDetails(() => {
        const course = this.course();
        if (course) {
          const unit = course.units.find(u => u.id === unitId);
          if (unit) {
            this.currentUnit.set(unit);
            this.selectedUnit.set(unit);
          }
        }
      });
    } else {
      this.refreshCourseDetails();
    }
    
    if (this.treeComponent) {
      this.treeComponent.refresh();
    }
  }

  onLessonSaved(): void {
    this.toastService.success(
      this.translateService.instant('courses.messages.saveSuccess')
    );
    this.refreshCourseDetails();
    
    if (this.treeComponent) {
      this.treeComponent.refresh();
    }
  }

  onUnitDeleted(): void {
    this.toastService.success(
      this.translateService.instant('courses.messages.deleteSuccess')
    );
    this.refreshCourseDetails();
    this.selectedUnit.set(null);
    this.selectedLesson.set(null);
    this.unitFormMode.set(null);
    this.lessonFormMode.set(null);
    this.currentUnit.set(null);
    
    if (this.treeComponent) {
      this.treeComponent.refresh();
    }
  }

  onLessonDeleted(): void {
    this.toastService.success(
      this.translateService.instant('courses.messages.deleteSuccess')
    );
    this.refreshCourseDetails();
    this.selectedLesson.set(null);
    this.lessonFormMode.set(null);
    
    // Keep unit selected to show unit form
    if (this.selectedUnit()) {
      this.unitFormMode.set('edit');
      this.currentUnit.set(this.selectedUnit()!);
    }
    
    if (this.treeComponent) {
      this.treeComponent.refresh();
    }
  }

  private handleError(err: any): void {
    let errorMessage = 'Failed to load course details';
    if (err.error) {
      if (typeof err.error === 'string') {
        errorMessage = err.error;
      } else if (err.error.message) {
        errorMessage = err.error.message;
      } else if (err.error.errors && Array.isArray(err.error.errors) && err.error.errors.length > 0) {
        errorMessage = err.error.errors[0];
      }
    } else if (err.message) {
      errorMessage = err.message;
    }
    this.error.set(errorMessage);
    this.toastService.error(errorMessage);
    this.loading.set(false);
    this.router.navigate(['/admin/adjustsystem/courses']);
  }

  onEdit(): void {
    const course = this.course();
    if (course) {
      this.router.navigate(['/admin/adjustsystem/courses/edit', course.id]);
    }
  }

  onBack(): void {
    this.router.navigate(['/admin/adjustsystem/courses']);
  }

  private refreshCourseDetails(callback?: () => void): void {
    const course = this.course();
    if (!course) {
      return;
    }

    this.courseService.getDetailsById(course.id).subscribe({
      next: (data: CourseDetailsDto) => {
        this.course.set(data);
        if (callback) {
          callback();
        }
      },
      error: (err) => {
        console.error('Failed to refresh course details:', err);
      }
    });
  }

  getSelectedLessonDto(): LessonDto | null {
    const selectedLesson = this.selectedLesson();
    const selectedUnit = this.selectedUnit();
    if (!selectedLesson || !selectedUnit) {
      return null;
    }
    return selectedUnit.lessons.find(l => l.id === selectedLesson.id) || null;
  }
}
