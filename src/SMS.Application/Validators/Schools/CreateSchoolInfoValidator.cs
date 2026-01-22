using FluentValidation;
using SMS.Application.DTOs.Schools;

namespace SMS.Application.Validators.Schools;

public class CreateSchoolInfoValidator : AbstractValidator<CreateSchoolInfoDto>
{
    public CreateSchoolInfoValidator()
    {
        RuleFor(x => x.SchoolNumber)
            .NotEmpty().WithMessage("School number is required")
            .MaximumLength(50).WithMessage("School number must not exceed 50 characters");

        RuleFor(x => x.SchoolName)
            .NotEmpty().WithMessage("School name is required")
            .MaximumLength(200).WithMessage("School name must not exceed 200 characters");

        RuleFor(x => x.ShortName)
            .MaximumLength(50).WithMessage("Short name must not exceed 50 characters")
            .When(x => !string.IsNullOrEmpty(x.ShortName));

        RuleFor(x => x.Email)
            .EmailAddress().WithMessage("Invalid email format")
            .When(x => !string.IsNullOrEmpty(x.Email));

        RuleFor(x => x.ResponsibleEmail)
            .EmailAddress().WithMessage("Invalid responsible email format")
            .When(x => !string.IsNullOrEmpty(x.ResponsibleEmail));

        RuleFor(x => x.Phone)
            .Matches(@"^[0-9]+$").WithMessage("Phone number must contain only digits")
            .MinimumLength(8).WithMessage("Phone number must be at least 8 digits")
            .When(x => !string.IsNullOrEmpty(x.Phone));

        RuleFor(x => x.ResponsiblePhone)
            .Matches(@"^[0-9]+$").WithMessage("Responsible phone number must contain only digits")
            .MinimumLength(8).WithMessage("Responsible phone number must be at least 8 digits")
            .When(x => !string.IsNullOrEmpty(x.ResponsiblePhone));

        RuleFor(x => x.Website)
            .Matches(@"^(https?:\/\/)?([\da-z\.-]+)\.([a-z\.]{2,6})([\/\w \.-]*)*\/?$")
            .WithMessage("Invalid website URL format")
            .When(x => !string.IsNullOrEmpty(x.Website));


        RuleFor(x => x.City)
            .MaximumLength(100).WithMessage("City must not exceed 100 characters")
            .When(x => !string.IsNullOrEmpty(x.City));

        RuleFor(x => x.ResponsibleName)
            .MaximumLength(200).WithMessage("Responsible name must not exceed 200 characters")
            .When(x => !string.IsNullOrEmpty(x.ResponsibleName));
    }
}
