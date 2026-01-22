# Frontend Structure Documentation

## Overview
The School Management System frontend is built using **Angular 21** with **TypeScript**, following a **feature-based architecture** with clear separation of concerns. The application uses **Bootstrap 5** for styling, **RxJS** for reactive programming, and supports **RTL/LTR** languages (Arabic and English).

---

## Project Structure

```
SMS/
├── src/
│   ├── app/                    # Application source code
│   │   ├── core/               # Core functionality (singleton services, guards, interceptors)
│   │   ├── features/           # Feature modules (lazy-loaded)
│   │   ├── shared/             # Shared components, services, utilities
│   │   ├── app.config.ts       # Application configuration
│   │   ├── app.routes.ts       # Route definitions
│   │   └── app.ts              # Root component
│   ├── assets/                 # Static assets
│   │   ├── i18n/               # Translation files (ar.json, en.json)
│   │   └── images/             # Image assets
│   ├── styles/                 # Global styles
│   │   ├── _forms-theme.scss   # Form styling theme
│   │   └── styles.scss         # Global stylesheet
│   ├── index.html              # Entry HTML file
│   └── main.ts                 # Application bootstrap
├── angular.json                 # Angular CLI configuration
├── package.json                 # Dependencies and scripts
└── tsconfig.json               # TypeScript configuration
```

---

## 1. Core Module (`src/app/core/`)

### Purpose
Contains singleton services, guards, interceptors, models, and utilities that are used application-wide.

### Structure

#### **Config** (`core/config/`)
- `api.config.ts` - API base URL configuration

#### **Guards** (`core/guards/`)
- `admin.guard.ts` - Admin-only route protection
- `role.guard.ts` - Role-based route protection (admin, teacher, student, authenticated)

#### **Interceptors** (`core/interceptors/`)
- `auth.interceptor.ts` - JWT token injection and request/response handling

#### **Models** (`core/models/`) - 25 Model Files
TypeScript interfaces and types for API communication:
- `academic-structure.models.ts`
- `academic-year.models.ts`
- `admin-user.models.ts`
- `api-response.model.ts` - Standardized API response wrapper
- `attendance.models.ts`
- `auth.models.ts` - Authentication models (Login, Register, Token)
- `course-details.models.ts`
- `educational-stage.models.ts`
- `exam-question.models.ts`
- `exam.models.ts`
- `fee-plan.models.ts`
- `fee.models.ts`
- `financial-dashboard.models.ts`
- `grade.models.ts`
- `parent.models.ts`
- `payment.models.ts`
- `question.models.ts`
- `schedule.models.ts`
- `school-info.models.ts`
- `student-exam.models.ts`
- `student.models.ts`
- `subject.models.ts`
- `system-summary.models.ts`
- `teacher.models.ts`
- `users-dashboard.models.ts`

#### **Services** (`core/services/`) - 25 Service Files
HTTP services for API communication:
- `academic-structure.service.ts`
- `academic-year.service.ts`
- `admin-user.service.ts`
- `attendance.service.ts`
- `auth.service.ts` - Authentication service (login, logout, token refresh)
- `course.service.ts`
- `current-user.service.ts` - Current authenticated user context
- `educational-stage.service.ts`
- `exam-question.service.ts`
- `exam.service.ts`
- `fee-plan.service.ts`
- `fee.service.ts`
- `financial-dashboard.service.ts`
- `grade.service.ts`
- `parent.service.ts`
- `payment.service.ts`
- `question.service.ts`
- `schedule.service.ts`
- `school-info.service.ts`
- `student-exam.service.ts`
- `student.service.ts`
- `subject.service.ts`
- `system-summary.service.ts`
- `teacher.service.ts`
- `users-dashboard.service.ts`

#### **Utils** (`core/utils/`)
- `date.utils.ts` - Date manipulation utilities

---

## 2. Features Module (`src/app/features/`)

### Purpose
Feature modules organized by domain/role. Each feature is self-contained with its own components, routes, and logic.

### Structure

#### **Admin Features** (`features/admin/`)

