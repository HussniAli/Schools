using FluentValidation;
using SMS.Application.DTOs.Grades;

namespace SMS.Application.Validators.Grades;

public class CreateGradeValidator : AbstractValidator<CreateGradeDto>
{
    public CreateGradeValidator()
    {
        RuleFor(x => x.NameEn)
            .NotEmpty().WithMessage("English name is required")
            .MaximumLength(100).WithMessage("English name cannot exceed 100 characters");

        RuleFor(x => x.NameAr)
            .NotEmpty().WithMessage("Arabic name is required")
            .MaximumLength(100).WithMessage("Arabic name cannot exceed 100 characters");

        RuleFor(x => x.Level)
            .GreaterThan(0).WithMessage("Level must be greater than 0");

        RuleFor(x => x.SchoolId)
            .GreaterThan(0).WithMessage("School ID is required");
    }
}


