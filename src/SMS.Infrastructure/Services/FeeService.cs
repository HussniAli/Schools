using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SMS.Application.Common;
using SMS.Application.DTOs.Fees;
using SMS.Application.Interfaces;
using SMS.Domain.Entities;
using SMS.Infrastructure.Data;

namespace SMS.Infrastructure.Services;

public class FeeService : IFeeService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILanguageService _languageService;

    public FeeService(ApplicationDbContext context, IMapper mapper, ILanguageService languageService)
    {
        _context = context;
        _mapper = mapper;
        _languageService = languageService;
    }

    public async Task<PagedResult<FeeListDto>> GetAllAsync(PaginationParams paginationParams, CancellationToken cancellationToken = default)
    {
        var query = _context.Fees.AsQueryable();

        // Search by NameAr or NameEn
        if (!string.IsNullOrWhiteSpace(paginationParams.SearchTerm))
        {
            var searchTerm = paginationParams.SearchTerm.ToLower();
            query = query.Where(f => 
                f.NameAr.Contains(searchTerm) ||
                f.NameEn.ToLower().Contains(searchTerm));
        }

        // Sorting
        if (!string.IsNullOrWhiteSpace(paginationParams.SortBy))
        {
            query = paginationParams.SortBy.ToLower() switch
            {
                "namear" => paginationParams.SortDescending 
                    ? query.OrderByDescending(f => f.NameAr)
                    : query.OrderBy(f => f.NameAr),
                "nameen" => paginationParams.SortDescending
                    ? query.OrderByDescending(f => f.NameEn)
                    : query.OrderBy(f => f.NameEn),
                "amount" => paginationParams.SortDescending
                    ? query.OrderByDescending(f => f.Amount)
                    : query.OrderBy(f => f.Amount),
                "feetype" => paginationParams.SortDescending
                    ? query.OrderByDescending(f => f.FeeType)
                    : query.OrderBy(f => f.FeeType),
                "createddate" => paginationParams.SortDescending
                    ? query.OrderByDescending(f => f.CreatedAt)
                    : query.OrderBy(f => f.CreatedAt),
                _ => query.OrderBy(f => f.NameAr)
            };
        }
        else
        {
            // Default sorting by NameAr
            query = query.OrderBy(f => f.NameAr);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip((paginationParams.PageNumber - 1) * paginationParams.PageSize)
            .Take(paginationParams.PageSize)
            .ToListAsync(cancellationToken);

        var dtos = _mapper.Map<List<FeeListDto>>(items);
        
        // Set FeeTypeName and related names for display
        foreach (var dto in dtos)
        {
            dto.FeeTypeName = GetFeeTypeName(dto.FeeType);
            dto.CreatedDate = items.First(i => i.Id == dto.Id).CreatedAt;
        }

        return new PagedResult<FeeListDto>
        {
            Items = dtos,
            TotalCount = totalCount,
            PageNumber = paginationParams.PageNumber,
            PageSize = paginationParams.PageSize
        };
    }

    public async Task<FeeDetailsDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var fee = await _context.Fees
            .FirstOrDefaultAsync(f => f.Id == id, cancellationToken);

        if (fee == null)
            return null;

        var dto = _mapper.Map<FeeDetailsDto>(fee);
        dto.FeeTypeName = GetFeeTypeName(dto.FeeType);
        dto.CreatedDate = fee.CreatedAt;
        return dto;
    }

    public async Task<FeeDetailsDto> CreateAsync(CreateFeeDto dto, string createdBy, CancellationToken cancellationToken = default)
    {
        var fee = _mapper.Map<Fee>(dto);
        fee.CreatedBy = createdBy;
        fee.CreatedAt = DateTime.UtcNow;
        fee.IsDeleted = false;

        _context.Fees.Add(fee);
        await _context.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(fee.Id, cancellationToken) 
            ?? throw new InvalidOperationException("Failed to retrieve created fee");
    }

    public async Task<FeeDetailsDto> UpdateAsync(UpdateFeeDto dto, string modifiedBy, CancellationToken cancellationToken = default)
    {
        var fee = await _context.Fees
            .FirstOrDefaultAsync(f => f.Id == dto.Id, cancellationToken);
        
        if (fee == null)
        {
            throw new InvalidOperationException("Fee not found");
        }

        _mapper.Map(dto, fee);
        fee.ModifiedBy = modifiedBy;
        fee.ModifiedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(fee.Id, cancellationToken) 
            ?? throw new InvalidOperationException("Failed to retrieve updated fee");
    }

    public async Task<bool> DeleteAsync(int id, string deletedBy, CancellationToken cancellationToken = default)
    {
        var fee = await _context.Fees
            .FirstOrDefaultAsync(f => f.Id == id, cancellationToken);
        
        if (fee == null)
        {
            return false;
        }

        // TODO: Check if fee is used in any payments or transactions before deletion
        // For now, allow soft delete
        // var hasPayments = await _context.FeePayments
        //     .AnyAsync(fp => fp.FeeId == id, cancellationToken);
        // 
        // if (hasPayments)
        // {
        //     throw new InvalidOperationException("Cannot delete fee because it is being used in payments.");
        // }

        fee.IsDeleted = true;
        fee.DeletedBy = deletedBy;
        fee.DeletedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<List<FeeLookupDto>> GetLookupAsync(CancellationToken cancellationToken = default)
    {
        var fees = await _context.Fees
            .Where(f => f.IsActive && !f.IsDeleted)
            .OrderBy(f => f.NameAr)
            .ToListAsync(cancellationToken);

        var dtos = _mapper.Map<List<FeeLookupDto>>(fees);
        foreach (var dto in dtos)
        {
            dto.Name = _languageService.GetLocalizedName(dto.NameAr, dto.NameEn);
        }
        return dtos;
    }

    private static string GetFeeTypeName(FeeType feeType)
    {
        return feeType switch
        {
            FeeType.Registration => "رسوم التسجيل",
            FeeType.Monthly => "رسوم شهرية",
            FeeType.Annual => "رسوم سنوية",
            FeeType.Exam => "رسوم امتحانات",
            FeeType.Activity => "رسوم نشاطات",
            FeeType.Transportation => "رسوم نقل",
            FeeType.Other => "أخرى",
            _ => "غير محدد"
        };
    }
}
