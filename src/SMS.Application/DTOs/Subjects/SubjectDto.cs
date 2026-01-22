using System.ComponentModel.DataAnnotations;
using SMS.Domain.Entities;

namespace SMS.Application.DTOs.Subjects;

/// <summary>
/// Subject DTO for list view
/// </summary>
public class SubjectListDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;              // الرقم
    public string NameAr { get; set; } = string.Empty;            // اسم المادة بالعربي
    public string NameEn { get; set; } = string.Empty;            // اسم المادة بالانجليزي
    /// <summary>
    /// Localized name based on Accept-Language header (NameEn if English, NameAr otherwise)
    /// </summary>
    public string Name { get; set; } = string.Empty;
    public string ShortName { get; set; } = string.Empty;         // الاختصار بالعربي
    public SubjectType SubjectType { get; set; }                  // نوع المادة
    public string SubjectTypeName { get; set; } = string.Empty;   // نوع المادة (عرض)
    public int SubSubjectsCount { get; set; }                     // عدد المواد الفرعية
    public bool IsActive { get; set; }
    public DateTime CreatedDate { get; set; }
}

/// <summary>
/// Subject DTO for details view
/// </summary>
public class SubjectDetailsDto : SubjectListDto
{
    public string? DescriptionEn { get; set; }
    public string? DescriptionAr { get; set; }
}

/// <summary>
/// Subject DTO for create/update
/// </summary>
public class CreateSubjectDto
{
    [Required(ErrorMessage = "Code is required")]
    [MaxLength(50, ErrorMessage = "Code cannot exceed 50 characters")]
    public string Code { get; set; } = string.Empty;               // الرقم

    [Required(ErrorMessage = "Arabic name is required")]
    [MaxLength(200, ErrorMessage = "Arabic name cannot exceed 200 characters")]
    public string NameAr { get; set; } = string.Empty;            // اسم المادة بالعربي

    [Required(ErrorMessage = "English name is required")]
    [MaxLength(200, ErrorMessage = "English name cannot exceed 200 characters")]
    public string NameEn { get; set; } = string.Empty;            // اسم المادة بالانجليزي

    [Required(ErrorMessage = "Short name is required")]
    [MaxLength(50, ErrorMessage = "Short name cannot exceed 50 characters")]
    public string ShortName { get; set; } = string.Empty;         // الاختصار بالعربي

    [Required(ErrorMessage = "Subject type is required")]
    public SubjectType SubjectType { get; set; }                  // علمية / أدبية

    [Range(0, int.MaxValue, ErrorMessage = "Sub subjects count must be 0 or greater")]
    public int SubSubjectsCount { get; set; }                      // عدد المواد الفرعية

    public bool IsActive { get; set; } = true;
    
    [MaxLength(500, ErrorMessage = "English description cannot exceed 500 characters")]
    public string? DescriptionEn { get; set; }
    
    [MaxLength(500, ErrorMessage = "Arabic description cannot exceed 500 characters")]
    public string? DescriptionAr { get; set; }
}

/// <summary>
/// Subject DTO for update
/// </summary>
public class UpdateSubjectDto : CreateSubjectDto
{
    [Required(ErrorMessage = "Id is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Id must be greater than 0")]
    public int Id { get; set; }
}

/// <summary>
/// Subject lookup DTO (for dropdowns)
/// </summary>
public class SubjectLookupDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    /// <summary>
    /// Localized name based on Accept-Language header (NameEn if English, NameAr otherwise)
    /// </summary>
    public string Name { get; set; } = string.Empty;
    public string ShortName { get; set; } = string.Empty;
}

// Keep old SubjectDto for backward compatibility (if needed)
public class SubjectDto : SubjectListDto
{
    public string? DescriptionEn { get; set; }
    public string? DescriptionAr { get; set; }
}


