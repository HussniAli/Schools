using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SMS.Application.DTOs.Schools;
using SMS.Application.Interfaces;
using SMS.Domain.Entities;
using SMS.Infrastructure.Data;

namespace SMS.Infrastructure.Services;


public class SchoolInfoService : ISchoolInfoService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly string _uploadsPath;

    public SchoolInfoService(ApplicationDbContext context, IMapper mapper, IConfiguration configuration)
    {
        _context = context;
        _mapper = mapper;
        
        var uploadsBasePath = configuration["FileStorage:UploadsPath"] ?? "wwwroot";
        _uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), uploadsBasePath, "uploads", "logos");
        
        if (!Directory.Exists(_uploadsPath))
        {
            Directory.CreateDirectory(_uploadsPath);
        }
    }

    public async Task<SchoolInfoDto?> GetSchoolInfoAsync()
    {
        var school = await _context.Schools.FirstOrDefaultAsync();

        if (school == null)
            return null;

        var dto = _mapper.Map<SchoolInfoDto>(school);
        return dto;
    }

    public async Task<(SchoolInfoDto Result, bool Created)> SaveSchoolInfoAsync(CreateSchoolInfoDto dto)
    {
        var existingSchool = await _context.Schools.FirstOrDefaultAsync();

        School school;
        var created = false;

        if (existingSchool != null)
        {
            _mapper.Map(dto, existingSchool);
            
            school = existingSchool;
            school.ModifiedAt = DateTime.UtcNow;

            school.NameEn = dto.SchoolName ?? string.Empty;
            school.NameAr = dto.SchoolName ?? string.Empty;
            school.Address = $"{dto.StreetName}, {dto.District}, {dto.City}";
        }
        else
        {
            school = _mapper.Map<School>(dto);
            school.IsActive = true;
            school.CreatedAt = DateTime.UtcNow;
            created = true;

            school.NameEn = dto.SchoolName ?? string.Empty;
            school.NameAr = dto.SchoolName ?? string.Empty;
            school.Address = $"{dto.StreetName}, {dto.District}, {dto.City}";

            _context.Schools.Add(school);
        }

        await _context.SaveChangesAsync();

        return (_mapper.Map<SchoolInfoDto>(school), created);
    }

    public async Task<string> UploadLogoAsync(Stream fileStream, string fileName)
    {
        var school = await _context.Schools.FirstOrDefaultAsync();

        if (school == null)
            throw new InvalidOperationException("School information must be created before uploading a logo");

        if (!string.IsNullOrEmpty(school.Logo))
        {
            var oldLogoPath = Path.Combine(_uploadsPath, school.Logo);
            if (File.Exists(oldLogoPath))
            {
                File.Delete(oldLogoPath);
            }
        }

        var extension = Path.GetExtension(fileName);
        var uniqueFileName = $"school_{school.Id}_{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(_uploadsPath, uniqueFileName);

        using (var fileStreamOutput = new FileStream(filePath, FileMode.Create))
        {
            await fileStream.CopyToAsync(fileStreamOutput);
        }

        school.Logo = uniqueFileName;
        school.LogoUrl = $"/uploads/logos/{uniqueFileName}";
        school.ModifiedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return school.LogoUrl;
    }

    public async Task<int?> GetCurrentSemesterIdAsync(CancellationToken cancellationToken = default)
    {
        var school = await _context.Schools.FirstOrDefaultAsync(cancellationToken);
        return school?.CurrentSemesterId;
    }
}