**Adjust System** (`admin/adjust-system/`)
Main configuration hub with multiple sub-modules:
- `adjust-system.component.ts/html/css` - Main container component
- **Modules:**
  - `academic-calendar/` - Academic calendar management
  - `academic-years/` - Academic year CRUD operations
    - `academic-year-add-edit/` - Add/Edit form
    - `academic-years-list/` - List view
    - `academic-years.routes.ts` - Feature routes
  - `courses/` - Course management
    - `course-form/` - Course form
    - `course-details/` - Course details view
    - `course-tree-page/` - Course tree visualization
    - `courses-list/` - Courses list
    - `courses.routes.ts` - Feature routes
  - `documents/` - Document management
  - `educational-stages/` - Educational stage management
    - `educational-stage-add-edit/` - Add/Edit form
    - `educational-stage-print/` - Print view
    - `educational-stages-list/` - List view
    - `educational-stages.routes.ts` - Feature routes
  - `evaluation-criteria/` - Evaluation criteria
  - `fees/` - Fee management
    - `fee-form/` - Fee form
    - `fees-list/` - Fees list
    - `fees.routes.ts` - Feature routes
  - `financial-year/` - Financial year configuration
  - `grades-and-sections/` - Grade and section management
    - `components/` - Sub-components
  - `incoming-data/` - Data import
  - `outgoing-data/` - Data export
  - `permissions/` - Permission management
  - `questions/` - Question bank management
    - `question-form/` - Question form
    - `questions-list/` - Questions list
    - `questions.routes.ts` - Feature routes
  - `schedule/` - Schedule management
  - `school-data/` - School information
    - `components/` - Sub-components
  - `screen-settings/` - Screen settings
  - `student-promotion/` - Student promotion
  - `subjects/` - Subject management
  - `topic-component/` - Topic component

**Classes** (`admin/classes/`)
- `classes.component.ts/html/scss` - Class management
- `components/student-attendance-modal/` - Attendance modal component

**Exams** (`admin/exams/`)
- `exam-form/` - Exam form component
- `exam-list/` - Exam list component
- `exam-questions/` - Exam questions component
- `exams.routes.ts` - Feature routes

**Financial Management** (`admin/financial-management/`)
- `financial-management.component.ts/html/css` - Main financial dashboard
- `payment/` - Payment processing component
- `student-fees-plan/` - Student fee plan management

**Section Schedules** (`admin/section-schedules/`)
- `section-schedules.component.ts/html/scss` - Section schedule management

**User Management** (`admin/user-management/`)
- `user-management.component.ts/html/scss` - Main user management hub
- `admins/` - Admin user management
  - Admin CRUD components and routes
- `parents/` - Parent user management
  - Parent CRUD components and routes
- `students/` - Student user management
  - Student CRUD components and routes
- `teachers/` - Teacher user management
  - Teacher CRUD components and routes

#### **Auth Features** (`features/auth/`)
- `login/` - Login component
  - `login.ts` - Login component logic
  - `login.html` - Login template

#### **Dashboard** (`features/dashboard/`)
- `dashboard.ts` - Main dashboard component
- `dashboard.html` - Dashboard template

#### **Student Features** (`features/student/`)
- `student-dashboard/` - Student dashboard
  - `student-dashboard.component.ts/html/scss`

#### **Teacher Features** (`features/teacher/`)
- `teacher-dashboard/` - Teacher dashboard
  - `teacher-dashboard.component.ts/html/scss`
- `teacher-classes/` - Teacher class management
  - `teacher-classes.component.ts/html/scss`
- `teacher-schedule/` - Teacher schedule
  - `teacher-schedule.component.ts/html/scss`

#### **NotFound** (`features/not-found/`)
- `not-found.component.ts/html/css` - 404 error page

---

## 3. Shared Module (`src/app/shared/`)

### Purpose
Reusable components, services, directives, and utilities shared across features.

### Structure

#### **Components** (`shared/components/`)
- `base-form-page/` - Base form page component
- `breadcrumb/` - Breadcrumb navigation component
  - `breadcrumb.component.ts/html/css`
