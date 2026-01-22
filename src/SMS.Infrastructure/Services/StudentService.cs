using AutoMapper;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SMS.Application.Common;
using SMS.Application.DTOs.Students;
using SMS.Application.Interfaces;
using SMS.Domain.Entities;
using SMS.Infrastructure.Data;

namespace SMS.Infrastructure.Services;

public class StudentService : IStudentService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IWebHostEnvironment _environment;
    private readonly ILanguageService _languageService;

    public StudentService(
        ApplicationDbContext context,
        IMapper mapper,
        UserManager<ApplicationUser> userManager,
        IWebHostEnvironment environment,
        ILanguageService languageService)
    {
        _context = context;
        _mapper = mapper;
        _userManager = userManager;
        _environment = environment;
        _languageService = languageService;
    }

    public async Task<PagedResult<StudentListItemDto>> GetPagedAsync(PaginationParams paginationParams, CancellationToken cancellationToken = default)
    {
        var query = _context.Students
            .Include(s => s.User)
            .Include(s => s.Gender)
            .Include(s => s.StudentSections)
                .ThenInclude(ss => ss.Grade)
            .Include(s => s.StudentSections)
                .ThenInclude(ss => ss.Section)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(paginationParams.SearchTerm))
        {
            // Normalize search term for better matching (supports both Arabic and English)
            var normalizedSearchTerm = NameNormalizer.NormalizeString(paginationParams.SearchTerm);
            query = query.Where(s =>
                (s.FullNameIndex != null && s.FullNameIndex.Contains(normalizedSearchTerm)) ||
                s.FirstName.Contains(paginationParams.SearchTerm) ||
                s.SecondName != null && s.SecondName.Contains(paginationParams.SearchTerm) ||
                s.ThirdName != null && s.ThirdName.Contains(paginationParams.SearchTerm) ||
                s.FourthName != null && s.FourthName.Contains(paginationParams.SearchTerm) ||
                s.StudentNumber.Contains(paginationParams.SearchTerm) ||
                s.NationalId.Contains(paginationParams.SearchTerm) ||
                s.User.Email != null && s.User.Email.Contains(paginationParams.SearchTerm) ||
                s.User.PhoneNumber != null && s.User.PhoneNumber.Contains(paginationParams.SearchTerm));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        // Apply sorting
        if (!string.IsNullOrWhiteSpace(paginationParams.SortBy))
        {
            query = paginationParams.SortDescending
                ? query.OrderByDescending(GetSortExpression(paginationParams.SortBy))
                : query.OrderBy(GetSortExpression(paginationParams.SortBy));
        }
        else
        {
            query = query.OrderByDescending(s => s.CreatedAt);
        }

        var items = await query
            .Include(s => s.StudentSections)
                .ThenInclude(ss => ss.Grade)
                    .ThenInclude(g => g.School)
            .Include(s => s.StudentSections)
                .ThenInclude(ss => ss.Section)
            .Skip((paginationParams.PageNumber - 1) * paginationParams.PageSize)
            .Take(paginationParams.PageSize)
            .ToListAsync(cancellationToken);

        var dtos = items.Select(s =>
        {
            var activeSection = s.StudentSections.FirstOrDefault(ss => ss.IsActive && !ss.IsDeleted);
            var school = activeSection?.Grade?.School;
            var schoolName = school?.SchoolName;
            var schoolNameAr = school?.NameAr;
            var schoolNameEn = school?.NameEn;
            var gradeNameAr = activeSection?.Grade?.NameAr;
            var gradeNameEn = activeSection?.Grade?.NameEn;
            var sectionNameAr = activeSection?.Section?.NameAr;
            var sectionNameEn = activeSection?.Section?.NameEn;
            
            return new StudentListItemDto
            {
                Id = s.Id,
                StudentNumber = s.StudentNumber,
                FullName = $"{s.FirstName} {s.SecondName} {s.ThirdName} {s.FourthName}".Trim(),
                Email = s.User.Email,
                PhoneNumber = s.User.PhoneNumber,
                NationalId = s.NationalId,
                GenderNameAr = s.Gender?.NameAr,
                GenderNameEn = s.Gender?.NameEn,
                GenderName = _languageService.GetLocalizedName(s.Gender?.NameAr, s.Gender?.NameEn),
                SchoolName = schoolName,
                SchoolNameLocalized = !string.IsNullOrWhiteSpace(schoolNameAr) || !string.IsNullOrWhiteSpace(schoolNameEn) 
                    ? _languageService.GetLocalizedName(schoolNameAr, schoolNameEn) 
                    : schoolName,
                GradeNameAr = gradeNameAr,
                GradeNameEn = gradeNameEn,
                GradeName = _languageService.GetLocalizedName(gradeNameAr, gradeNameEn),
                SectionNameAr = sectionNameAr,
                SectionNameEn = sectionNameEn,
                SectionName = _languageService.GetLocalizedName(sectionNameAr, sectionNameEn),
                EnrollmentDate = activeSection?.EnrollmentDate,
                PhotoUrl = s.PhotoUrl,
                IsActive = !s.IsDeleted
            };
        }).ToList();

        return new PagedResult<StudentListItemDto>
        {
            Items = dtos,
            TotalCount = totalCount,
            PageNumber = paginationParams.PageNumber,
            PageSize = paginationParams.PageSize
        };
    }

    public async Task<StudentDetailsDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var student = await _context.Students
            .Include(s => s.User)
            .Include(s => s.Gender)
            .Include(s => s.Nationality)
            .Include(s => s.Religion)
            .Include(s => s.StudentResidence)
            .Include(s => s.EmergencyContact)
            .Include(s => s.StudentSections)
                .ThenInclude(ss => ss.AcademicYear)
            .Include(s => s.StudentSections)
                .ThenInclude(ss => ss.Semester)
            .Include(s => s.StudentSections)
                .ThenInclude(ss => ss.Stage)
            .Include(s => s.StudentSections)
                .ThenInclude(ss => ss.Grade)
                    .ThenInclude(g => g.School)
            .Include(s => s.StudentSections)
                .ThenInclude(ss => ss.Section)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

        if (student == null)
            return null;

        var result = new StudentDetailsDto
        {
            Id = student.Id,
            UserId = student.UserId,
            StudentNumber = student.StudentNumber,
            FirstName = student.FirstName,
            SecondName = student.SecondName,
            ThirdName = student.ThirdName,
            FourthName = student.FourthName,
            FullName = $"{student.FirstName} {student.SecondName} {student.ThirdName} {student.FourthName}".Trim(),
            GenderId = student.GenderId,
            GenderNameAr = student.Gender?.NameAr,
            GenderNameEn = student.Gender?.NameEn,
            NationalityId = student.NationalityId,
            NationalityNameAr = student.Nationality?.NameAr,
            NationalityNameEn = student.Nationality?.NameEn,
            ReligionId = student.ReligionId,
            ReligionNameAr = student.Religion?.NameAr,
            ReligionNameEn = student.Religion?.NameEn,
            NationalId = student.NationalId,
            BirthDate = student.BirthDate,
            BirthPlace = student.BirthPlace,
            IdNumber = student.IdNumber,
            IdIssueDate = student.IdIssueDate,
            IdExpireDate = student.IdExpireDate,
            IdIssuePlace = student.IdIssuePlace,
            District = student.District,
            Street = student.Street,
            Building = student.Building,
            Apartment = student.Apartment,
            StudentResidenceId = student.StudentResidenceId,
            StudentResidenceNameAr = student.StudentResidence?.NameAr,
            StudentResidenceNameEn = student.StudentResidence?.NameEn,
            EmergencyName = student.EmergencyContact?.Name,
            EmergencyRelation = student.EmergencyContact?.Relation,
            EmergencyPhone = student.EmergencyContact?.Phone,
            EmergencyAddress = student.EmergencyContact?.Address,
            PhotoUrl = student.PhotoUrl,
            Email = student.User.Email,
            PhoneNumber = student.User.PhoneNumber,
            CreatedAt = student.CreatedAt,
            CreatedBy = student.CreatedBy,
            ModifiedAt = student.ModifiedAt,
            ModifiedBy = student.ModifiedBy
        };

        // Get active student section
        var activeSection = student.StudentSections.FirstOrDefault(ss => ss.IsActive && !ss.IsDeleted);
        if (activeSection != null)
        {
            result.ActiveStudentSection = new StudentSectionDto
            {
                Id = activeSection.Id,
                StudentId = activeSection.StudentId,
                SchoolId = activeSection.SchoolId,
                SchoolName = activeSection.Grade?.School?.SchoolName,
                AcademicYearId = activeSection.AcademicYearId,
                AcademicYearName = activeSection.AcademicYear?.Name,
                SemesterId = activeSection.SemesterId,
                SemesterName = activeSection.Semester?.Name,
                StageId = activeSection.StageId,
                StageNameAr = activeSection.Stage?.NameAr,
                StageNameEn = activeSection.Stage?.NameEn,
                GradeId = activeSection.GradeId,
                GradeNameAr = activeSection.Grade?.NameAr,
                GradeNameEn = activeSection.Grade?.NameEn,
                SectionId = activeSection.SectionId,
                SectionNameAr = activeSection.Section?.NameAr,
                SectionNameEn = activeSection.Section?.NameEn,
                SeatNumber = activeSection.SeatNumber,
                EnrollmentDate = activeSection.EnrollmentDate,
                IsActive = activeSection.IsActive
            };

            // Populate backward compatibility fields
            result.SchoolId = activeSection.SchoolId;
            result.SchoolName = activeSection.Grade?.School?.SchoolName;
            result.AcademicYearId = activeSection.AcademicYearId;
            result.AcademicYearName = activeSection.AcademicYear?.Name;
            result.SemesterId = activeSection.SemesterId;
            result.SemesterName = activeSection.Semester?.Name;
            result.StageId = activeSection.StageId;
            result.StageNameAr = activeSection.Stage?.NameAr;
            result.StageNameEn = activeSection.Stage?.NameEn;
            result.GradeId = activeSection.GradeId;
            result.GradeNameAr = activeSection.Grade?.NameAr;
            result.GradeNameEn = activeSection.Grade?.NameEn;
            result.SectionId = activeSection.SectionId;
            result.SectionNameAr = activeSection.Section?.NameAr;
            result.SectionNameEn = activeSection.Section?.NameEn;
            result.SeatNumber = activeSection.SeatNumber;
            result.EnrollmentDate = activeSection.EnrollmentDate;
        }

        // Map all student sections
        result.StudentSections = student.StudentSections
            .Where(ss => !ss.IsDeleted)
            .Select(ss => new StudentSectionDto
            {
                Id = ss.Id,
                StudentId = ss.StudentId,
                SchoolId = ss.SchoolId,
                SchoolName = ss.Grade?.School?.SchoolName,
                AcademicYearId = ss.AcademicYearId,
                AcademicYearName = ss.AcademicYear?.Name,
                SemesterId = ss.SemesterId,
                SemesterName = ss.Semester?.Name,
                StageId = ss.StageId,
                StageNameAr = ss.Stage?.NameAr,
                StageNameEn = ss.Stage?.NameEn,
                GradeId = ss.GradeId,
                GradeNameAr = ss.Grade?.NameAr,
                GradeNameEn = ss.Grade?.NameEn,
                SectionId = ss.SectionId,
                SectionNameAr = ss.Section?.NameAr,
                SectionNameEn = ss.Section?.NameEn,
                SeatNumber = ss.SeatNumber,
                EnrollmentDate = ss.EnrollmentDate,
                IsActive = ss.IsActive
            })
            .ToList();

        return result;
    }

    public async Task<int> UpsertAsync(StudentUpsertDto dto, string userId, CancellationToken cancellationToken = default)
    {
        Student student;
        ApplicationUser user;

        if (dto.Id.HasValue && dto.Id.Value > 0)
        {
            // Update existing
            student = await _context.Students
                .Include(s => s.User)
                .Include(s => s.EmergencyContact)
                .FirstOrDefaultAsync(s => s.Id == dto.Id.Value, cancellationToken);

            if (student == null)
                throw new InvalidOperationException("Student not found");

            user = student.User;

            // Update user info
            user.FirstName = dto.FirstName;
            user.LastName = dto.FourthName ?? dto.ThirdName ?? dto.SecondName ?? string.Empty;
            user.MiddleName = dto.SecondName;
            if (!string.IsNullOrEmpty(dto.Email))
                user.Email = dto.Email;
            if (!string.IsNullOrEmpty(dto.PhoneNumber))
                user.PhoneNumber = dto.PhoneNumber;
            user.ModifiedAt = DateTime.UtcNow;
        }
        else
        {
            // Create new
            // Check NationalId uniqueness
            if (await _context.Students.AnyAsync(s => s.NationalId == dto.NationalId, cancellationToken))
            {
                throw new InvalidOperationException("الرقم الوطني موجود مسبقاً");
            }

            // Create user account
            user = new ApplicationUser
            {
                UserName = dto.NationalId,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                FirstName = dto.FirstName,
                LastName = dto.FourthName ?? dto.ThirdName ?? dto.SecondName ?? string.Empty,
                MiddleName = dto.SecondName,
                DateOfBirth = dto.BirthDate,
                CreatedAt = DateTime.UtcNow,
                IsDeleted = false
            };

            var result = await _userManager.CreateAsync(user, "TempPassword123!"); // TODO: Generate secure password
            if (!result.Succeeded)
            {
                throw new InvalidOperationException($"Failed to create user: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }

            // Generate student number
            var year = DateTime.Now.Year;
            var studentCount = await _context.Students.CountAsync(cancellationToken);
            var studentNumber = $"{year}{studentCount + 1:D6}";

            student = new Student
            {
                UserId = user.Id,
                StudentNumber = studentNumber,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Students.Add(student);
        }

        // Update student fields
        student.FirstName = dto.FirstName;
        student.SecondName = dto.SecondName;
        student.ThirdName = dto.ThirdName;
        student.FourthName = dto.FourthName;
        student.GenderId = dto.GenderId;
        student.NationalityId = dto.NationalityId;
        student.ReligionId = dto.ReligionId;
        student.NationalId = dto.NationalId;
        student.BirthDate = dto.BirthDate;
        student.BirthPlace = dto.BirthPlace;
        student.IdNumber = dto.IdNumber;
        student.IdIssueDate = dto.IdIssueDate;
        student.IdExpireDate = dto.IdExpireDate;
        student.IdIssuePlace = dto.IdIssuePlace;
        student.District = dto.District;
        student.Street = dto.Street;
        student.Building = dto.Building;
        student.Apartment = dto.Apartment;
        student.StudentResidenceId = dto.StudentResidenceId;
        student.ModifiedBy = userId;
        student.ModifiedAt = DateTime.UtcNow;

        // Update full name index for search (normalized for better searching)
        student.FullNameIndex = NameNormalizer.NormalizeFullName(
            student.FirstName,
            student.SecondName,
            student.ThirdName,
            student.FourthName
        );

        // Update or create emergency contact
        if (student.EmergencyContact == null)
        {
            student.EmergencyContact = new StudentEmergencyContact
            {
                StudentId = student.Id,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };
            _context.StudentEmergencyContacts.Add(student.EmergencyContact);
        }

        student.EmergencyContact.Name = dto.EmergencyName;
        student.EmergencyContact.Relation = dto.EmergencyRelation;
        student.EmergencyContact.Phone = dto.EmergencyPhone;
        student.EmergencyContact.Address = dto.EmergencyAddress;
        student.EmergencyContact.ModifiedBy = userId;
        student.EmergencyContact.ModifiedAt = DateTime.UtcNow;

        // Handle StudentSection if provided
        if (dto.StudentSection != null)
        {
            await _context.SaveChangesAsync(cancellationToken); // Save student first to get ID
            
            var sectionDto = dto.StudentSection;
            sectionDto.StudentId = student.Id;

            // Deactivate existing active sections
            var existingActiveSections = await _context.StudentSections
                .Where(ss => ss.StudentId == student.Id && ss.IsActive && !ss.IsDeleted)
                .ToListAsync(cancellationToken);

            foreach (var existingSection in existingActiveSections)
            {
                existingSection.IsActive = false;
                existingSection.ModifiedBy = userId;
                existingSection.ModifiedAt = DateTime.UtcNow;
            }

            // Create or update student section
            StudentSection studentSection;
            if (sectionDto.Id.HasValue && sectionDto.Id.Value > 0)
            {
                studentSection = await _context.StudentSections
                    .FirstOrDefaultAsync(ss => ss.Id == sectionDto.Id.Value && ss.StudentId == student.Id, cancellationToken);
                
                if (studentSection == null)
                    throw new InvalidOperationException("Student section not found");

                studentSection.SchoolId = sectionDto.SchoolId;
                studentSection.AcademicYearId = sectionDto.AcademicYearId;
                studentSection.SemesterId = sectionDto.SemesterId;
                studentSection.StageId = sectionDto.StageId;
                studentSection.GradeId = sectionDto.GradeId;
                studentSection.SectionId = sectionDto.SectionId;
                studentSection.SeatNumber = sectionDto.SeatNumber;
                studentSection.EnrollmentDate = sectionDto.EnrollmentDate;
                studentSection.IsActive = sectionDto.IsActive;
                studentSection.ModifiedBy = userId;
                studentSection.ModifiedAt = DateTime.UtcNow;
            }
            else
            {
                studentSection = new StudentSection
                {
                    StudentId = student.Id,
                    SchoolId = sectionDto.SchoolId,
                    AcademicYearId = sectionDto.AcademicYearId,
                    SemesterId = sectionDto.SemesterId,
                    StageId = sectionDto.StageId,
                    GradeId = sectionDto.GradeId,
                    SectionId = sectionDto.SectionId,
                    SeatNumber = sectionDto.SeatNumber,
                    EnrollmentDate = sectionDto.EnrollmentDate,
                    IsActive = sectionDto.IsActive,
                    CreatedBy = userId,
                    CreatedAt = DateTime.UtcNow
                };
                _context.StudentSections.Add(studentSection);
            }
        }

        await _context.SaveChangesAsync(cancellationToken);
        return student.Id;
    }

    public async Task<bool> DeleteAsync(int id, string deletedBy, CancellationToken cancellationToken = default)
    {
        var student = await _context.Students
            .Include(s => s.User)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

        if (student == null)
            return false;

        student.IsDeleted = true;
        student.DeletedBy = deletedBy;
        student.DeletedAt = DateTime.UtcNow;

        // Soft delete user account
        student.User.IsDeleted = true;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<List<StudentLookupDto>> GetLookupAsync(CancellationToken cancellationToken = default)
    {
        var students = await _context.Students
            .Where(s => !s.IsDeleted)
            .OrderBy(s => s.FirstName)
            .ThenBy(s => s.SecondName)
            .ToListAsync(cancellationToken);

        return students.Select(s => new StudentLookupDto
        {
            Id = s.Id,
            StudentNumber = s.StudentNumber,
            FullName = $"{s.FirstName} {s.SecondName} {s.ThirdName} {s.FourthName}".Trim()
        }).ToList();
    }

    public async Task<List<StudentListItemDto>> GetBySectionAndSemesterAsync(int sectionId, int semesterId, CancellationToken cancellationToken = default)
    {
        var students = await _context.Students
            .Include(s => s.User)
            .Include(s => s.Gender)
            .Include(s => s.StudentSections)
                .ThenInclude(ss => ss.Grade)
                    .ThenInclude(g => g.School)
            .Include(s => s.StudentSections)
                .ThenInclude(ss => ss.Section)
            .Where(s => !s.IsDeleted && 
                s.StudentSections.Any(ss => 
                    ss.SectionId == sectionId && 
                    ss.SemesterId == semesterId && 
                    ss.IsActive && 
                    !ss.IsDeleted))
            .OrderBy(s => s.FirstName)
            .ThenBy(s => s.SecondName)
            .ToListAsync(cancellationToken);

        // Get attendance counts for all students in this section and semester
        var studentIds = students.Select(s => s.Id).ToList();
        var attendanceCounts = await _context.AttendanceDetails
            .Include(d => d.AttendanceHeader)
            .Where(d => d.AttendanceHeader.SectionId == sectionId &&
                d.AttendanceHeader.SemesterId == semesterId &&
                studentIds.Contains(d.StudentId) &&
                !d.IsDeleted &&
                !d.AttendanceHeader.IsDeleted)
            .GroupBy(d => d.StudentId)
            .Select(g => new { StudentId = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        var attendanceCountDict = attendanceCounts.ToDictionary(ac => ac.StudentId, ac => ac.Count);

        return students.Select(s =>
        {
            var activeSection = s.StudentSections.FirstOrDefault(ss => 
                ss.SectionId == sectionId && 
                ss.SemesterId == semesterId && 
                ss.IsActive && 
                !ss.IsDeleted);
            
            var school = activeSection?.Grade?.School;
            var schoolName = school?.SchoolName;
            var schoolNameAr = school?.NameAr;
            var schoolNameEn = school?.NameEn;
            var gradeNameAr = activeSection?.Grade?.NameAr;
            var gradeNameEn = activeSection?.Grade?.NameEn;
            var sectionNameAr = activeSection?.Section?.NameAr;
            var sectionNameEn = activeSection?.Section?.NameEn;
            
            return new StudentListItemDto
            {
                Id = s.Id,
                StudentNumber = s.StudentNumber,
                FullName = $"{s.FirstName} {s.SecondName} {s.ThirdName} {s.FourthName}".Trim(),
                Email = s.User.Email,
                PhoneNumber = s.User.PhoneNumber,
                NationalId = s.NationalId,
                GenderNameAr = s.Gender?.NameAr,
                GenderNameEn = s.Gender?.NameEn,
                GenderName = _languageService.GetLocalizedName(s.Gender?.NameAr, s.Gender?.NameEn),
                SchoolName = schoolName,
                SchoolNameLocalized = !string.IsNullOrWhiteSpace(schoolNameAr) || !string.IsNullOrWhiteSpace(schoolNameEn) 
                    ? _languageService.GetLocalizedName(schoolNameAr, schoolNameEn) 
                    : schoolName,
                GradeNameAr = gradeNameAr,
                GradeNameEn = gradeNameEn,
                GradeName = _languageService.GetLocalizedName(gradeNameAr, gradeNameEn),
                SectionNameAr = sectionNameAr,
                SectionNameEn = sectionNameEn,
                SectionName = _languageService.GetLocalizedName(sectionNameAr, sectionNameEn),
                EnrollmentDate = activeSection?.EnrollmentDate,
                PhotoUrl = s.PhotoUrl,
                IsActive = !s.IsDeleted,
                AttendanceCount = attendanceCountDict.GetValueOrDefault(s.Id, 0)
            };
        }).ToList();
    }

    public async Task<string> UploadPhotoAsync(int studentId, Stream photoStream, string fileName, CancellationToken cancellationToken = default)
    {
        var student = await _context.Students.FindAsync(new object[] { studentId }, cancellationToken);
        if (student == null)
            throw new InvalidOperationException("Student not found");

        // Create uploads directory if it doesn't exist
        var uploadsPath = Path.Combine(_environment.WebRootPath, "uploads", "students");
        if (!Directory.Exists(uploadsPath))
            Directory.CreateDirectory(uploadsPath);

        // Generate unique filename
        var extension = Path.GetExtension(fileName);
        var uniqueFileName = $"{studentId}_{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(uploadsPath, uniqueFileName);

        // Save file
        using (var fileStream = new FileStream(filePath, FileMode.Create))
        {
            await photoStream.CopyToAsync(fileStream, cancellationToken);
        }

        // Update student photo URL
        var photoUrl = $"/uploads/students/{uniqueFileName}";
        student.PhotoUrl = photoUrl;
        await _context.SaveChangesAsync(cancellationToken);

        return photoUrl;
    }

    public async Task<List<LookupDto>> GetGendersAsync(CancellationToken cancellationToken = default)
    {
        return await GetLookupsByTypeAsync("Gender", cancellationToken);
    }

    public async Task<List<LookupDto>> GetNationalitiesAsync(CancellationToken cancellationToken = default)
    {
        return await GetLookupsByTypeAsync("Nationality", cancellationToken);
    }

    public async Task<List<LookupDto>> GetReligionsAsync(CancellationToken cancellationToken = default)
    {
        return await GetLookupsByTypeAsync("Religion", cancellationToken);
    }

    public async Task<List<LookupDto>> GetStudentResidencesAsync(CancellationToken cancellationToken = default)
    {
        return await GetLookupsByTypeAsync("StudentResidence", cancellationToken);
    }

    public async Task<List<LookupDto>> GetSchoolsLookupAsync(CancellationToken cancellationToken = default)
    {
        var schools = await _context.Schools
            .Where(s => !s.IsDeleted)
            .OrderBy(s => s.SchoolName)
            .ToListAsync(cancellationToken);

        return schools.Select(s => new LookupDto
        {
            Id = s.Id,
            Code = s.SchoolNumber,
            NameAr = !string.IsNullOrWhiteSpace(s.NameAr) ? s.NameAr : s.SchoolName,
            NameEn = !string.IsNullOrWhiteSpace(s.NameEn) ? s.NameEn : s.SchoolName,
            Name = !string.IsNullOrWhiteSpace(s.NameAr) || !string.IsNullOrWhiteSpace(s.NameEn)
                ? _languageService.GetLocalizedName(s.NameAr, s.NameEn)
                : s.SchoolName,
            SortOrder = 0
        }).ToList();
    }

    public async Task<List<LookupDto>> GetAcademicYearsLookupAsync(CancellationToken cancellationToken = default)
    {
        var years = await _context.AcademicYears
            .OrderByDescending(y => y.StartDate)
            .ToListAsync(cancellationToken);

        return years.Select(y => new LookupDto
        {
            Id = y.Id,
            Code = y.Name,
            NameAr = y.Name,
            NameEn = y.Name,
            Name = y.Name, // Academic year names are typically same in both languages
            SortOrder = 0
        }).ToList();
    }

    public async Task<List<LookupDto>> GetSemestersByAcademicYearAsync(int academicYearId, CancellationToken cancellationToken = default)
    {
        var semesters = await _context.Semesters
            .Where(s => s.AcademicYearId == academicYearId)
            .OrderBy(s => s.StartDate)
            .ToListAsync(cancellationToken);

        return semesters.Select(s => new LookupDto
        {
            Id = s.Id,
            Code = s.Name,
            NameAr = s.Name,
            NameEn = s.Name,
            SortOrder = 0
        }).ToList();
    }

    public async Task<List<LookupDto>> GetStagesLookupAsync(CancellationToken cancellationToken = default)
    {
        var stages = await _context.EducationalStages
            .Where(s => !s.IsDeleted)
            .OrderBy(s => s.NameAr)
            .ToListAsync(cancellationToken);

        return stages.Select(s => new LookupDto
        {
            Id = s.Id,
            Code = s.NameAr,
            NameAr = s.NameAr,
            NameEn = s.NameEn,
            Name = _languageService.GetLocalizedName(s.NameAr, s.NameEn),
            SortOrder = 0
        }).ToList();
    }

    public async Task<List<LookupDto>> GetGradesLookupByStageAsync(int stageId, CancellationToken cancellationToken = default)
    {
        var grades = await _context.Grades
            .Where(g => g.StageId == stageId && !g.IsDeleted)
            .OrderBy(g => g.SortOrder)
            .ThenBy(g => g.Level)
            .ToListAsync(cancellationToken);

        return grades.Select(g => new LookupDto
        {
            Id = g.Id,
            Code = g.NameAr,
            NameAr = g.NameAr,
            NameEn = g.NameEn,
            Name = _languageService.GetLocalizedName(g.NameAr, g.NameEn),
            SortOrder = g.SortOrder
        }).ToList();
    }

    public async Task<List<LookupDto>> GetSectionsLookupByGradeAsync(int gradeId, CancellationToken cancellationToken = default)
    {
        var sections = await _context.Sections
            .Where(c => c.GradeId == gradeId && !c.IsDeleted)
            .OrderBy(c => c.NameAr)
            .ToListAsync(cancellationToken);

        return sections.Select(c => new LookupDto
        {
            Id = c.Id,
            Code = c.NameAr,
            NameAr = c.NameAr,
            NameEn = c.NameEn,
            Name = _languageService.GetLocalizedName(c.NameAr, c.NameEn),
            SortOrder = 0
        }).ToList();
    }

    private async Task<List<LookupDto>> GetLookupsByTypeAsync(string type, CancellationToken cancellationToken)
    {
        var lookups = await _context.Lookups
            .Where(l => l.Type == type && l.IsActive && !l.IsDeleted)
            .OrderBy(l => l.SortOrder)
            .ThenBy(l => l.NameAr)
            .ToListAsync(cancellationToken);

        var dtos = _mapper.Map<List<LookupDto>>(lookups);
        foreach (var dto in dtos)
        {
            dto.Name = _languageService.GetLocalizedName(dto.NameAr, dto.NameEn);
        }
        return dtos;
    }

    private System.Linq.Expressions.Expression<Func<Student, object>> GetSortExpression(string sortBy)
    {
        return sortBy.ToLower() switch
        {
            "studentnumber" => s => s.StudentNumber,
            "firstname" => s => s.FirstName,
            "nationalid" => s => s.NationalId,
            "enrollmentdate" => s => s.StudentSections.OrderByDescending(ss => ss.EnrollmentDate).FirstOrDefault() != null 
                ? s.StudentSections.OrderByDescending(ss => ss.EnrollmentDate).FirstOrDefault()!.EnrollmentDate 
                : DateTime.MinValue,
            _ => s => s.CreatedAt
        };
    }

}
