using System.Linq.Expressions;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SMS.Domain.Common;
using SMS.Domain.Entities;

namespace SMS.Infrastructure.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    private readonly string? _currentUserId;

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, string? currentUserId) 
        : base(options)
    {
        _currentUserId = currentUserId;
    }

    // DbSets
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<School> Schools => Set<School>();
    public DbSet<Grade> Grades => Set<Grade>();
    public DbSet<Section> Sections => Set<Section>();
    public DbSet<Subject> Subjects => Set<Subject>();
    public DbSet<Teacher> Teachers => Set<Teacher>();
    public DbSet<TeacherAssignment> TeacherAssignments => Set<TeacherAssignment>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Parent> Parents => Set<Parent>();
    public DbSet<ParentStudent> ParentStudents => Set<ParentStudent>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();
    public DbSet<AttendanceHeader> AttendanceHeaders => Set<AttendanceHeader>();
    public DbSet<AttendanceDetail> AttendanceDetails => Set<AttendanceDetail>();
    public DbSet<Homework> Homeworks => Set<Homework>();
    public DbSet<HomeworkSubmission> HomeworkSubmissions => Set<HomeworkSubmission>();
    public DbSet<Exam> Exams => Set<Exam>();
    public DbSet<ExamSection> ExamSections => Set<ExamSection>();
    public DbSet<ExamLesson> ExamLessons => Set<ExamLesson>();
    public DbSet<ExamResult> ExamResults => Set<ExamResult>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<AcademicYear> AcademicYears => Set<AcademicYear>();
    public DbSet<Semester> Semesters => Set<Semester>();
    public DbSet<EducationalStage> EducationalStages => Set<EducationalStage>();
    public DbSet<EducationalStageGrade> EducationalStageGrades => Set<EducationalStageGrade>();
    public DbSet<EducationalStageWorkingDay> EducationalStageWorkingDays => Set<EducationalStageWorkingDay>();
    public DbSet<EducationalStageBreak> EducationalStageBreaks => Set<EducationalStageBreak>();
    public DbSet<EducationalStageTimetable> EducationalStageTimetables => Set<EducationalStageTimetable>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Unit> Units => Set<Unit>();
    public DbSet<Lesson> Lessons => Set<Lesson>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<QuestionOption> QuestionOptions => Set<QuestionOption>();
    public DbSet<ExamQuestion> ExamQuestions => Set<ExamQuestion>();
    public DbSet<StudentExamAttempt> StudentExamAttempts => Set<StudentExamAttempt>();
    public DbSet<StudentExamAnswer> StudentExamAnswers => Set<StudentExamAnswer>();
    public DbSet<Schedule> Schedules => Set<Schedule>();
    public DbSet<Lookup> Lookups => Set<Lookup>();
    public DbSet<StudentEmergencyContact> StudentEmergencyContacts => Set<StudentEmergencyContact>();
    public DbSet<StudentSection> StudentSections => Set<StudentSection>();
    public DbSet<Fee> Fees => Set<Fee>();
    public DbSet<FeePlan> FeePlans => Set<FeePlan>();
    public DbSet<FeePlanItem> FeePlanItems => Set<FeePlanItem>();
    public DbSet<FeePlanInstallment> FeePlanInstallments => Set<FeePlanInstallment>();
    public DbSet<Payment> Payments => Set<Payment>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Apply configurations
        builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        // Global query filter for soft delete
        foreach (var entityType in builder.Model.GetEntityTypes())
        {
            if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
            {
                var parameter = Expression.Parameter(entityType.ClrType, "e");
                var property = Expression.Property(parameter, nameof(BaseEntity.IsDeleted));
                var filterExpression = Expression.Lambda(
                    Expression.Equal(property, Expression.Constant(false)),
                    parameter
                );
                entityType.SetQueryFilter(filterExpression);
            }
        }
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        UpdateAuditFields();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void UpdateAuditFields()
    {
        var entries = ChangeTracker.Entries<BaseEntity>();

        foreach (var entry in entries)
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = DateTime.UtcNow;
                entry.Entity.CreatedBy = _currentUserId;
                entry.Entity.IsDeleted = false;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.ModifiedAt = DateTime.UtcNow;
                entry.Entity.ModifiedBy = _currentUserId;
            }
        }
    }
}