- `toast-container/` - Toast notification container
  - `toast-container.component.ts`

#### **Directives** (`shared/directives/`)
- Custom Angular directives (currently empty, ready for future directives)

#### **Layout** (`shared/layout/`)
- `app-shell/` - Application shell wrapper
- `header/` - Header component
  - `header.component.ts/html` - Top navigation bar
- `main-layout/` - Main layout wrapper
  - `main-layout.component.ts/html` - Layout with sidebar and header
- `sidebar/` - Sidebar navigation
  - `sidebar.component.ts/html` - Side navigation menu

#### **Services** (`shared/services/`)
- `confirmation.service.ts` - Confirmation dialog service
- `language.service.ts` - Language switching service
- `toast.service.ts` - Toast notification service

#### **Utils** (`shared/utils/`)
- Shared utility functions (currently empty, ready for future utilities)

---

## 4. Application Configuration

### **app.config.ts**
Application-wide configuration:
- **Router** - Route configuration
- **Animations** - Angular animations
- **HTTP Client** - HTTP configuration with interceptors
- **Translation** - ngx-translate configuration
  - Fallback language: Arabic (`ar`)
  - Custom translation loader
  - Translation files location: `/assets/i18n/`

### **app.routes.ts**
Route definitions with lazy loading:
- **Public Routes:**
  - `/login` - Login page
- **Authenticated Routes:**
  - `/dashboard` - Main dashboard (all roles)
  - `/student/*` - Student routes (student role)
  - `/teacher/*` - Teacher routes (teacher role)
  - `/admin/*` - Admin routes (admin role)
- **Route Guards:**
  - `authenticatedGuard` - Requires authentication
  - `adminGuard` - Requires admin role
  - `teacherGuard` - Requires teacher role
  - `studentGuard` - Requires student role
  - `adminOrTeacherGuard` - Requires admin or teacher role

### **app.ts**
Root application component

---

## 5. Assets

### **Translation Files** (`assets/i18n/`)
- `ar.json` - Arabic translations
- `en.json` - English translations

### **Images** (`assets/images/`)
- `avatar-placeholder.svg` - Default avatar placeholder
- `default-avatar.svg` - Default avatar image

---

## 6. Styling

### **Global Styles** (`styles.scss`)
Comprehensive global stylesheet including:
- **Bootstrap Integration** - Bootstrap 5 CSS
- **RTL/LTR Support** - Bidirectional text support
- **Layout Styles** - App shell, sidebar, header
- **Component Styles** - Cards, tables, forms, buttons
- **Theme Colors** - Primary color: `#f4b032` (gold/yellow)
- **Responsive Design** - Mobile-first approach
- **Custom Scrollbars** - Styled scrollbars
- **ng-select Styling** - Custom dropdown styling
- **Flatpickr Calendar** - Date picker styling

### **Forms Theme** (`styles/_forms-theme.scss`)
Form-specific styling and theming

---

## 7. Technology Stack

### **Core Framework**
- **Angular 21** - Frontend framework
- **TypeScript 5.9** - Programming language
- **RxJS 7.8** - Reactive programming

### **UI Libraries**
- **Bootstrap 5.3** - CSS framework
- **Bootstrap Icons 1.13** - Icon library
- **ng-bootstrap 20.0** - Angular Bootstrap components
- **ng-select 21.1** - Select dropdown component
- **SweetAlert2 11.26** - Alert/Modal dialogs
- **Chart.js 4.5** - Charting library
- **ng2-charts 8.0** - Angular Chart.js wrapper

### **Rich Text Editor**
- **Quill 2.0** - Rich text editor
- **ngx-quill 30.0** - Angular Quill wrapper

### **Date Picker**
- **Flatpickr 4.6** - Date/time picker

### **Internationalization**
- **@ngx-translate/core 17.0** - Translation service
- **@ngx-translate/http-loader 17.0** - HTTP translation loader

### **HTTP & Networking**
- **@angular/common/http** - HTTP client
- **Fetch API** - Modern fetch with credentials support

