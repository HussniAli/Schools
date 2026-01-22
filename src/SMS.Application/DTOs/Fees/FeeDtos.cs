using System.ComponentModel.DataAnnotations;
using SMS.Domain.Entities;

namespace SMS.Application.DTOs.Fees;

/// <summary>
/// Fee DTO for list view
/// </summary>
public class FeeListDto
{
    public int Id { get; set; }
    public string NameAr { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public FeeType FeeType { get; set; }
    public string FeeTypeName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedDate { get; set; }
}

/// <summary>
/// Fee DTO for details view
/// </summary>
public class FeeDetailsDto : FeeListDto
{
}

/// <summary>
/// Fee DTO for create/update
/// </summary>
public class CreateFeeDto
{
    [Required(ErrorMessage = "Arabic name is required")]
    [MaxLength(200, ErrorMessage = "Arabic name cannot exceed 200 characters")]
    public string NameAr { get; set; } = string.Empty;

    [Required(ErrorMessage = "English name is required")]
    [MaxLength(200, ErrorMessage = "English name cannot exceed 200 characters")]
    public string NameEn { get; set; } = string.Empty;

    [Required(ErrorMessage = "Amount is required")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
    public decimal Amount { get; set; }

    [Required(ErrorMessage = "Fee type is required")]
    public FeeType FeeType { get; set; }

    public bool IsActive { get; set; } = true;
}

/// <summary>
/// Fee DTO for update
/// </summary>
public class UpdateFeeDto : CreateFeeDto
{
    [Required(ErrorMessage = "Id is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Id must be greater than 0")]
    public int Id { get; set; }
}

/// <summary>
/// Fee lookup DTO (for dropdowns)
/// </summary>
public class FeeLookupDto
{
    public int Id { get; set; }
    public string NameAr { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    /// <summary>
    /// Localized name based on Accept-Language header (NameEn if English, NameAr otherwise)
    /// </summary>
    public string Name { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public FeeType FeeType { get; set; }
}
