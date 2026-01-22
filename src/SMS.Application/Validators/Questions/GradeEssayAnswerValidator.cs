using FluentValidation;
using SMS.Application.DTOs.Questions;

namespace SMS.Application.Validators.Questions;

public class GradeEssayAnswerValidator : AbstractValidator<GradeEssayAnswerDto>
{
    public GradeEssayAnswerValidator()
    {
        RuleFor(x => x.StudentExamAnswerId)
            .GreaterThan(0)
            .WithMessage("Student exam answer ID is required");

        RuleFor(x => x.ObtainedMark)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Obtained mark cannot be negative");

        RuleFor(x => x.GradingNotes)
            .MaximumLength(1000)
            .WithMessage("Grading notes cannot exceed 1000 characters");
    }
}
