import { Routes } from '@angular/router';
import { 
  adminGuard, 
  teacherGuard, 
  studentGuard, 
  adminOrTeacherGuard,
  authenticatedGuard 
} from './core/guards/role.guard';

export const routes: Routes = [
  {
    path: '',
    redirectTo: '/dashboard',
    pathMatch: 'full'
  },
  {
    path: 'login',
    loadComponent: () => import('./features/auth/login/login').then(m => m.Login)
  },
  // Main layout with sidebar and header - accessible to all authenticated users
  {
    path: '',
    loadComponent: () => import('./shared/layout/main-layout/main-layout.component').then(m => m.MainLayoutComponent),
    canActivate: [authenticatedGuard],
    children: [
      // Dashboard - accessible to all roles
      {
        path: 'dashboard',
        loadComponent: () => import('./features/dashboard/dashboard').then(m => m.Dashboard),
        canActivate: [authenticatedGuard]
      },
      // Student routes
      {
        path: 'student',
        canActivate: [studentGuard],
        children: [
          {
            path: '',
            redirectTo: 'dashboard',
            pathMatch: 'full'
          },
          {
            path: 'dashboard',
            loadComponent: () => import('./features/student/student-dashboard/student-dashboard.component').then(m => m.StudentDashboardComponent)
          },
          {
            path: 'assignments',
            loadComponent: () => import('./features/dashboard/dashboard').then(m => m.Dashboard) // Placeholder - replace with actual component
          },
          {
            path: 'grades',
            loadComponent: () => import('./features/dashboard/dashboard').then(m => m.Dashboard) // Placeholder - replace with actual component
          },
          {
            path: 'schedule',
            loadComponent: () => import('./features/dashboard/dashboard').then(m => m.Dashboard) // Placeholder - replace with actual component
          },
          {
            path: 'exams',
            loadComponent: () => import('./features/dashboard/dashboard').then(m => m.Dashboard) // Placeholder - replace with actual component
          }
        ]
      },
      // Teacher routes
      {
        path: 'teacher',
        canActivate: [teacherGuard],
        children: [
          {
            path: '',
            redirectTo: 'dashboard',
            pathMatch: 'full'
          },
          {
            path: 'dashboard',
            loadComponent: () => import('./features/teacher/teacher-dashboard/teacher-dashboard.component').then(m => m.TeacherDashboardComponent)
          },
          {
            path: 'classes',
            loadComponent: () => import('./features/teacher/teacher-classes/teacher-classes.component').then(m => m.TeacherClassesComponent)
          },
          {
            path: 'students',
            loadComponent: () => import('./features/dashboard/dashboard').then(m => m.Dashboard) // Placeholder - replace with actual component
          },
          {
            path: 'attendance',
            loadComponent: () => import('./features/dashboard/dashboard').then(m => m.Dashboard) // Placeholder - replace with actual component
          },
          {
            path: 'assignments',
            loadComponent: () => import('./features/dashboard/dashboard').then(m => m.Dashboard) // Placeholder - replace with actual component
          },
          {
            path: 'grades',
            loadComponent: () => import('./features/dashboard/dashboard').then(m => m.Dashboard) // Placeholder - replace with actual component
          },
          {
            path: 'schedule',
            loadComponent: () => import('./features/teacher/teacher-schedule/teacher-schedule.component').then(m => m.TeacherScheduleComponent)
          }
        ]
      },
      // Admin only routes
      {
        path: 'admin',
        canActivate: [adminGuard],
        children: [
          {
            path: '',
            redirectTo: 'adjustsystem',
            pathMatch: 'full'
          },
          {
            path: 'adjustsystem',
            loadComponent: () => import('./features/admin/adjust-system/adjust-system.component').then(m => m.AdjustSystemComponent)
          },
          {
            path: 'adjustsystem/educational-stages',
            loadChildren: () => import('./features/admin/adjust-system/modules/educational-stages/educational-stages.routes').then(m => m.educationalStagesRoutes)
          },
          {
            path: 'adjustsystem/documents',
            loadComponent: () => import('./features/admin/adjust-system/modules/documents/documents.component').then(m => m.DocumentsComponent)
          },
          {
            path: 'adjustsystem/school-data',
            loadComponent: () => import('./features/admin/adjust-system/modules/school-data/school-data.component').then(m => m.SchoolDataComponent)
          },
          {
            path: 'adjustsystem/academic-year',
            loadChildren: () => import('./features/admin/adjust-system/modules/academic-years/academic-years.routes').then(m => m.academicYearRoutes)
          },
          {
            path: 'adjustsystem/grades-and-sections',
            loadComponent: () => import('./features/admin/adjust-system/modules/grades-and-sections/grades-and-sections.component').then(m => m.GradesAndSectionsComponent)
          },
          {
            path: 'adjustsystem/subjects',
            loadChildren: () => import('./features/admin/adjust-system/modules/subjects/subjects.routes').then(m => m.subjectsRoutes)
          },
          {
            path: 'adjustsystem/financial-year',
            loadComponent: () => import('./features/admin/adjust-system/modules/financial-year/financial-year.component').then(m => m.FinancialYearComponent)
          },
          {
            path: 'adjustsystem/permissions',
            loadComponent: () => import('./features/admin/adjust-system/modules/permissions/permissions.component').then(m => m.PermissionsComponent)
          },
          {
            path: 'adjustsystem/courses',
            loadChildren: () => import('./features/admin/adjust-system/modules/courses/courses.routes').then(m => m.coursesRoutes)
          },
          {
            path: 'adjustsystem/questions',
            loadChildren: () => import('./features/admin/adjust-system/modules/questions/questions.routes').then(m => m.questionsRoutes)
          },
          {
            path: 'adjustsystem/outgoing-data',
            redirectTo: 'adjustsystem/courses',
            pathMatch: 'full'
          },
          {
            path: 'adjustsystem/schedule',
            loadComponent: () => import('./features/admin/adjust-system/modules/schedule/schedule.component').then(m => m.ScheduleComponent)
          },
          {
            path: 'section-schedules',
            loadComponent: () => import('./features/admin/section-schedules/section-schedules.component').then(m => m.SectionSchedulesComponent)
          },
          {
            path: 'adjustsystem/fees',
            loadChildren: () => import('./features/admin/adjust-system/modules/fees/fees.routes').then(m => m.feesRoutes)
          },
          {
            path: 'adjustsystem/evaluation-criteria',
            loadComponent: () => import('./features/admin/adjust-system/modules/evaluation-criteria/evaluation-criteria.component').then(m => m.EvaluationCriteriaComponent)
          },
          {
            path: 'adjustsystem/student-promotion',
            loadComponent: () => import('./features/admin/adjust-system/modules/student-promotion/student-promotion.component').then(m => m.StudentPromotionComponent)
          },
          {
            path: 'users',
            loadComponent: () => import('./features/admin/user-management/user-management.component').then(m => m.UserManagementComponent)
          },
          {
            path: 'users/students',
            loadChildren: () => import('./features/admin/user-management/students/students.routes').then(m => m.studentsRoutes),
            canActivate: [adminOrTeacherGuard]
          },
          {
            path: 'users/teachers',
            loadChildren: () => import('./features/admin/user-management/teachers/teachers.routes').then(m => m.teachersRoutes),
            canActivate: [adminGuard]
          },
          {
            path: 'users/parents',
            loadChildren: () => import('./features/admin/user-management/parents/parents.routes').then(m => m.parentsRoutes),
            canActivate: [adminGuard]
          },
          {
            path: 'users/admins',
            loadChildren: () => import('./features/admin/user-management/admins/admins.routes').then(m => m.adminsRoutes),
            canActivate: [adminGuard]
          },
          {
            path: 'classes',
            loadComponent: () => import('./features/admin/classes/classes.component').then(m => m.ClassesComponent),
            canActivate: [adminGuard]
          },
          {
            path: 'financial-management',
            loadComponent: () => import('./features/admin/financial-management/financial-management.component').then(m => m.FinancialManagementComponent),
            canActivate: [adminGuard]
          },
          {
            path: 'financial-management/student-fees-plan',
            loadComponent: () => import('./features/admin/financial-management/student-fees-plan/student-fees-plan.component').then(m => m.StudentFeesPlanComponent),
            canActivate: [adminGuard]
          },
          {
            path: 'financial-management/payment',
            loadComponent: () => import('./features/admin/financial-management/payment/payment.component').then(m => m.PaymentComponent),
            canActivate: [adminGuard]
          },
          {
            path: 'exams',
            loadChildren: () => import('./features/admin/exams/exams.routes').then(m => m.EXAMS_ROUTES),
            canActivate: [adminGuard]
          }
        ]
      },
      {
        path: 'academic-years',
        canActivate: [adminGuard],
        loadChildren: () => import('./features/admin/adjust-system/modules/academic-years/academic-years.routes').then(m => m.academicYearRoutes)
      },
      // Legacy route - redirect to admin/adjustsystem
      {
        path: 'adjustsystem',
        redirectTo: '/admin/adjustsystem',
        pathMatch: 'full'
      },
      // Admin and Teacher routes
      {
        path: 'academic-year',
        loadComponent: () => import('./features/dashboard/dashboard').then(m => m.Dashboard),
        canActivate: [adminOrTeacherGuard]
      },
      {
        path: 'teachers',
        loadComponent: () => import('./features/dashboard/dashboard').then(m => m.Dashboard),
        canActivate: [adminGuard]
      },
      {
        path: 'classes',
        loadComponent: () => import('./features/dashboard/dashboard').then(m => m.Dashboard),
        canActivate: [adminOrTeacherGuard]
      },
      {
        path: 'subjects',
        loadComponent: () => import('./features/dashboard/dashboard').then(m => m.Dashboard),
        canActivate: [adminOrTeacherGuard]
      },
      {
        path: 'attendance',
        loadComponent: () => import('./features/dashboard/dashboard').then(m => m.Dashboard),
        canActivate: [adminOrTeacherGuard]
      },
      {
        path: 'assignments',
        loadComponent: () => import('./features/dashboard/dashboard').then(m => m.Dashboard),
        canActivate: [authenticatedGuard]
      },
      {
        path: 'exams',
        loadComponent: () => import('./features/dashboard/dashboard').then(m => m.Dashboard),
        canActivate: [authenticatedGuard]
      },
      {
        path: 'complaints',
        loadComponent: () => import('./features/dashboard/dashboard').then(m => m.Dashboard),
        canActivate: [authenticatedGuard]
      }
    ]
  },
  {
    path: '**',
    loadComponent: () => import('./features/not-found/not-found.component').then(m => m.NotFoundComponent)
  }
];
