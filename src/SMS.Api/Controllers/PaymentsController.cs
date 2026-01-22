using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMS.Application.Common;
using SMS.Application.DTOs.Fees;
using SMS.Application.Interfaces;

namespace SMS.Api.Controllers;

[ApiController]
[Route("api/payments")]
[Authorize]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _service;
    private readonly ILogger<PaymentsController> _logger;

    public PaymentsController(
        IPaymentService service,
        ILogger<PaymentsController> logger)
    {
        _service = service;
        _logger = logger;
    }

    /// <summary>
    /// Get all payments with pagination, search, and sorting
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<PaymentListDto>>), 200)]
    public async Task<IActionResult> GetAll(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? searchTerm = null,
        [FromQuery] string? sortBy = null,
        [FromQuery] bool sortDescending = false,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var paginationParams = new PaginationParams
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                SearchTerm = searchTerm,
                SortBy = sortBy,
                SortDescending = sortDescending
            };

            var result = await _service.GetAllAsync(paginationParams, cancellationToken);
            var response = ApiResponse<PagedResult<PaymentListDto>>.SuccessResponse(result, "Payments loaded successfully");
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading payments");
            return StatusCode(500, ApiResponse<PagedResult<PaymentListDto>>.FailureResponse("Failed to load payments"));
        }
    }

    /// <summary>
    /// Get payment by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponse<PaymentDetailsDto>), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.GetByIdAsync(id, cancellationToken);
            if (result == null)
            {
                return NotFound(ApiResponse<PaymentDetailsDto>.FailureResponse("Payment not found"));
            }
            var response = ApiResponse<PaymentDetailsDto>.SuccessResponse(result, "Payment loaded successfully");
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading payment {Id}", id);
            return StatusCode(500, ApiResponse<PaymentDetailsDto>.FailureResponse("Failed to load payment"));
        }
    }

    /// <summary>
    /// Get payments by installment ID
    /// </summary>
    [HttpGet("installment/{installmentId}")]
    [ProducesResponseType(typeof(ApiResponse<List<PaymentDto>>), 200)]
    public async Task<IActionResult> GetByInstallmentId(int installmentId, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.GetByInstallmentIdAsync(installmentId, cancellationToken);
            var response = ApiResponse<List<PaymentDto>>.SuccessResponse(result, "Payments loaded successfully");
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading payments for installment {InstallmentId}", installmentId);
            return StatusCode(500, ApiResponse<List<PaymentDto>>.FailureResponse("Failed to load payments"));
        }
    }

    /// <summary>
    /// Get payments by student ID and academic year ID
    /// </summary>
    [HttpGet("student/{studentId}/academic-year/{academicYearId}")]
    [ProducesResponseType(typeof(ApiResponse<List<PaymentDto>>), 200)]
    public async Task<IActionResult> GetByStudentAndAcademicYear(int studentId, int academicYearId, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.GetByStudentAndAcademicYearAsync(studentId, academicYearId, cancellationToken);
            var response = ApiResponse<List<PaymentDto>>.SuccessResponse(result, "Payments loaded successfully");
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading payments for student {StudentId} and academic year {AcademicYearId}", studentId, academicYearId);
            return StatusCode(500, ApiResponse<List<PaymentDto>>.FailureResponse("Failed to load payments"));
        }
    }

    /// <summary>
    /// Create a new payment
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<PaymentDetailsDto>), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Create([FromBody] CreatePaymentDto dto, CancellationToken cancellationToken)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<PaymentDetailsDto>.FailureResponse("Invalid model",
                    ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));
            }

            var createdBy = User.Identity?.Name ?? "System";
            var result = await _service.CreateAsync(dto, createdBy, cancellationToken);
            var response = ApiResponse<PaymentDetailsDto>.SuccessResponse(result, "Payment created successfully");
            return Ok(response);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Validation error creating payment");
            return BadRequest(ApiResponse<PaymentDetailsDto>.FailureResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating payment");
            return StatusCode(500, ApiResponse<PaymentDetailsDto>.FailureResponse("Failed to create payment"));
        }
    }

    /// <summary>
    /// Delete a payment
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        try
        {
            var deletedBy = User.Identity?.Name ?? "System";
            var deleted = await _service.DeleteAsync(id, deletedBy, cancellationToken);
            if (!deleted)
            {
                return NotFound(ApiResponse<object>.FailureResponse("Payment not found"));
            }

            return Ok(ApiResponse<object>.SuccessResponse(null, "Payment deleted successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting payment {Id}", id);
            return StatusCode(500, ApiResponse<object>.FailureResponse("Failed to delete payment"));
        }
    }

    /// <summary>
    /// Generate and download payment receipt PDF
    /// </summary>
    [HttpGet("{id}/pdf")]
    [ProducesResponseType(typeof(FileResult), 200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> GeneratePdf(int id, [FromQuery] string? lang = null, CancellationToken cancellationToken = default)
    {
        try
        {
            // Get language from query parameter, header, or default to English
            var language = lang ?? Request.Headers["Accept-Language"].ToString().Split(',').FirstOrDefault()?.Split(';').FirstOrDefault()?.Trim();
            if (string.IsNullOrWhiteSpace(language))
            {
                language = "en";
            }
            else if (language.StartsWith("ar", StringComparison.OrdinalIgnoreCase))
            {
                language = "ar";
            }
            else
            {
                language = "en";
            }

            var pdfBytes = await _service.GeneratePaymentPdfAsync(id, language, cancellationToken);
            
            // Get payment details for filename
            var payment = await _service.GetByIdAsync(id, cancellationToken);
            if (payment == null)
            {
                return NotFound(ApiResponse<object>.FailureResponse("Payment not found"));
            }

            var fileName = $"Payment_Receipt_{(payment.ReferenceNumber ?? payment.Id.ToString("D6"))}_{DateTime.UtcNow:yyyyMMdd}.pdf";
            
            return File(pdfBytes, "application/pdf", fileName);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Validation error generating PDF for payment {Id}", id);
            return BadRequest(ApiResponse<object>.FailureResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating PDF for payment {Id}", id);
            return StatusCode(500, ApiResponse<object>.FailureResponse("Failed to generate PDF"));
        }
    }
}
