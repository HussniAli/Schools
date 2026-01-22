using SMS.Application.DTOs.AcademicStructure;

namespace SMS.Application.Interfaces;

public interface IAcademicStructureService
{
    Task<AcademicStructureTreeDto> GetTreeAsync(CancellationToken cancellationToken = default);
}
