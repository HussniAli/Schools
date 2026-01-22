import { Routes } from '@angular/router';
import { adminGuard } from '../../../../../core/guards/role.guard';

export const feesRoutes: Routes = [
  {
    path: '',
    loadComponent: () => import('./fees-list/fees-list.component').then(m => m.FeesListComponent),
    canActivate: [adminGuard]
  },
  {
    path: 'add',
    loadComponent: () => import('./fee-form/fee-form.component').then(m => m.FeeFormComponent),
    canActivate: [adminGuard]
  },
  {
    path: 'edit/:id',
    loadComponent: () => import('./fee-form/fee-form.component').then(m => m.FeeFormComponent),
    canActivate: [adminGuard]
  }
];
