using SMS.Application.DTOs.AcademicStructure;
using SMS.Application.DTOs.Sections;

namespace SMS.Application.Interfaces;

public interface ISectionService
{
    Task<List<SectionDto>> GetByGradeIdAsync(int gradeId, CancellationToken cancellationToken = default);
    Task<SectionDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<int> UpsertAsync(SectionUpsertDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<AcademicStructureTreeDto> GetByTeacherAndSemesterAsync(int teacherId, int semesterId, CancellationToken cancellationToken = default);
}
