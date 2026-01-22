using SMS.Domain.Common;

namespace SMS.Domain.Entities;

/// <summary>
/// School entity (supports multi-school if needed)
/// </summary>
public class School : BaseEntity
{
    // Basic Information
    public string SchoolNumber { get; set; } = string.Empty;
    public string SchoolName { get; set; } = string.Empty;
    public string? ShortName { get; set; }
    public string? CommercialRegisterNumber { get; set; }
    public string? NationalCompanyNumber { get; set; }
    public string? TaxNumber { get; set; }
    public string? CompanyNationality { get; set; }
    public string? DateFormat { get; set; }
    public string? MonthFormat { get; set; }
    public string? SystemLanguage { get; set; }
    public DateTime? EstablishmentDate { get; set; }
    public string? Logo { get; set; }
    public string? LogoUrl { get; set; }

    // Address Information
    public string? Country { get; set; }
    public string? Region { get; set; }
    public string? City { get; set; }
    public string? District { get; set; }
    public string? StreetName { get; set; }
    public string? BuildingNumber { get; set; }
    public string? PostalCode { get; set; }
    public string? PoBox { get; set; }
    public string? Phone { get; set; }
    public string? Fax { get; set; }
    public string? Website { get; set; }
    public string? Email { get; set; }

    // Responsible Person Information
    public string? ResponsibleName { get; set; }
    public string? ResponsiblePhone { get; set; }
    public string? ResponsibleEmail { get; set; }
    public string? BranchNumber { get; set; }

    // Current Academic Period
    public int? CurrentAcademicYearId { get; set; }
    public int? CurrentSemesterId { get; set; }

    // Legacy fields for backward compatibility
    public string NameEn { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;
    public string? DescriptionEn { get; set; }
    public string? DescriptionAr { get; set; }
    public string? Address { get; set; }
    public bool IsActive { get; set; } = true;
    
    // Navigation
    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();
}


