using System.ComponentModel.DataAnnotations;

namespace SMS.Application.DTOs.Fees;

/// <summary>
/// Payment DTO
/// </summary>
public class PaymentDto
{
    public int Id { get; set; }
    public int FeePlanInstallmentId { get; set; }
    public int InstallmentNumber { get; set; }
    public DateTime InstallmentDueDate { get; set; }
    public decimal InstallmentAmount { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; }
    public string? PaymentMethod { get; set; }
    public string? ReferenceNumber { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
}

/// <summary>
/// Payment list DTO
/// </summary>
public class PaymentListDto
{
    public int Id { get; set; }
    public int FeePlanInstallmentId { get; set; }
    public int InstallmentNumber { get; set; }
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string StudentNumber { get; set; } = string.Empty;
    public int AcademicYearId { get; set; }
    public string AcademicYearName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; }
    public string? PaymentMethod { get; set; }
    public string? ReferenceNumber { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// Create payment DTO
/// </summary>
public class CreatePaymentDto
{
    [Required(ErrorMessage = "Fee Plan Installment ID is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Fee Plan Installment ID must be greater than 0")]
    public int FeePlanInstallmentId { get; set; }

    [Required(ErrorMessage = "Amount is required")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
    public decimal Amount { get; set; }

    [Required(ErrorMessage = "Payment date is required")]
    public DateTime PaymentDate { get; set; }

    public string? PaymentMethod { get; set; }
    public string? ReferenceNumber { get; set; }
    public string? Notes { get; set; }
}

/// <summary>
/// Payment details DTO with installment information
/// </summary>
public class PaymentDetailsDto : PaymentDto
{
    public int FeePlanId { get; set; }
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string StudentNumber { get; set; } = string.Empty;
    public int AcademicYearId { get; set; }
    public string AcademicYearName { get; set; } = string.Empty;
}
