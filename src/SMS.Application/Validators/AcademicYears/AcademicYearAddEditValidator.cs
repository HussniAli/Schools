using FluentValidation;
using SMS.Application.DTOs.AcademicYears;

namespace SMS.Application.Validators.AcademicYears;

public class AcademicYearAddEditValidator : AbstractValidator<AcademicYearAddEditDto>
{
    public AcademicYearAddEditValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.StartDate)
            .LessThanOrEqualTo(x => x.EndDate)
            .WithMessage("Start date must be before or equal to End date.");

        RuleForEach(x => x.Semesters ?? new List<SemesterDto>()).ChildRules(sem =>
        {
            sem.RuleFor(s => s.Name).NotEmpty().MaximumLength(200);
            sem.RuleFor(s => s.StartDate).LessThanOrEqualTo(s => s.EndDate);
        });
    }
}
