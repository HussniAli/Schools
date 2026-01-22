using SMS.Application.Common;
using SMS.Application.DTOs.Fees;

namespace SMS.Application.Interfaces;

public interface IPaymentService
{
    Task<PagedResult<PaymentListDto>> GetAllAsync(PaginationParams paginationParams, CancellationToken cancellationToken = default);
    Task<PaymentDetailsDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<List<PaymentDto>> GetByInstallmentIdAsync(int installmentId, CancellationToken cancellationToken = default);
    Task<List<PaymentDto>> GetByStudentAndAcademicYearAsync(int studentId, int academicYearId, CancellationToken cancellationToken = default);
    Task<PaymentDetailsDto> CreateAsync(CreatePaymentDto dto, string createdBy, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, string deletedBy, CancellationToken cancellationToken = default);
    Task<byte[]> GeneratePaymentPdfAsync(int paymentId, string? language = null, CancellationToken cancellationToken = default);
}
