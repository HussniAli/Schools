namespace SMS.Application.DTOs.Schools;

/// <summary>
/// Complete school information DTO
/// </summary>
public class SchoolInfoDto
{
    public int Id { get; set; }
    
    // Basic Information
    public string SchoolNumber { get; set; } = string.Empty;
    public string SchoolName { get; set; } = string.Empty;
    public string? ShortName { get; set; }
    public string? CommercialRegisterNumber { get; set; }
    public string? NationalCompanyNumber { get; set; }
    public string? TaxNumber { get; set; }
    public string? CompanyNationality { get; set; }
    public string? EstablishmentDate { get; set; }
    public string? LogoUrl { get; set; }

    // Address Information
    public string? City { get; set; }
    public string? District { get; set; }
    public string? StreetName { get; set; }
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
}

/// <summary>
/// DTO for creating school information
/// </summary>
public class CreateSchoolInfoDto
{
    // Basic Information
    public string SchoolNumber { get; set; } = string.Empty;
    public string SchoolName { get; set; } = string.Empty;
    public string? ShortName { get; set; }
    public string? CommercialRegisterNumber { get; set; }
    public string? NationalCompanyNumber { get; set; }
    public string? TaxNumber { get; set; }
    public string? CompanyNationality { get; set; }
    public string? EstablishmentDate { get; set; }

    // Address Information
    public string? City { get; set; }
    public string? District { get; set; }
    public string? StreetName { get; set; }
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
}

/// <summary>
/// DTO for updating school information
/// </summary>
public class UpdateSchoolInfoDto
{
    // Basic Information
    public string? SchoolNumber { get; set; }
    public string? SchoolName { get; set; }
    public string? ShortName { get; set; }
    public string? CommercialRegisterNumber { get; set; }
    public string? NationalCompanyNumber { get; set; }
    public string? TaxNumber { get; set; }
    public string? CompanyNationality { get; set; }
    public string? EstablishmentDate { get; set; }

    // Address Information
    public string? City { get; set; }
    public string? District { get; set; }
    public string? StreetName { get; set; }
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
}

// Legacy DTOs for backward compatibility
public class SchoolDto
{
    public int Id { get; set; }
    public string NameEn { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;
    public string? DescriptionEn { get; set; }
    public string? DescriptionAr { get; set; }
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Logo { get; set; }
    public bool IsActive { get; set; }
}

public class CreateSchoolDto
{
    public string NameEn { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;
    public string? DescriptionEn { get; set; }
    public string? DescriptionAr { get; set; }
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
}

public class UpdateSchoolDto : CreateSchoolDto
{
    public int Id { get; set; }
    public bool IsActive { get; set; }
}


