using FluentValidation;
using SMS.Application.DTOs.Exams;

namespace SMS.Application.Validators.Exams;

public class ExamUpsertValidator : AbstractValidator<ExamUpsertDto>
{
    public ExamUpsertValidator()
    {
        RuleFor(x => x.CourseId)
            .GreaterThan(0)
            .WithMessage("Course is required");

        RuleFor(x => x.AcademicYearId)
            .GreaterThan(0)
            .WithMessage("Academic year is required");

        RuleFor(x => x.SemesterId)
            .GreaterThan(0)
            .WithMessage("Semester is required");

        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Title is required")
            .MaximumLength(200)
            .WithMessage("Title cannot exceed 200 characters");

        RuleFor(x => x.ExamType)
            .InclusiveBetween(0, 1)
            .WithMessage("Exam type must be 0 (Offline) or 1 (Online)");

        RuleFor(x => x.Description)
            .MaximumLength(1000)
            .WithMessage("Description cannot exceed 1000 characters");

        RuleFor(x => x.DurationMinutes)
            .GreaterThan(0)
            .WithMessage("Duration must be greater than 0")
            .LessThanOrEqualTo(480)
            .WithMessage("Duration cannot exceed 480 minutes (8 hours)");

        RuleFor(x => x.StartDate)
            .NotEmpty()
            .WithMessage("Start date is required");

        RuleFor(x => x.EndDate)
            .NotEmpty()
            .WithMessage("End date is required")
            .GreaterThan(x => x.StartDate)
            .WithMessage("End date must be after start date");

        RuleFor(x => x.SectionIds)
            .NotNull()
            .WithMessage("Sections are required")
            .Must(sections => sections != null && sections.Count > 0)
            .WithMessage("At least one section must be selected");
    }
}
