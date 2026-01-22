using SMS.Application.DTOs.Lessons;

namespace SMS.Application.Interfaces;

public interface ILessonService
{
    Task<LessonDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<List<LessonDto>> GetByUnitIdAsync(int unitId, CancellationToken cancellationToken = default);
    Task<int> UpsertAsync(LessonUpsertDto dto, string createdBy, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, string deletedBy, CancellationToken cancellationToken = default);
}