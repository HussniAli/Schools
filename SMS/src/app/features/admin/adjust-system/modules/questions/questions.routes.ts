import { Routes } from '@angular/router';
import { adminGuard } from '../../../../../core/guards/role.guard';

export const questionsRoutes: Routes = [
  {
    path: '',
    loadComponent: () => import('./questions-list/questions-list.component').then(m => m.QuestionsListComponent),
    canActivate: [adminGuard]
  },
  {
    path: 'add',
    loadComponent: () => import('./question-form/question-form.component').then(m => m.QuestionFormComponent),
    canActivate: [adminGuard]
  },
  {
    path: 'edit/:id',
    loadComponent: () => import('./question-form/question-form.component').then(m => m.QuestionFormComponent),
    canActivate: [adminGuard]
  },
  {
    path: 'view/:id',
    loadComponent: () => import('./question-form/question-form.component').then(m => m.QuestionFormComponent),
    canActivate: [adminGuard]
  }
];
