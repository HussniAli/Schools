import { Routes } from '@angular/router';
import { adminGuard } from '../../../../../core/guards/role.guard';

export const coursesRoutes: Routes = [
  {
    path: '',
    loadComponent: () => import('./courses-list/courses-list.component').then(m => m.CoursesListComponent),
    canActivate: [adminGuard]
  },
  {
    path: 'add',
    loadComponent: () => import('./course-form/course-form.component').then(m => m.CourseFormComponent),
    canActivate: [adminGuard]
  },
  {
    path: 'edit/:id',
    loadComponent: () => import('./course-form/course-form.component').then(m => m.CourseFormComponent),
    canActivate: [adminGuard]
  },
  {
    path: 'details/:id',
    loadComponent: () => import('./course-details/course-details.component').then(m => m.CourseDetailsComponent),
    canActivate: [adminGuard]
  },
  {
    path: 'course-tree/:id',
    loadComponent: () => import('./course-tree-page/course-tree-page.component').then(m => m.CourseTreePageComponent),
    canActivate: [adminGuard]
  }
];
