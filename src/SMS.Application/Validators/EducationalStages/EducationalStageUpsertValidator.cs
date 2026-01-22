using FluentValidation;
using SMS.Application.DTOs.EducationalStages;

namespace SMS.Application.Validators.EducationalStages;

public class EducationalStageUpsertValidator : AbstractValidator<EducationalStageUpsertDto>
{
    public EducationalStageUpsertValidator()
    {
        RuleFor(x => x.AcademicYearId)
            .GreaterThan(0).WithMessage("Academic year is required");

        RuleFor(x => x.NameAr)
            .NotEmpty().WithMessage("Arabic name is required")
            .MaximumLength(150).WithMessage("Arabic name cannot exceed 150 characters");

        RuleFor(x => x.NameEn)
            .MaximumLength(150).WithMessage("English name cannot exceed 150 characters")
            .When(x => !string.IsNullOrEmpty(x.NameEn));

        RuleFor(x => x.StageOrder)
            .GreaterThan(0).WithMessage("Stage order must be greater than 0");

        RuleFor(x => x.DayEnd)
            .GreaterThan(x => x.DayStart).WithMessage("Day end time must be after day start time");

        RuleFor(x => x.PeriodCount)
            .InclusiveBetween(1, 12).WithMessage("Period count must be between 1 and 12");

        RuleFor(x => x.PeriodDurationMinutes)
            .InclusiveBetween(10, 120).WithMessage("Period duration must be between 10 and 120 minutes");

        RuleFor(x => x.GradeNumbers)
            .NotEmpty().WithMessage("At least one grade must be selected")
            .Must(grades => grades.All(g => g >= 1 && g <= 12))
            .WithMessage("Grade numbers must be between 1 and 12")
            .Must(grades => grades.Count == grades.Distinct().Count())
            .WithMessage("Duplicate grade numbers are not allowed");

        RuleFor(x => x.WorkingDays)
            .NotEmpty().WithMessage("At least one working day must be selected")
            .Must(days => days.All(d => d >= 0 && d <= 4))
            .WithMessage("Day of week must be between 0 (Sunday) and 4 (Thursday)")
            .Must(days => days.Count == days.Distinct().Count())
            .WithMessage("Duplicate working days are not allowed");

        RuleFor(x => x.Breaks)
            .Must(breaks => breaks.Count <= 3).WithMessage("Maximum 3 breaks allowed")
            .Must(breaks => breaks.All(b => b.BreakNo >= 1 && b.BreakNo <= 3))
            .WithMessage("Break number must be between 1 and 3")
            .Must(breaks => breaks.Select(b => b.BreakNo).Distinct().Count() == breaks.Count)
            .WithMessage("Duplicate break numbers are not allowed");

        RuleForEach(x => x.Breaks)
            .SetValidator(new EducationalStageBreakValidator());

        RuleFor(x => x)
            .Must(ValidateBreaksWithinDayRange).WithMessage("All breaks must be within day start and end time")
            .Must(ValidateNoBreakOverlap).WithMessage("Breaks cannot overlap");
    }

    private bool ValidateBreaksWithinDayRange(EducationalStageUpsertDto dto)
    {
        if (!dto.Breaks.Any()) return true;

        return dto.Breaks.All(b => 
            b.StartTime >= dto.DayStart && 
            b.EndTime <= dto.DayEnd &&
            b.StartTime < b.EndTime);
    }

    private bool ValidateNoBreakOverlap(EducationalStageUpsertDto dto)
    {
        if (dto.Breaks.Count <= 1) return true;

        var sortedBreaks = dto.Breaks.OrderBy(b => b.StartTime).ToList();
        for (int i = 0; i < sortedBreaks.Count - 1; i++)
        {
            if (sortedBreaks[i].EndTime > sortedBreaks[i + 1].StartTime)
                return false;
        }
        return true;
    }
}

public class EducationalStageBreakValidator : AbstractValidator<EducationalStageBreakUpsertDto>
{
    public EducationalStageBreakValidator()
    {
        RuleFor(x => x.BreakNo)
            .InclusiveBetween(1, 3).WithMessage("Break number must be between 1 and 3");

        RuleFor(x => x.EndTime)
            .GreaterThan(x => x.StartTime).WithMessage("Break end time must be after start time");

        RuleFor(x => x.DurationMinutes)
            .GreaterThan(0).WithMessage("Duration must be greater than 0")
            .Must((dto, duration) => 
                duration == (int)(dto.EndTime - dto.StartTime).TotalMinutes)
            .WithMessage("Duration must match the time difference between start and end");
    }
}