### **Build Tools**
- **@angular/cli 21.0** - Angular CLI
- **@angular/build 21.0** - Build system

---

## 8. Architecture Patterns

### **1. Feature-Based Architecture**
- Features organized by domain/role
- Each feature is self-contained
- Lazy loading for performance

### **2. Lazy Loading**
- Routes use dynamic imports
- Reduces initial bundle size
- Improves application startup time

### **3. Component-Based Architecture**
- Reusable components
- Single Responsibility Principle
- Component composition

### **4. Service Layer Pattern**
- Services handle business logic
- HTTP services for API communication
- Shared services for common functionality

### **5. Guard Pattern**
- Route protection
- Role-based access control
- Authentication checks

### **6. Interceptor Pattern**
- HTTP request/response interception
- Token injection
- Error handling

### **7. Model-Driven Development**
- TypeScript interfaces for type safety
- Models match backend DTOs
- Strong typing throughout

---

## 9. Key Features

### **Authentication & Authorization**
- JWT token-based authentication
- Refresh token mechanism
- Role-based access control (Admin, Teacher, Student)
- Route guards for protection
- Token storage in memory/localStorage

### **Internationalization (i18n)**
- Multi-language support (Arabic, English)
- RTL/LTR layout support
- Language switching service
- Translation files in JSON format

### **Responsive Design**
- Mobile-first approach
- Bootstrap grid system
- Responsive sidebar (collapsible on mobile)
- Touch-friendly interface

### **User Experience**
- Toast notifications
- Confirmation dialogs
- Loading states
- Error handling
- Breadcrumb navigation

### **Data Visualization**
- Chart.js integration
- Financial dashboard charts
- Statistical data visualization

### **Form Handling**
- Reactive forms
- Form validation
- Custom form components
- Rich text editor support

---

## 10. Routing Structure

### **Public Routes**
```
/login                    # Login page
```

### **Authenticated Routes**
```
/dashboard                # Main dashboard (all roles)
```

### **Student Routes**
```
/student/dashboard        # Student dashboard
/student/assignments      # Student assignments (placeholder)
/student/grades           # Student grades (placeholder)
/student/schedule         # Student schedule (placeholder)
/student/exams            # Student exams (placeholder)
```

### **Teacher Routes**
```
/teacher/dashboard        # Teacher dashboard
/teacher/classes          # Teacher classes
/teacher/students         # Teacher students (placeholder)
/teacher/attendance       # Teacher attendance (placeholder)
/teacher/assignments      # Teacher assignments (placeholder)
/teacher/grades           # Teacher grades (placeholder)
/teacher/schedule         # Teacher schedule
```

### **Admin Routes**
```
/admin/adjustsystem                    # Adjust system hub
/admin/adjustsystem/educational-stages # Educational stages
/admin/adjustsystem/documents          # Documents
/admin/adjustsystem/school-data        # School data
/admin/adjustsystem/academic-year      # Academic years
/admin/adjustsystem/grades-and-sections # Grades & sections
/admin/adjustsystem/subjects           # Subjects
/admin/adjustsystem/financial-year     # Financial year
/admin/adjustsystem/permissions        # Permissions
/admin/adjustsystem/courses            # Courses
/admin/adjustsystem/questions          # Questions
/admin/adjustsystem/schedule           # Schedule
/admin/adjustsystem/fees               # Fees
/admin/adjustsystem/evaluation-criteria # Evaluation criteria
/admin/adjustsystem/student-promotion  # Student promotion
/admin/users                           # User management hub
/admin/users/students                  # Student management
/admin/users/teachers                  # Teacher management
/admin/users/parents                   # Parent management
/admin/users/admins                    # Admin management
/admin/classes                         # Class management
/admin/financial-management            # Financial management
/admin/financial-management/student-fees-plan # Fee plans
/admin/financial-management/payment    # Payments
/admin/exams                           # Exam management
/admin/section-schedules               # Section schedules
```

---

## 11. State Management

### **Service-Based State**
- Services maintain state
- RxJS Observables for reactive updates
- No external state management library (Redux/NgRx)

