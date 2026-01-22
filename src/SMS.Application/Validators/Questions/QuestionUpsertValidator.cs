using FluentValidation;
using SMS.Application.DTOs.Questions;

namespace SMS.Application.Validators.Questions;

public class QuestionUpsertValidator : AbstractValidator<QuestionUpsertDto>
{
    public QuestionUpsertValidator()
    {
        RuleFor(x => x.LessonId)
            .GreaterThan(0)
            .WithMessage("Lesson is required");

        RuleFor(x => x.QuestionText)
            .NotEmpty()
            .WithMessage("Question text is required")
            .MaximumLength(2000000) // 2MB to accommodate HTML content with base64 images
            .WithMessage("Question text cannot exceed 2MB (approximately 2,000,000 characters)");

        RuleFor(x => x.QuestionType)
            .IsInEnum()
            .WithMessage("Invalid question type");

        RuleFor(x => x.DefaultMark)
            .GreaterThan(0)
            .WithMessage("Default mark must be greater than 0")
            .LessThanOrEqualTo(100)
            .WithMessage("Default mark cannot exceed 100");

        RuleFor(x => x.DifficultyLevel)
            .IsInEnum()
            .WithMessage("Invalid difficulty level");

        RuleFor(x => x.Options)
            .Must((dto, options) => 
            {
                if (dto.QuestionType == QuestionTypeDto.MCQ || dto.QuestionType == QuestionTypeDto.TrueFalse)
                {
                    if (options == null || !options.Any())
                        return false;
                    
                    if (dto.QuestionType == QuestionTypeDto.TrueFalse && options.Count != 2)
                        return false;
                    
                    return options.Any(o => o.IsCorrect);
                }
                return true;
            })
            .WithMessage("MCQ and True/False questions must have at least one correct option");

        RuleForEach(x => x.Options)
            .ChildRules(option =>
            {
                option.RuleFor(o => o.OptionText)
                    .NotEmpty()
                    .WithMessage("Option text is required")
                    .MaximumLength(500)
                    .WithMessage("Option text cannot exceed 500 characters");
            });
    }
}
