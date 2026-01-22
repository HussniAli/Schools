import { Routes } from '@angular/router';
import { adminGuard } from '../../../../../core/guards/role.guard';

export const academicYearRoutes: Routes = [
  {
    path: '',
    loadComponent: () => import('./academic-years-list/academic-years-list.component').then(m => m.AcademicYearsListComponent),
    canActivate: [adminGuard]
  },
  {
    path: 'add',
    loadComponent: () => import('./academic-year-add-edit/academic-year-add-edit.component').then(m => m.AcademicYearAddEditComponent),
    canActivate: [adminGuard]
  },
  {
    path: 'edit/:id',
    loadComponent: () => import('./academic-year-add-edit/academic-year-add-edit.component').then(m => m.AcademicYearAddEditComponent),
    canActivate: [adminGuard]
  }
];
