import { Routes } from '@angular/router';

export const adminsRoutes: Routes = [
  {
    path: '',
    loadComponent: () => import('./admin-users-list/admin-users-list.component').then(m => m.AdminUsersListComponent)
  },
  {
    path: 'add',
    loadComponent: () => import('./admin-user-form/admin-user-form.component').then(m => m.AdminUserFormComponent)
  },
  {
    path: 'edit/:id',
    loadComponent: () => import('./admin-user-form/admin-user-form.component').then(m => m.AdminUserFormComponent)
  },
  {
    path: 'view/:id',
    loadComponent: () => import('./admin-user-form/admin-user-form.component').then(m => m.AdminUserFormComponent)
  }
];
