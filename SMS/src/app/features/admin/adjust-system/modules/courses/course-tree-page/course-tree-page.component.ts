import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, ActivatedRoute, Router } from '@angular/router';
import { TranslateModule } from '@ngx-translate/core';
import { CourseService, CourseListDto } from '../../../../../../core/services/course.service';
import { CoursesTreeComponent } from '../components/courses-tree/courses-tree.component';

@Component({
  selector: 'app-course-tree-page',
  standalone: true,
  imports: [CommonModule, RouterModule, TranslateModule, CoursesTreeComponent],
  templateUrl: './course-tree-page.component.html',
  })
export class CourseTreePageComponent implements OnInit {
  private courseService = inject(CourseService);
  private route = inject(ActivatedRoute);
  router = inject(Router);

  // State
  loading = signal(false);
  courses = signal<CourseListDto[]>([]);
  selectedCourseId: number | null = null;

  ngOnInit(): void {
    // Get course id from route params if provided
    this.route.params.subscribe(params => {
      this.selectedCourseId = params['id'] ? +params['id'] : null;
      this.loadCourses();
    });
  }

  loadCourses(): void {
    this.loading.set(true);

    // Load all courses (use a large page size)
    const params = {
      pageNumber: 1,
      pageSize: 1000,
      searchTerm: undefined,
      sortBy: 'bookNameAr',
      sortDescending: false
    };

    this.courseService.getAll(params).subscribe({
      next: (data) => {
        this.courses.set(data.items);
        this.loading.set(false);
      },
      error: (err) => {
        console.error('Failed to load courses:', err);
        this.loading.set(false);
      }
    });
  }

  onCourseSelected(course: CourseListDto): void {
    // Navigate back to courses list and highlight the selected course
    this.router.navigate(['/admin/adjustsystem/courses'], {
      queryParams: { selectedId: course.id }
    });
  }

  onStageSelected(stage: { id: number; nameAr: string } | null): void {
    // Optional: handle stage selection
  }

  onGradeSelected(data: { stage: { id: number; nameAr: string }; grade: { id: number; nameAr: string } } | null): void {
    // Optional: handle grade selection
  }
}
