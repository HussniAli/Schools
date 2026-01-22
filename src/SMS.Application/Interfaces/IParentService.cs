using SMS.Application.Common;
using SMS.Application.DTOs.Parents;
using SMS.Application.DTOs.Students;

namespace SMS.Application.Interfaces;

public interface IParentService
{
    Task<PagedResult<ParentListItemDto>> GetPagedAsync(PaginationParams paginationParams, CancellationToken cancellationToken = default);
    Task<ParentDetailsDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<int> UpsertAsync(ParentUpsertDto dto, string userId, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, string deletedBy, CancellationToken cancellationToken = default);
    Task<List<ParentLookupDto>> GetLookupAsync(CancellationToken cancellationToken = default);
    Task<string> UploadPhotoAsync(int parentId, Stream photoStream, string fileName, CancellationToken cancellationToken = default);
    
    // Lookup methods
    Task<List<LookupDto>> GetGendersAsync(CancellationToken cancellationToken = default);
    Task<List<LookupDto>> GetNationalitiesAsync(CancellationToken cancellationToken = default);
}
