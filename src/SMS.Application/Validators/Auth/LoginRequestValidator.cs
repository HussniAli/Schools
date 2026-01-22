using FluentValidation;
using SMS.Application.DTOs.Auth;
using System.Text.RegularExpressions;

namespace SMS.Application.Validators.Auth;

public class LoginRequestValidator : AbstractValidator<LoginRequestDto>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.EmailOrUsername)
            .NotEmpty().WithMessage("Email or username is required")
            .Must(BeValidEmailOrUsername).WithMessage("Please enter a valid email or username");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required")
            .MinimumLength(6).WithMessage("Password must be at least 6 characters");
    }

    private bool BeValidEmailOrUsername(string emailOrUsername)
    {
        if (string.IsNullOrWhiteSpace(emailOrUsername))
            return false;

        // Check if it's a valid email format
        var emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase);
        if (emailRegex.IsMatch(emailOrUsername))
            return true;

        // Check if it's a valid username (alphanumeric, underscore, dot, hyphen, 3-50 chars)
        var usernameRegex = new Regex(@"^[a-zA-Z0-9._-]{3,50}$");
        return usernameRegex.IsMatch(emailOrUsername);
    }
}