### **Current User Service**
- Maintains authenticated user state
- Provides user information throughout app
- Handles user context

### **Language Service**
- Maintains current language preference
- Handles language switching
- Persists language choice

---

## 12. HTTP Communication

### **API Configuration**
- Base URL: `https://localhost:44329/api`
- Configured in `api.config.ts`
- Environment-specific configuration support

### **HTTP Interceptor**
- Automatically injects JWT tokens
- Handles authentication errors
- Manages token refresh
- Request/response transformation

### **Service Pattern**
- One service per domain entity
- Standardized HTTP methods (GET, POST, PUT, DELETE)
- Type-safe API calls
- Error handling

---

## 13. Form Handling

### **Reactive Forms**
- Angular Reactive Forms
- Form validation
- Custom validators
- Form state management

### **Rich Text Editor**
- Quill integration for rich content
- HTML content support
- Question and exam content

### **Date Pickers**
- Flatpickr for date selection
- Time selection support
- RTL/LTR calendar support

### **Select Dropdowns**
- ng-select for advanced dropdowns
- Search functionality
- Multi-select support
- Custom styling

---

## 14. Styling Approach

### **Bootstrap 5**
- Grid system
- Utility classes
- Component library
- Responsive breakpoints

### **SCSS/SASS**
- Variables for theming
- Mixins for reusability
- Nested selectors
- Modular stylesheets

### **Custom Theme**
- Primary color: `#f4b032` (gold/yellow)
- Consistent color palette
- Custom component styles
- RTL/LTR support

### **Component Styles**
- Component-scoped styles
- Global style overrides
- Responsive design
- Dark mode ready (structure in place)

---

## 15. Development Workflow

### **Scripts** (`package.json`)
- `npm start` - Development server
- `npm run build` - Production build
- `npm run watch` - Watch mode build
- `npm test` - Run tests
- `npm run mock:financial-dashboard` - Mock server for financial dashboard

### **Code Organization**
- Feature-based structure
- Shared components in shared module
- Core functionality in core module
- Lazy-loaded features

### **Type Safety**
- TypeScript strict mode
- Interface definitions for all models
- Type-safe service calls
- Compile-time error checking

---

## 16. Best Practices

### **Component Design**
- Single Responsibility Principle
- Reusable components
- Component composition
- OnPush change detection where applicable

### **Service Design**
- Singleton services for shared state
- Scoped services for feature-specific logic
- Observable-based communication
- Error handling

### **Routing**
- Lazy loading for all features
- Route guards for protection
- Route data for metadata
- Child routes for nested views

### **Performance**
- Lazy loading modules
- OnPush change detection
- TrackBy functions for lists
- Image optimization
- Bundle size optimization

---

## 17. File Naming Conventions

- **Components**: `feature-name.component.ts/html/scss`
- **Services**: `feature-name.service.ts`
- **Models**: `feature-name.models.ts`
- **Routes**: `feature-name.routes.ts`
- **Guards**: `feature-name.guard.ts`
- **Interceptors**: `feature-name.interceptor.ts`

---

## 18. Dependencies Summary

### **Production Dependencies**
- Angular core packages (v21)
- Bootstrap ecosystem
- Chart.js and ng2-charts
- Quill and ngx-quill
- ngx-translate
- SweetAlert2
- Flatpickr
- ng-select
- RxJS

### **Development Dependencies**
- Angular CLI
- TypeScript
- Vitest (testing)
- jsdom

---

## 19. Browser Support

- Modern browsers (Chrome, Firefox, Safari, Edge)
- Mobile browsers (iOS Safari, Chrome Mobile)
- RTL language support (Arabic)
- LTR language support (English)

---

## 20. Notes

- All routes use lazy loading for optimal performance
- Authentication state is managed via services
- Language preference is persisted
- API base URL is configurable
- The application follows Angular best practices
- Component styles are scoped to components
- Global styles are in `styles.scss`
- Translation files support multiple languages
- The application is fully responsive
- RTL/LTR support is built-in
