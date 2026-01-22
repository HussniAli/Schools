import { Routes } from '@angular/router';
import { adminGuard } from '../../../../../core/guards/role.guard';

export const subjectsRoutes: Routes = [
  {
    path: '',
    loadComponent: () => import('./subjects-list/subjects-list.component').then(m => m.SubjectsListComponent),
    canActivate: [adminGuard]
  },
  {
    path: 'add',
    loadComponent: () => import('./subject-form/subject-form.component').then(m => m.SubjectFormComponent),
    canActivate: [adminGuard]
  },
  {
    path: 'edit/:id',
    loadComponent: () => import('./subject-form/subject-form.component').then(m => m.SubjectFormComponent),
    canActivate: [adminGuard]
  }
];
