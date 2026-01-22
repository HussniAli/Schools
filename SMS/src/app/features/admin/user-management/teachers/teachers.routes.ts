import { Routes } from '@angular/router';

export const teachersRoutes: Routes = [
  {
    path: '',
    loadComponent: () => import('./teachers-list/teachers-list.component').then(m => m.TeachersListComponent)
  },
  {
    path: 'add',
    loadComponent: () => import('./teacher-form/teacher-form.component').then(m => m.TeacherFormComponent)
  },
  {
    path: 'edit/:id',
    loadComponent: () => import('./teacher-form/teacher-form.component').then(m => m.TeacherFormComponent)
  },
  {
    path: 'view/:id',
    loadComponent: () => import('./teacher-form/teacher-form.component').then(m => m.TeacherFormComponent)
  }
];
