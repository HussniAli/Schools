using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SMS.Application.Common;
using SMS.Application.DTOs.Fees;
using SMS.Application.Interfaces;
using SMS.Domain.Entities;
using SMS.Domain.Enums;
using SMS.Infrastructure.Data;

namespace SMS.Infrastructure.Services;

public class FeePlanService : IFeePlanService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;

    public FeePlanService(ApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<PagedResult<FeePlanListDto>> GetAllAsync(PaginationParams paginationParams, CancellationToken cancellationToken = default)
    {
        var query = _context.FeePlans
            .Include(fp => fp.Student)
                .ThenInclude(s => s.User)
            .Include(fp => fp.AcademicYear)
            .AsQueryable();

        // Search by student name or number
        if (!string.IsNullOrWhiteSpace(paginationParams.SearchTerm))
        {
            var searchTerm = paginationParams.SearchTerm.ToLower();
            query = query.Where(fp =>
                fp.Student.StudentNumber.ToLower().Contains(searchTerm) ||
                fp.Student.User.FullName.ToLower().Contains(searchTerm) ||
                fp.AcademicYear.Name.ToLower().Contains(searchTerm));
        }

        // Filter by student ID if provided
        // This can be extended with more filters

        // Sorting
        if (!string.IsNullOrWhiteSpace(paginationParams.SortBy))
        {
            query = paginationParams.SortBy.ToLower() switch
            {
                "studentname" => paginationParams.SortDescending
                    ? query.OrderByDescending(fp => fp.Student.User.FullName)
                    : query.OrderBy(fp => fp.Student.User.FullName),
                "academicyear" => paginationParams.SortDescending
                    ? query.OrderByDescending(fp => fp.AcademicYear.Name)
                    : query.OrderBy(fp => fp.AcademicYear.Name),
                "netamount" => paginationParams.SortDescending
                    ? query.OrderByDescending(fp => fp.NetAmount)
                    : query.OrderBy(fp => fp.NetAmount),
                "createdat" => paginationParams.SortDescending
                    ? query.OrderByDescending(fp => fp.CreatedAt)
                    : query.OrderBy(fp => fp.CreatedAt),
                _ => query.OrderByDescending(fp => fp.CreatedAt)
            };
        }
        else
        {
            query = query.OrderByDescending(fp => fp.CreatedAt);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip((paginationParams.PageNumber - 1) * paginationParams.PageSize)
            .Take(paginationParams.PageSize)
            .ToListAsync(cancellationToken);

        var dtos = _mapper.Map<List<FeePlanListDto>>(items);

        return new PagedResult<FeePlanListDto>
        {
            Items = dtos,
            TotalCount = totalCount,
            PageNumber = paginationParams.PageNumber,
            PageSize = paginationParams.PageSize
        };
    }

    public async Task<FeePlanDetailsDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var feePlan = await _context.FeePlans
            .Include(fp => fp.Student)
                .ThenInclude(s => s.User)
            .Include(fp => fp.AcademicYear)
            .Include(fp => fp.FeePlanItems)
                .ThenInclude(fpi => fpi.Fee)
            .Include(fp => fp.Installments)
            .FirstOrDefaultAsync(fp => fp.Id == id, cancellationToken);

        if (feePlan == null)
            return null;

        var dto = _mapper.Map<FeePlanDetailsDto>(feePlan);
        
        // Set status names
        foreach (var installment in dto.Installments)
        {
            installment.StatusName = GetStatusName(installment.Status);
        }

        return dto;
    }

    public async Task<FeePlanDetailsDto?> GetByStudentAndAcademicYearAsync(int studentId, int academicYearId, CancellationToken cancellationToken = default)
    {
        var feePlan = await _context.FeePlans
            .Include(fp => fp.Student)
                .ThenInclude(s => s.User)
            .Include(fp => fp.AcademicYear)
            .Include(fp => fp.FeePlanItems)
                .ThenInclude(fpi => fpi.Fee)
            .Include(fp => fp.Installments)
            .OrderByDescending(fp => fp.CreatedAt)
            .FirstOrDefaultAsync(fp => fp.StudentId == studentId && fp.AcademicYearId == academicYearId, cancellationToken);

        if (feePlan == null)
            return null;

        var dto = _mapper.Map<FeePlanDetailsDto>(feePlan);
        
        // Set status names
        foreach (var installment in dto.Installments)
        {
            installment.StatusName = GetStatusName(installment.Status);
        }

        return dto;
    }

    public async Task<FeePlanDetailsDto> CreateAsync(CreateFeePlanDto dto, string createdBy, CancellationToken cancellationToken = default)
    {
        // Validate student exists
        var student = await _context.Students
            .Include(s => s.User)
            .FirstOrDefaultAsync(s => s.Id == dto.StudentId, cancellationToken);
        
        if (student == null)
            throw new InvalidOperationException("Student not found");

        // Validate academic year exists
        var academicYear = await _context.AcademicYears
            .FirstOrDefaultAsync(ay => ay.Id == dto.AcademicYearId, cancellationToken);
        
        if (academicYear == null)
            throw new InvalidOperationException("Academic year not found");

        // Check if fee plan already exists for this student and academic year
        var existingPlan = await _context.FeePlans
            .FirstOrDefaultAsync(fp => fp.StudentId == dto.StudentId && fp.AcademicYearId == dto.AcademicYearId, cancellationToken);
        
        if (existingPlan != null)
            throw new InvalidOperationException("Fee plan already exists for this student and academic year. Please update the existing plan instead.");

        // Calculate totals
        var totalAmount = dto.FeeItems.Sum(fi => fi.Amount);
        var netAmount = Math.Max(0, totalAmount - dto.DiscountAmount);

        if (dto.DiscountAmount > totalAmount)
            throw new InvalidOperationException("Discount amount cannot exceed total amount");

        // Validate fee items
        foreach (var feeItem in dto.FeeItems)
        {
            var fee = await _context.Fees.FirstOrDefaultAsync(f => f.Id == feeItem.FeeId, cancellationToken);
            if (fee == null)
                throw new InvalidOperationException($"Fee with ID {feeItem.FeeId} not found");
        }

        // Create fee plan
        var feePlan = new FeePlan
        {
            StudentId = dto.StudentId,
            AcademicYearId = dto.AcademicYearId,
            TotalAmount = totalAmount,
            DiscountAmount = dto.DiscountAmount,
            NetAmount = netAmount,
            InstallmentsCount = dto.InstallmentsCount,
            FirstDueDate = dto.FirstDueDate,
            CreatedBy = createdBy,
            CreatedAt = DateTime.UtcNow,
            IsDeleted = false
        };

        _context.FeePlans.Add(feePlan);
        await _context.SaveChangesAsync(cancellationToken);

        // Create fee plan items
        var feePlanItems = dto.FeeItems.Select(fi => new FeePlanItem
        {
            FeePlanId = feePlan.Id,
            FeeId = fi.FeeId,
            Amount = fi.Amount,
            CreatedBy = createdBy,
            CreatedAt = DateTime.UtcNow,
            IsDeleted = false
        }).ToList();

        _context.FeePlanItems.AddRange(feePlanItems);
        await _context.SaveChangesAsync(cancellationToken);

        // Generate installments
        var installments = GenerateInstallments(feePlan.Id, netAmount, dto.InstallmentsCount, dto.FirstDueDate, createdBy);
        _context.FeePlanInstallments.AddRange(installments);
        await _context.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(feePlan.Id, cancellationToken)
            ?? throw new InvalidOperationException("Failed to retrieve created fee plan");
    }

    public async Task<FeePlanDetailsDto> UpdateAsync(UpdateFeePlanDto dto, string modifiedBy, CancellationToken cancellationToken = default)
    {
        var feePlan = await _context.FeePlans
            .Include(fp => fp.FeePlanItems)
            .Include(fp => fp.Installments)
            .FirstOrDefaultAsync(fp => fp.Id == dto.Id, cancellationToken);

        if (feePlan == null)
            throw new InvalidOperationException("Fee plan not found");

        // Validate student exists
        var student = await _context.Students
            .Include(s => s.User)
            .FirstOrDefaultAsync(s => s.Id == dto.StudentId, cancellationToken);
        
        if (student == null)
            throw new InvalidOperationException("Student not found");

        // Validate academic year exists
        var academicYear = await _context.AcademicYears
            .FirstOrDefaultAsync(ay => ay.Id == dto.AcademicYearId, cancellationToken);
        
        if (academicYear == null)
            throw new InvalidOperationException("Academic year not found");

        // Check if another fee plan exists for this student and academic year (excluding current)
        var existingPlan = await _context.FeePlans
            .FirstOrDefaultAsync(fp => fp.StudentId == dto.StudentId && 
                                      fp.AcademicYearId == dto.AcademicYearId && 
                                      fp.Id != dto.Id, cancellationToken);
        
        if (existingPlan != null)
            throw new InvalidOperationException("Another fee plan already exists for this student and academic year.");

        // Calculate totals
        var totalAmount = dto.FeeItems.Sum(fi => fi.Amount);
        var netAmount = Math.Max(0, totalAmount - dto.DiscountAmount);

        if (dto.DiscountAmount > totalAmount)
            throw new InvalidOperationException("Discount amount cannot exceed total amount");

        // Validate fee items
        foreach (var feeItem in dto.FeeItems)
        {
            var fee = await _context.Fees.FirstOrDefaultAsync(f => f.Id == feeItem.FeeId, cancellationToken);
            if (fee == null)
                throw new InvalidOperationException($"Fee with ID {feeItem.FeeId} not found");
        }

        // Update fee plan
        feePlan.StudentId = dto.StudentId;
        feePlan.AcademicYearId = dto.AcademicYearId;
        feePlan.TotalAmount = totalAmount;
        feePlan.DiscountAmount = dto.DiscountAmount;
        feePlan.NetAmount = netAmount;
        feePlan.InstallmentsCount = dto.InstallmentsCount;
        feePlan.FirstDueDate = dto.FirstDueDate;
        feePlan.ModifiedBy = modifiedBy;
        feePlan.ModifiedAt = DateTime.UtcNow;

        // Delete existing items and installments
        _context.FeePlanItems.RemoveRange(feePlan.FeePlanItems);
        _context.FeePlanInstallments.RemoveRange(feePlan.Installments);
        await _context.SaveChangesAsync(cancellationToken);

        // Create new fee plan items
        var feePlanItems = dto.FeeItems.Select(fi => new FeePlanItem
        {
            FeePlanId = feePlan.Id,
            FeeId = fi.FeeId,
            Amount = fi.Amount,
            CreatedBy = modifiedBy,
            CreatedAt = DateTime.UtcNow,
            IsDeleted = false
        }).ToList();

        _context.FeePlanItems.AddRange(feePlanItems);
        await _context.SaveChangesAsync(cancellationToken);

        // Generate new installments
        var installments = GenerateInstallments(feePlan.Id, netAmount, dto.InstallmentsCount, dto.FirstDueDate, modifiedBy);
        _context.FeePlanInstallments.AddRange(installments);
        await _context.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(feePlan.Id, cancellationToken)
            ?? throw new InvalidOperationException("Failed to retrieve updated fee plan");
    }

    public async Task<bool> DeleteAsync(int id, string deletedBy, CancellationToken cancellationToken = default)
    {
        var feePlan = await _context.FeePlans
            .Include(fp => fp.FeePlanItems)
            .Include(fp => fp.Installments)
            .FirstOrDefaultAsync(fp => fp.Id == id, cancellationToken);

        if (feePlan == null)
            return false;

        // Soft delete fee plan and related entities
        feePlan.IsDeleted = true;
        feePlan.DeletedBy = deletedBy;
        feePlan.DeletedAt = DateTime.UtcNow;

        foreach (var item in feePlan.FeePlanItems)
        {
            item.IsDeleted = true;
            item.DeletedBy = deletedBy;
            item.DeletedAt = DateTime.UtcNow;
        }

        foreach (var installment in feePlan.Installments)
        {
            installment.IsDeleted = true;
            installment.DeletedBy = deletedBy;
            installment.DeletedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private List<FeePlanInstallment> GenerateInstallments(int feePlanId, decimal netAmount, int installmentsCount, DateTime firstDueDate, string createdBy)
    {
        var installments = new List<FeePlanInstallment>();
        var baseAmount = Math.Floor((netAmount / installmentsCount) * 100) / 100; // Round down to 2 decimals
        var remainder = netAmount - (baseAmount * installmentsCount);
        remainder = Math.Round(remainder * 100) / 100; // Round remainder to 2 decimals

        for (int i = 0; i < installmentsCount; i++)
        {
            var dueDate = firstDueDate.AddMonths(i);
            
            // Add remainder to last installment
            var amount = baseAmount;
            if (i == installmentsCount - 1)
            {
                amount += remainder;
            }

            installments.Add(new FeePlanInstallment
            {
                FeePlanId = feePlanId,
                Number = i + 1,
                DueDate = dueDate,
                Amount = Math.Round(amount * 100) / 100, // Ensure 2 decimal precision
                Status = FeePlanStatus.PENDING,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow,
                IsDeleted = false
            });
        }

        return installments;
    }

    private static string GetStatusName(FeePlanStatus status)
    {
        return status switch
        {
            FeePlanStatus.PENDING => "معلق",
            FeePlanStatus.PAID => "مدفوع",
            FeePlanStatus.OVERDUE => "متأخر",
            _ => "غير محدد"
        };
    }
}
