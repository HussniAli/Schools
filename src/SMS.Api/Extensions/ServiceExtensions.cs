using Microsoft.AspNetCore.Mvc;
using SMS.Application.Interfaces;
using SMS.Domain.Interfaces;
using SMS.Infrastructure.Repositories;
using SMS.Infrastructure.Services;

namespace SMS.Api.Extensions;

/// <summary>
/// Extension methods for registering application services
/// </summary>
public static class ServiceExtensions
{
    /// <summary>
    /// Adds API versioning configuration
    /// </summary>
    public static IServiceCollection AddApiVersioningConfiguration(this IServiceCollection services)
    {
        services.AddApiVersioning(options =>
        {
            options.DefaultApiVersion = new ApiVersion(1, 0);
            options.AssumeDefaultVersionWhenUnspecified = true;
            options.ReportApiVersions = true;
        });

        services.AddVersionedApiExplorer(options =>
        {
            options.GroupNameFormat = "'v'V";
            options.SubstituteApiVersionInUrl = true;
        });

        return services;
    }

    /// <summary>
    /// Registers all application services
    /// </summary>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // HTTP Context Accessor (required for current user service)
        services.AddHttpContextAccessor();
        
        // Repository pattern
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Security services (singleton for performance)
        services.AddSingleton<ITokenBlacklistService, TokenBlacklistService>();
        
        // Current user service
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        
        // Language service
        services.AddScoped<ILanguageService, LanguageService>();

        // Business services
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IGradeService, GradeService>();
        services.AddScoped<ISchoolInfoService, SchoolInfoService>();
        services.AddScoped<IAcademicYearService, AcademicYearService>();
        services.AddScoped<IEducationalStageService, EducationalStageService>();
        services.AddScoped<IAcademicStructureService, AcademicStructureService>();
        services.AddScoped<ISectionService, SectionService>();
        services.AddScoped<ISubjectService, SubjectService>();
        services.AddScoped<ICourseService, CourseService>();
        services.AddScoped<IUnitService, UnitService>();
        services.AddScoped<ILessonService, LessonService>();
        services.AddScoped<IStudentService, StudentService>();
        services.AddScoped<IParentService, ParentService>();
        services.AddScoped<ITeacherService, TeacherService>();
        services.AddScoped<IScheduleService, ScheduleService>();
        services.AddScoped<IAttendanceService, AttendanceService>();
        services.AddScoped<IFeeService, FeeService>();
        services.AddScoped<IFeePlanService, FeePlanService>();
        services.AddScoped<IPaymentService, PaymentService>();
        services.AddScoped<IFinancialDashboardService, FinancialDashboardService>();
        services.AddScoped<IAdminUserService, AdminUserService>();
        services.AddScoped<IUsersService, UsersService>();
        services.AddScoped<ISystemSummaryService, SystemSummaryService>();
        services.AddScoped<IExamService, ExamService>();
        services.AddScoped<IQuestionService, QuestionService>();
        services.AddScoped<IExamQuestionService, ExamQuestionService>();
        services.AddScoped<IStudentExamService, StudentExamService>();

        return services;
    }

    /// <summary>
    /// Adds caching services
    /// </summary>
    public static IServiceCollection AddCachingServices(this IServiceCollection services)
    {
        services.AddMemoryCache();
        return services;
    }

    /// <summary>
    /// Adds health checks
    /// </summary>
    public static IServiceCollection AddHealthChecksConfiguration(this IServiceCollection services)
    {
        services.AddHealthChecks();
        return services;
    }
}
