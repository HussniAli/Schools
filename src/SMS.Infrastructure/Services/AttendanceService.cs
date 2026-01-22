using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SMS.Application.DTOs.Attendance;
using SMS.Application.Interfaces;
using SMS.Domain.Entities;
using SMS.Domain.Enums;
using SMS.Infrastructure.Data;

namespace SMS.Infrastructure.Services;

public class AttendanceService : IAttendanceService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;

    public AttendanceService(ApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<AttendanceHeaderDto?> GetAttendanceAsync(int classId, DateTime date, CancellationToken cancellationToken = default)
    {
        var attendance = await _context.AttendanceHeaders
            .Include(a => a.Section)
            .Include(a => a.Semester)
            .Include(a => a.Teacher)
                .ThenInclude(t => t.User)
            .Include(a => a.AttendanceDetails)
                .ThenInclude(d => d.Student)
            .FirstOrDefaultAsync(a => a.SectionId == classId && 
                a.AttendanceDate.Date == date.Date && 
                !a.IsDeleted, 
                cancellationToken);

        if (attendance == null)
            return null;

        return new AttendanceHeaderDto
        {
            Id = attendance.Id,
            ClassId = attendance.SectionId,
            ClassName = attendance.Section?.NameAr ?? attendance.Section?.NameEn ?? string.Empty,
            SemesterId = attendance.SemesterId,
            SemesterName = attendance.Semester?.Name,
            AttendanceDate = attendance.AttendanceDate,
            TeacherId = attendance.TeacherId,
            TeacherName = attendance.Teacher != null 
                ? $"{attendance.Teacher.User?.FirstName} {attendance.Teacher.User?.LastName}".Trim()
                : null,
            Notes = attendance.Notes,
            Details = attendance.AttendanceDetails
                .Where(d => !d.IsDeleted)
                .Select(d => new AttendanceDetailDto
                {
                    Id = d.Id,
                    StudentId = d.StudentId,
                    StudentName = $"{d.Student.FirstName} {d.Student.SecondName} {d.Student.ThirdName} {d.Student.FourthName}".Trim(),
                    Status = d.Status,
                    Notes = d.Notes
                })
                .ToList()
        };
    }

    public async Task<List<AttendanceHeaderDto>> GetAttendanceByClassAsync(int classId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default)
    {
        var attendances = await _context.AttendanceHeaders
            .Include(a => a.Section)
            .Include(a => a.Semester)
            .Include(a => a.Teacher)
                .ThenInclude(t => t.User)
            .Include(a => a.AttendanceDetails)
                .ThenInclude(d => d.Student)
            .Where(a => a.SectionId == classId && 
                a.AttendanceDate >= fromDate.Date && 
                a.AttendanceDate <= toDate.Date && 
                !a.IsDeleted)
            .OrderByDescending(a => a.AttendanceDate)
            .ToListAsync(cancellationToken);

        return attendances.Select(a => new AttendanceHeaderDto
        {
            Id = a.Id,
            ClassId = a.SectionId,
            ClassName = a.Section?.NameAr ?? a.Section?.NameEn ?? string.Empty,
            SemesterId = a.SemesterId,
            SemesterName = a.Semester?.Name,
            AttendanceDate = a.AttendanceDate,
            TeacherId = a.TeacherId,
            TeacherName = a.Teacher != null 
                ? $"{a.Teacher.User?.FirstName} {a.Teacher.User?.LastName}".Trim()
                : null,
            Notes = a.Notes,
            Details = a.AttendanceDetails
                .Where(d => !d.IsDeleted)
                .Select(d => new AttendanceDetailDto
                {
                    Id = d.Id,
                    StudentId = d.StudentId,
                    StudentName = $"{d.Student.FirstName} {d.Student.SecondName} {d.Student.ThirdName} {d.Student.FourthName}".Trim(),
                    Status = d.Status,
                    Notes = d.Notes
                })
                .ToList()
        }).ToList();
    }

    public async Task<AttendanceHeaderDto> CreateAttendanceAsync(CreateAttendanceDto dto, string createdBy, CancellationToken cancellationToken = default)
    {
        // Check if attendance already exists for this class, semester and date
        var existingAttendance = await _context.AttendanceHeaders
            .FirstOrDefaultAsync(a => a.SectionId == dto.ClassId && 
                a.SemesterId == dto.SemesterId &&
                a.AttendanceDate.Date == dto.AttendanceDate.Date && 
                !a.IsDeleted, 
                cancellationToken);

        AttendanceHeader attendance;

        if (existingAttendance != null)
        {
            // Update existing attendance
            attendance = existingAttendance;
            attendance.SemesterId = dto.SemesterId;
            attendance.TeacherId = dto.TeacherId;
            attendance.Notes = dto.Notes;
            attendance.ModifiedBy = createdBy;
            attendance.ModifiedAt = DateTime.UtcNow;

            // Remove existing details
            var existingDetails = await _context.AttendanceDetails
                .Where(d => d.AttendanceHeaderId == attendance.Id && !d.IsDeleted)
                .ToListAsync(cancellationToken);

            foreach (var detail in existingDetails)
            {
                detail.IsDeleted = true;
                detail.DeletedBy = createdBy;
                detail.DeletedAt = DateTime.UtcNow;
            }
        }
        else
        {
            // Create new attendance
            attendance = new AttendanceHeader
            {
                SectionId = dto.ClassId,
                SemesterId = dto.SemesterId,
                AttendanceDate = dto.AttendanceDate,
                TeacherId = dto.TeacherId,
                Notes = dto.Notes,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };
            _context.AttendanceHeaders.Add(attendance);
        }

        await _context.SaveChangesAsync(cancellationToken);

        // Add attendance details
        foreach (var detailDto in dto.Details)
        {
            var detail = new AttendanceDetail
            {
                AttendanceHeaderId = attendance.Id,
                StudentId = detailDto.StudentId,
                Status = detailDto.Status,
                Notes = detailDto.Notes,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };
            _context.AttendanceDetails.Add(detail);
        }

        await _context.SaveChangesAsync(cancellationToken);

        // Reload with includes
        return await GetAttendanceAsync(dto.ClassId, dto.AttendanceDate, cancellationToken) 
            ?? throw new InvalidOperationException("Failed to create attendance");
    }

    public async Task<AttendanceHeaderDto> UpdateAttendanceAsync(int attendanceId, CreateAttendanceDto dto, string modifiedBy, CancellationToken cancellationToken = default)
    {
        var attendance = await _context.AttendanceHeaders
            .Include(a => a.AttendanceDetails)
            .FirstOrDefaultAsync(a => a.Id == attendanceId && !a.IsDeleted, cancellationToken);

        if (attendance == null)
            throw new InvalidOperationException("Attendance not found");

        attendance.SectionId = dto.ClassId;
        attendance.SemesterId = dto.SemesterId;
        attendance.AttendanceDate = dto.AttendanceDate;
        attendance.TeacherId = dto.TeacherId;
        attendance.Notes = dto.Notes;
        attendance.ModifiedBy = modifiedBy;
        attendance.ModifiedAt = DateTime.UtcNow;

        // Remove existing details
        var existingDetails = await _context.AttendanceDetails
            .Where(d => d.AttendanceHeaderId == attendance.Id && !d.IsDeleted)
            .ToListAsync(cancellationToken);

        foreach (var detail in existingDetails)
        {
            detail.IsDeleted = true;
            detail.DeletedBy = modifiedBy;
            detail.DeletedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync(cancellationToken);

        // Add new attendance details
        foreach (var detailDto in dto.Details)
        {
            var detail = new AttendanceDetail
            {
                AttendanceHeaderId = attendance.Id,
                StudentId = detailDto.StudentId,
                Status = detailDto.Status,
                Notes = detailDto.Notes,
                CreatedBy = modifiedBy,
                CreatedAt = DateTime.UtcNow
            };
            _context.AttendanceDetails.Add(detail);
        }

        await _context.SaveChangesAsync(cancellationToken);

        // Reload with includes
        return await GetAttendanceAsync(dto.ClassId, dto.AttendanceDate, cancellationToken) 
            ?? throw new InvalidOperationException("Failed to update attendance");
    }

    public async Task<List<StudentAttendanceStatisticsDto>> GetStudentAttendanceStatisticsAsync(int sectionId, int semesterId, CancellationToken cancellationToken = default)
    {
        // Get semester dates
        var semester = await _context.Semesters
            .Include(s => s.AcademicYear)
            .FirstOrDefaultAsync(s => s.Id == semesterId, cancellationToken);

        if (semester == null)
            return new List<StudentAttendanceStatisticsDto>();

        var fromDate = semester.StartDate;
        var toDate = semester.EndDate;

        // Get all attendance records for this section and semester
        var attendanceDetails = await _context.AttendanceDetails
            .Include(d => d.AttendanceHeader)
            .Include(d => d.Student)
            .Where(d => d.AttendanceHeader.SectionId == sectionId &&
                d.AttendanceHeader.SemesterId == semesterId &&
                d.AttendanceHeader.AttendanceDate >= fromDate &&
                d.AttendanceHeader.AttendanceDate <= toDate &&
                !d.IsDeleted &&
                !d.AttendanceHeader.IsDeleted)
            .ToListAsync(cancellationToken);

        // Get all students in the section for this semester
        var students = await _context.Students
            .Include(s => s.StudentSections)
            .Where(s => !s.IsDeleted &&
                s.StudentSections.Any(ss => ss.SectionId == sectionId &&
                    ss.SemesterId == semesterId &&
                    ss.IsActive &&
                    !ss.IsDeleted))
            .ToListAsync(cancellationToken);

        // Calculate statistics for each student
        var statistics = students.Select(student =>
        {
            var studentAttendance = attendanceDetails
                .Where(d => d.StudentId == student.Id)
                .ToList();

            return new StudentAttendanceStatisticsDto
            {
                StudentId = student.Id,
                StudentName = $"{student.FirstName} {student.SecondName} {student.ThirdName} {student.FourthName}".Trim(),
                StudentNumber = student.StudentNumber,
                AbsentCount = studentAttendance.Count(d => d.Status == AttendanceStatus.Absent),
                LateCount = studentAttendance.Count(d => d.Status == AttendanceStatus.Late),
                PresentCount = studentAttendance.Count(d => d.Status == AttendanceStatus.Present),
                ExcusedCount = studentAttendance.Count(d => d.Status == AttendanceStatus.Excused),
                TotalDays = studentAttendance.Count
            };
        }).ToList();

        return statistics;
    }
}
