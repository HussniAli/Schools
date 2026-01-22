# Backend Structure Documentation

## Overview
The School Management System backend is built using **.NET 8** with a **Clean Architecture** approach, following the **Repository Pattern** and **Dependency Injection** principles. The solution is organized into four main projects following the **Onion Architecture** pattern.

---

## Solution Structure

```
src/
├── SMS.Api/              # Presentation Layer (API)
├── SMS.Application/       # Application Layer (Business Logic)
├── SMS.Domain/           # Domain Layer (Entities & Interfaces)
└── SMS.Infrastructure/  # Infrastructure Layer (Data Access & Services)
```

---

## 1. SMS.Api (Presentation Layer)

### Purpose
The API layer is the entry point of the application. It handles HTTP requests, authentication, authorization, and serves as the RESTful API interface.

### Key Components

#### Controllers (27 Controllers)
- `AcademicStructureController.cs` - Academic structure management
- `AcademicYearsController.cs` - Academic year operations
- `AdminUsersController.cs` - Admin user management
- `AttendanceController.cs` - Student attendance tracking
- `AuthController.cs` - Authentication & authorization
- `CoursesController.cs` - Course management
- `CurrentUserController.cs` - Current user information
- `EducationalStagesController.cs` - Educational stage operations
- `ExamQuestionsController.cs` - Exam question management
- `ExamsController.cs` - Exam operations
- `FeePlansController.cs` - Fee plan management
- `FeesController.cs` - Fee operations
- `FinancialDashboardController.cs` - Financial dashboard data
- `GradesController.cs` - Grade management
- `ParentsController.cs` - Parent operations
- `PaymentsController.cs` - Payment processing
- `QuestionsController.cs` - Question management
- `ScheduleController.cs` - Schedule operations
- `SchoolInfoController.cs` - School information
- `SectionsController.cs` - Section management
- `StudentExamsController.cs` - Student exam operations
- `StudentsController.cs` - Student management
- `SubjectsController.cs` - Subject operations
- `SystemSummaryController.cs` - System summary data
- `TeacherActionController.cs` - Teacher actions
- `TeachersController.cs` - Teacher management
- `UsersController.cs` - User operations

#### Middleware (3 Middleware Components)
- `CorrelationIdMiddleware.cs` - Request correlation tracking
- `ExceptionHandlingMiddleware.cs` - Global exception handling
- `SecurityHeadersMiddleware.cs` - Security headers management

#### Extensions (7 Extension Classes)
- `AuthenticationExtensions.cs` - JWT authentication configuration
- `CorsExtensions.cs` - CORS policy configuration
- `DatabaseExtensions.cs` - Database initialization
- `MiddlewareExtensions.cs` - Middleware pipeline configuration
- `SecurityExtensions.cs` - Security features (CSRF, Rate Limiting)
- `ServiceExtensions.cs` - Service registration
- `SwaggerExtensions.cs` - Swagger/OpenAPI configuration

#### Converters (2 JSON Converters)
- `DateTimeJsonConverter.cs` - DateTime serialization
- `TimeOnlyJsonConverter.cs` - TimeOnly serialization

#### Configuration Files
- `Program.cs` - Application entry point and configuration
- `appsettings.json` - Application settings
- `appsettings.Development.json` - Development-specific settings

### Features
- **JWT Authentication** - Token-based authentication
- **API Versioning** - Version 1.0 with versioning support
- **Swagger/OpenAPI** - API documentation
- **CORS** - Cross-origin resource sharing
- **Rate Limiting** - Request throttling
- **CSRF Protection** - Cross-site request forgery protection
- **Health Checks** - Application health monitoring
- **Serilog Logging** - Structured logging with file and console output
- **AutoMapper** - Object-to-object mapping
- **Memory Caching** - In-memory caching support

---

## 2. SMS.Application (Application Layer)

### Purpose
Contains business logic, DTOs (Data Transfer Objects), interfaces, and validation rules. This layer is independent of the infrastructure and defines the contracts for business operations.

### Key Components

