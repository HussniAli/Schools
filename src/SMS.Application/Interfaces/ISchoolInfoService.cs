using SMS.Application.DTOs.Schools;

namespace SMS.Application.Interfaces;

/// <summary>
/// Service interface for school information management (Single School System)
/// </summary>
public interface ISchoolInfoService
{
    /// <summary>
    /// Get the school information (single record)
    /// </summary>
    Task<SchoolInfoDto?> GetSchoolInfoAsync();

    /// <summary>
    /// Create or update school information (single record)
    /// </summary>
    Task<(SchoolInfoDto Result, bool Created)> SaveSchoolInfoAsync(CreateSchoolInfoDto dto);

    /// <summary>
    /// Upload school logo
    /// </summary>
    Task<string> UploadLogoAsync(Stream fileStream, string fileName);

    /// <summary>
    /// Get the current semester ID from school settings
    /// </summary>
    Task<int?> GetCurrentSemesterIdAsync(CancellationToken cancellationToken = default);
}
