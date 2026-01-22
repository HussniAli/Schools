using SMS.Application.Common;
using SMS.Application.DTOs.Students;

namespace SMS.Application.Interfaces;

public interface IStudentService
{
    Task<PagedResult<StudentListItemDto>> GetPagedAsync(PaginationParams paginationParams, CancellationToken cancellationToken = default);
    Task<StudentDetailsDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<int> UpsertAsync(StudentUpsertDto dto, string userId, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, string deletedBy, CancellationToken cancellationToken = default);
    Task<List<StudentLookupDto>> GetLookupAsync(CancellationToken cancellationToken = default);
    Task<string> UploadPhotoAsync(int studentId, Stream photoStream, string fileName, CancellationToken cancellationToken = default);
    Task<List<StudentListItemDto>> GetBySectionAndSemesterAsync(int sectionId, int semesterId, CancellationToken cancellationToken = default);
    
    // Lookup methods
    Task<List<LookupDto>> GetGendersAsync(CancellationToken cancellationToken = default);
    Task<List<LookupDto>> GetNationalitiesAsync(CancellationToken cancellationToken = default);
    Task<List<LookupDto>> GetReligionsAsync(CancellationToken cancellationToken = default);
    Task<List<LookupDto>> GetStudentResidencesAsync(CancellationToken cancellationToken = default);
    Task<List<LookupDto>> GetSchoolsLookupAsync(CancellationToken cancellationToken = default);
    Task<List<LookupDto>> GetAcademicYearsLookupAsync(CancellationToken cancellationToken = default);
    Task<List<LookupDto>> GetSemestersByAcademicYearAsync(int academicYearId, CancellationToken cancellationToken = default);
    Task<List<LookupDto>> GetStagesLookupAsync(CancellationToken cancellationToken = default);
    Task<List<LookupDto>> GetGradesLookupByStageAsync(int stageId, CancellationToken cancellationToken = default);
    Task<List<LookupDto>> GetSectionsLookupByGradeAsync(int gradeId, CancellationToken cancellationToken = default);
}


