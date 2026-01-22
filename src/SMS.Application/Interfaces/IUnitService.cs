using SMS.Application.DTOs.Units;

namespace SMS.Application.Interfaces;

public interface IUnitService
{
    Task<UnitDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<List<UnitDto>> GetByCourseIdAsync(int courseId, CancellationToken cancellationToken = default);
    Task<int> UpsertAsync(UnitUpsertDto dto, string createdBy, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, string deletedBy, CancellationToken cancellationToken = default);
}