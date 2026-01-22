using System.ComponentModel.DataAnnotations;
using SMS.Domain.Enums;

namespace SMS.Application.DTOs.Fees;

/// <summary>
/// Fee plan item DTO
/// </summary>
public class FeePlanItemDto
{
    public int Id { get; set; }
    public int FeeId { get; set; }
    public string FeeNameAr { get; set; } = string.Empty;
    public string FeeNameEn { get; set; } = string.Empty;
    public decimal Amount { get; set; }
}

/// <summary>
/// Fee plan installment DTO
/// </summary>
public class FeePlanInstallmentDto
{
    public int Id { get; set; }
    public int Number { get; set; }
    public DateTime DueDate { get; set; }
    public decimal Amount { get; set; }
    public FeePlanStatus Status { get; set; }
    public string StatusName { get; set; } = string.Empty;
}

/// <summary>
/// Fee plan list DTO
/// </summary>
public class FeePlanListDto
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string StudentNumber { get; set; } = string.Empty;
    public int AcademicYearId { get; set; }
    public string AcademicYearName { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal NetAmount { get; set; }
    public int InstallmentsCount { get; set; }
    public DateTime FirstDueDate { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// Fee plan details DTO
/// </summary>
public class FeePlanDetailsDto : FeePlanListDto
{
    public List<FeePlanItemDto> FeePlanItems { get; set; } = new();
    public List<FeePlanInstallmentDto> Installments { get; set; } = new();
}

/// <summary>
/// Create fee plan DTO
/// </summary>
public class CreateFeePlanDto
{
    [Required(ErrorMessage = "Student ID is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Student ID must be greater than 0")]
    public int StudentId { get; set; }

    [Required(ErrorMessage = "Academic Year ID is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Academic Year ID must be greater than 0")]
    public int AcademicYearId { get; set; }

    [Required(ErrorMessage = "Fee items are required")]
    [MinLength(1, ErrorMessage = "At least one fee item is required")]
    public List<CreateFeePlanItemDto> FeeItems { get; set; } = new();

    [Range(0, double.MaxValue, ErrorMessage = "Discount amount cannot be negative")]
    public decimal DiscountAmount { get; set; }

    [Required(ErrorMessage = "Number of installments is required")]
    [Range(1, 24, ErrorMessage = "Installments count must be between 1 and 24")]
    public int InstallmentsCount { get; set; }

    [Required(ErrorMessage = "First due date is required")]
    public DateTime FirstDueDate { get; set; }
}

/// <summary>
/// Create fee plan item DTO
/// </summary>
public class CreateFeePlanItemDto
{
    [Required(ErrorMessage = "Fee ID is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Fee ID must be greater than 0")]
    public int FeeId { get; set; }

    [Required(ErrorMessage = "Amount is required")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
    public decimal Amount { get; set; }
}

/// <summary>
/// Update fee plan DTO
/// </summary>
public class UpdateFeePlanDto : CreateFeePlanDto
{
    [Required(ErrorMessage = "ID is required")]
    [Range(1, int.MaxValue, ErrorMessage = "ID must be greater than 0")]
    public int Id { get; set; }
}
