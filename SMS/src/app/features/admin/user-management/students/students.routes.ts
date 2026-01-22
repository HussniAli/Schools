import { Routes } from '@angular/router';

export const studentsRoutes: Routes = [
  {
    path: '',
    loadComponent: () => import('./students-list/students-list.component').then(m => m.StudentsListComponent)
  },
  {
    path: 'add',
    loadComponent: () => import('./student-form/student-form.component').then(m => m.StudentFormComponent)
  },
  {
    path: 'edit/:id',
    loadComponent: () => import('./student-form/student-form.component').then(m => m.StudentFormComponent)
  },
  {
    path: 'view/:id',
    loadComponent: () => import('./student-form/student-form.component').then(m => m.StudentFormComponent)
  }
];
