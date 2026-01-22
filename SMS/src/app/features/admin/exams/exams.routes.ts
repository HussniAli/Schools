import { Routes } from '@angular/router';
import { ExamListComponent } from './exam-list/exam-list.component';
import { ExamFormComponent } from './exam-form/exam-form.component';
import { ExamQuestionsComponent } from './exam-questions/exam-questions.component';

export const EXAMS_ROUTES: Routes = [
  {
    path: '',
    component: ExamListComponent
  },
  {
    path: 'add',
    component: ExamFormComponent
  },
  {
    path: 'edit/:id',
    component: ExamFormComponent
  },
  {
    path: 'view/:id',
    component: ExamFormComponent
  },
  {
    path: ':id/questions',
    component: ExamQuestionsComponent
  }
];