#### DTOs (45 DTO Files)
Organized by feature modules:
- **AcademicStructure/** - Academic structure DTOs
- **AcademicSubjects/** - Academic subject DTOs
- **AcademicYears/** - Academic year DTOs
- **AdminUsers/** - Admin user DTOs
- **Attendance/** - Attendance DTOs
- **Auth/** - Authentication DTOs (Login, Register, Token Refresh)
- **Classes/** - Class DTOs
- **Courses/** - Course DTOs
- **EducationalStages/** - Educational stage DTOs
- **Exams/** - Exam DTOs
- **Fees/** - Fee, FeePlan, and Payment DTOs
- **FinancialDashboard/** - Financial dashboard DTOs
- **Grades/** - Grade DTOs
- **Homework/** - Homework DTOs
- **Lessons/** - Lesson DTOs
- **Parents/** - Parent DTOs
- **Questions/** - Question DTOs
- **Schedule/** - Schedule DTOs
- **Schools/** - School DTOs
- **Sections/** - Section DTOs
- **Students/** - Student DTOs
- **Subjects/** - Subject DTOs
- **SystemSummary/** - System summary DTOs
- **Teachers/** - Teacher DTOs
- **Units/** - Unit DTOs
- **Users/** - User DTOs

#### Interfaces (32 Interface Files)
Service contracts for all business operations:
- `IAuthService` - Authentication operations
- `IGradeService` - Grade management
- `ISchoolInfoService` - School information
- `IAcademicYearService` - Academic year operations
- `IEducationalStageService` - Educational stage operations
- `IAcademicStructureService` - Academic structure operations
- `ISectionService` - Section management
- `ISubjectService` - Subject operations
- `ICourseService` - Course management
- `IUnitService` - Unit operations
- `ILessonService` - Lesson management
- `IStudentService` - Student operations
- `IParentService` - Parent management
- `ITeacherService` - Teacher operations
- `IScheduleService` - Schedule management
- `IAttendanceService` - Attendance tracking
- `IFeeService` - Fee operations
- `IFeePlanService` - Fee plan management
- `IPaymentService` - Payment processing
- `IFinancialDashboardService` - Financial dashboard
- `IAdminUserService` - Admin user management
- `IUsersService` - User operations
- `ISystemSummaryService` - System summary
- `IExamService` - Exam operations
- `IQuestionService` - Question management
- `IExamQuestionService` - Exam question operations
- `IStudentExamService` - Student exam operations
- `ICurrentUserService` - Current user context
- `ILanguageService` - Language preferences
- `ITokenBlacklistService` - Token blacklisting

#### Validators (13 Validator Files)
FluentValidation validators organized by feature:
- **AcademicYears/** - Academic year validation
- **Auth/** - Authentication validation
- **EducationalStages/** - Educational stage validation
- **Exams/** - Exam validation
- **Grades/** - Grade validation
- **Questions/** - Question validation
- **Schools/** - School validation

#### Common Classes
- `ApiResponse.cs` - Standardized API response wrapper
- `NameNormalizer.cs` - Name normalization utility
- `PagedResult.cs` - Pagination result wrapper
- `PaginationParams.cs` - Pagination parameters

#### Mapping
- `MappingProfile.cs` - AutoMapper profile configuration

---

## 3. SMS.Domain (Domain Layer)

### Purpose
Contains domain entities, enums, and core interfaces. This is the innermost layer with no dependencies on other projects.

### Key Components

#### Entities (44 Entity Classes)
Core domain models:
- `ApplicationUser` - User entity (extends IdentityUser)
- `AcademicYear` - Academic year entity
- `Semester` - Semester entity
- `EducationalStage` - Educational stage entity
- `EducationalStageGrade` - Educational stage-grade relationship
- `EducationalStageWorkingDay` - Working day configuration
- `EducationalStageBreak` - Break time configuration
- `EducationalStageTimetable` - Timetable configuration
- `School` - School information
- `Grade` - Grade entity
- `Section` - Section entity
- `Subject` - Subject entity
- `Course` - Course entity
- `Unit` - Unit entity
- `Lesson` - Lesson entity
- `Teacher` - Teacher entity
- `TeacherAssignment` - Teacher assignment to courses
- `Student` - Student entity
- `StudentEmergencyContact` - Emergency contact information
- `StudentSection` - Student-section relationship
- `Parent` - Parent entity
- `ParentStudent` - Parent-student relationship
- `Enrollment` - Enrollment entity
- `AttendanceHeader` - Attendance header
- `AttendanceDetail` - Attendance detail
- `Homework` - Homework entity
- `HomeworkSubmission` - Homework submission
- `Exam` - Exam entity
- `ExamSection` - Exam section
- `ExamQuestion` - Exam question relationship
- `ExamResult` - Exam result
- `Question` - Question entity
- `QuestionOption` - Question option
- `StudentExamAttempt` - Student exam attempt
- `StudentExamAnswer` - Student exam answer
- `Fee` - Fee entity
- `FeePlan` - Fee plan entity
- `FeePlanItem` - Fee plan item
- `FeePlanInstallment` - Fee plan installment
- `Payment` - Payment entity
- `Schedule` - Schedule entity
- `Notification` - Notification entity
- `Lookup` - Lookup table entity
- `RefreshToken` - Refresh token entity

#### Enums (4 Enum Types)
- `AttendanceStatus` - Attendance status values
- `FeePlanStatus` - Fee plan status values
- `HomeworkStatus` - Homework status values
- `UserRole` - User role enumeration

#### Interfaces (2 Core Interfaces)
- `IRepository<T>` - Generic repository interface
- `IUnitOfWork` - Unit of work pattern interface

#### Common
- `BaseEntity.cs` - Base entity with common properties (Id, CreatedAt, UpdatedAt)

---

## 4. SMS.Infrastructure (Infrastructure Layer)

### Purpose
Handles data access, external services, and infrastructure concerns. Implements the interfaces defined in the Application layer.

### Key Components

#### Data Access

**ApplicationDbContext.cs**
- Main database context extending `IdentityDbContext<ApplicationUser>`
- Contains all `DbSet<T>` properties for entities
- Implements audit trail and soft delete functionality

**Configurations (31 Configuration Files)**
Entity Framework Core configurations for all entities:
- `AcademicYearConfiguration.cs`
- `ApplicationUserConfiguration.cs`
- `AttendanceHeaderConfiguration.cs`
- `CourseConfiguration.cs`
- `EducationalStageConfiguration.cs`
- `EducationalStageBreakConfiguration.cs`
- `EducationalStageGradeConfiguration.cs`
- `EducationalStageTimetableConfiguration.cs`
- `EducationalStageWorkingDayConfiguration.cs`
- `ExamConfiguration.cs`
- `ExamQuestionConfiguration.cs`
- `ExamSectionConfiguration.cs`
- `FeeConfiguration.cs`
- `FeePlanConfiguration.cs`
- `FeePlanInstallmentConfiguration.cs`
- `FeePlanItemConfiguration.cs`
- `GradeConfiguration.cs`
- `LookupConfiguration.cs`
- `ParentConfiguration.cs`
- `ParentStudentConfiguration.cs`
- `PaymentConfiguration.cs`
- `QuestionConfiguration.cs`
- `QuestionOptionConfiguration.cs`
- `SchoolConfiguration.cs`
- `SectionConfiguration.cs`
- `SemesterConfiguration.cs`
- `StudentConfiguration.cs`
- `StudentEmergencyContactConfiguration.cs`
- `StudentExamAnswerConfiguration.cs`
- `StudentExamAttemptConfiguration.cs`
- `StudentSectionConfiguration.cs`

**Migrations (31 Migration Files)**
Entity Framework Core database migrations

**DbInitializer.cs**
Database initialization and seeding logic

#### Repositories (2 Repository Classes)
- `Repository.cs` - Generic repository implementation
- `UnitOfWork.cs` - Unit of work pattern implementation

#### Services (30 Service Implementations)
Business service implementations:
- `AcademicStructureService.cs` - Academic structure operations
- `AcademicYearService.cs` - Academic year management
- `AdminUserService.cs` - Admin user operations
- `AttendanceService.cs` - Attendance tracking
- `AuthService.cs` - Authentication & authorization
- `CourseService.cs` - Course management
- `CurrentUserService.cs` - Current user context
- `EducationalStageService.cs` - Educational stage operations
- `ExamQuestionService.cs` - Exam question management
- `ExamService.cs` - Exam operations
- `FeePlanService.cs` - Fee plan management
- `FeeService.cs` - Fee operations
- `FinancialDashboardService.cs` - Financial dashboard
- `GradeService.cs` - Grade management
- `LanguageService.cs` - Language preferences
- `LessonService.cs` - Lesson management
- `ParentService.cs` - Parent operations
- `PaymentService.cs` - Payment processing
- `QuestionService.cs` - Question management
- `ScheduleService.cs` - Schedule operations
- `SchoolInfoService.cs` - School information
- `SectionService.cs` - Section management
- `StudentExamService.cs` - Student exam operations
- `StudentService.cs` - Student management
- `SubjectService.cs` - Subject operations
- `SystemSummaryService.cs` - System summary
- `TeacherService.cs` - Teacher management
- `TokenBlacklistService.cs` - Token blacklisting
- `UnitService.cs` - Unit operations
- `UsersService.cs` - User management

---

## Architecture Patterns

### 1. Clean Architecture / Onion Architecture
- **SMS.Domain** - Innermost layer (no dependencies)
- **SMS.Application** - Business logic layer (depends on Domain)
- **SMS.Infrastructure** - Infrastructure layer (depends on Domain and Application)
- **SMS.Api** - Presentation layer (depends on all layers)

### 2. Repository Pattern
- Generic `IRepository<T>` interface in Domain layer
- Implementation in Infrastructure layer
- Provides abstraction over data access

### 3. Unit of Work Pattern
- `IUnitOfWork` interface manages transactions
- Ensures data consistency across multiple operations

### 4. Dependency Injection
- All services registered in `ServiceExtensions.cs`
- Uses .NET built-in DI container
- Lifetime management (Scoped, Singleton, Transient)

### 5. DTO Pattern
- Data Transfer Objects separate API contracts from domain entities
- Prevents over-posting and provides API versioning flexibility

### 6. AutoMapper
- Maps between entities and DTOs
- Reduces boilerplate mapping code

---

## Technology Stack

- **.NET 8** - Framework
- **ASP.NET Core** - Web framework
- **Entity Framework Core** - ORM
- **Identity Framework** - Authentication & authorization
- **JWT** - Token-based authentication
- **AutoMapper** - Object mapping
- **FluentValidation** - Input validation
- **Serilog** - Logging
- **Swagger/OpenAPI** - API documentation
- **SQL Server** - Database (assumed)

---

## Security Features

1. **JWT Authentication** - Secure token-based authentication
2. **Refresh Tokens** - Token refresh mechanism
3. **Token Blacklisting** - Logout and token invalidation
4. **CSRF Protection** - Cross-site request forgery protection
5. **Rate Limiting** - Request throttling
6. **Security Headers** - HTTP security headers
7. **CORS Configuration** - Controlled cross-origin access
8. **Password Hashing** - Secure password storage via Identity

---

## API Features

1. **API Versioning** - Version 1.0 with versioning support
2. **Pagination** - Standardized pagination for list endpoints
3. **Error Handling** - Global exception handling middleware
4. **Request Correlation** - Correlation ID tracking
5. **Health Checks** - Application health monitoring
6. **Caching** - Memory caching support
7. **Logging** - Structured logging with Serilog

---

## Database

- **Entity Framework Core** - ORM
- **Code-First Migrations** - Database schema management
- **Configuration Classes** - Fluent API configurations
- **Audit Trail** - Created/Updated tracking
- **Soft Delete** - Logical deletion support

---

## Development Workflow

1. **Domain Layer** - Define entities and interfaces
2. **Application Layer** - Define DTOs, interfaces, and validation
3. **Infrastructure Layer** - Implement repositories and services
4. **API Layer** - Create controllers and configure middleware

---

## Key Design Principles

1. **Separation of Concerns** - Each layer has a specific responsibility
2. **Dependency Inversion** - High-level modules don't depend on low-level modules
3. **Single Responsibility** - Each class has one reason to change
4. **DRY (Don't Repeat Yourself)** - Code reusability
5. **SOLID Principles** - Object-oriented design principles

---

## File Organization

- **Controllers** - Organized by feature (one controller per resource)
- **Services** - One service per business domain
- **DTOs** - Organized in folders by feature
- **Entities** - Flat structure in Entities folder
- **Configurations** - One configuration per entity
- **Validators** - Organized by feature in folders

---

## Notes

- All services are registered as **Scoped** (per request) except security services which are **Singleton**
- The application uses **async/await** pattern throughout
- **AutoMapper** is configured in `MappingProfile.cs`
- **Serilog** is configured for file and console logging
- Database initialization happens automatically on startup
- All API responses follow a standardized format via `ApiResponse<T>`
