import { Routes } from '@angular/router';

export const parentsRoutes: Routes = [
  {
    path: '',
    loadComponent: () => import('./parents-list/parents-list.component').then(m => m.ParentsListComponent)
  },
  {
    path: 'add',
    loadComponent: () => import('./parent-form/parent-form.component').then(m => m.ParentFormComponent)
  },
  {
    path: 'edit/:id',
    loadComponent: () => import('./parent-form/parent-form.component').then(m => m.ParentFormComponent)
  },
  {
    path: 'view/:id',
    loadComponent: () => import('./parent-form/parent-form.component').then(m => m.ParentFormComponent)
  }
];
