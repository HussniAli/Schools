using FluentValidation;
using SMS.Application.DTOs.Questions;

namespace SMS.Application.Validators.Questions;

public class UpdateExamQuestionValidator : AbstractValidator<UpdateExamQuestionDto>
{
    public UpdateExamQuestionValidator()
    {
        RuleFor(x => x.QuestionMark)
            .GreaterThan(0)
            .WithMessage("Question mark must be greater than 0")
            .LessThanOrEqualTo(100)
            .WithMessage("Question mark cannot exceed 100");

        RuleFor(x => x.QuestionOrder)
            .GreaterThan(0)
            .WithMessage("Question order must be greater than 0");
    }
}
