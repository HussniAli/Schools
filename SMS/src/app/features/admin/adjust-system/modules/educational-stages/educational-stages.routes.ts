import { Routes } from '@angular/router';
import { adminGuard } from '../../../../../core/guards/role.guard';

export const educationalStagesRoutes: Routes = [
  {
    path: '',
    loadComponent: () => import('./educational-stages-list/educational-stages-list.component').then(m => m.EducationalStagesListComponent),
    canActivate: [adminGuard]
  },
  {
    path: 'add',
    loadComponent: () => import('./educational-stage-add-edit/educational-stage-add-edit.component').then(m => m.EducationalStageAddEditComponent),
    canActivate: [adminGuard]
  },
  {
    path: ':id/edit',
    loadComponent: () => import('./educational-stage-add-edit/educational-stage-add-edit.component').then(m => m.EducationalStageAddEditComponent),
    canActivate: [adminGuard]
  },
  {
    path: ':id/print',
    loadComponent: () => import('./educational-stage-print/educational-stage-print.component').then(m => m.EducationalStagePrintComponent),
    canActivate: [adminGuard]
  }
];
