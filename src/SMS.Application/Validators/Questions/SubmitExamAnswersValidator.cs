using FluentValidation;
using SMS.Application.DTOs.Questions;

namespace SMS.Application.Validators.Questions;

public class SubmitExamAnswersValidator : AbstractValidator<SubmitExamAnswersDto>
{
    public SubmitExamAnswersValidator()
    {
        RuleFor(x => x.StudentExamAttemptId)
            .GreaterThan(0)
            .WithMessage("Student exam attempt ID is required");

        RuleFor(x => x.Answers)
            .NotNull()
            .WithMessage("Answers list is required");

        RuleForEach(x => x.Answers)
            .ChildRules(answer =>
            {
                answer.RuleFor(a => a.ExamQuestionId)
                    .GreaterThan(0)
                    .WithMessage("Exam question ID is required");
            });
    }
}
