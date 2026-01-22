using FluentValidation;
using SMS.Application.DTOs.Questions;

namespace SMS.Application.Validators.Questions;

public class AddExamQuestionsValidator : AbstractValidator<AddExamQuestionsDto>
{
    public AddExamQuestionsValidator()
    {
        RuleFor(x => x.ExamId)
            .GreaterThan(0)
            .WithMessage("Exam ID is required");

        RuleFor(x => x.Questions)
            .NotNull()
            .WithMessage("Questions list is required")
            .Must(questions => questions != null && questions.Count > 0)
            .WithMessage("At least one question must be added");

        RuleForEach(x => x.Questions)
            .ChildRules(question =>
            {
                question.RuleFor(q => q.QuestionId)
                    .GreaterThan(0)
                    .WithMessage("Question ID is required");

                question.RuleFor(q => q.QuestionMark)
                    .GreaterThan(0)
                    .WithMessage("Question mark must be greater than 0")
                    .LessThanOrEqualTo(100)
                    .WithMessage("Question mark cannot exceed 100");

                question.RuleFor(q => q.QuestionOrder)
                    .GreaterThan(0)
                    .WithMessage("Question order must be greater than 0");
            });
    }
}
