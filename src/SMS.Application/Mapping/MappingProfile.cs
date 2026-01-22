using AutoMapper;
using SMS.Application.DTOs.Auth;
using SMS.Application.DTOs.Grades;
using SMS.Application.DTOs.Classes;
using SMS.Application.DTOs.Subjects;
using SMS.Application.DTOs.Teachers;
using SMS.Application.DTOs.Students;
using SMS.Application.DTOs.Attendance;
using SMS.Application.DTOs.Homework;
using SMS.Application.DTOs.Exams;
using SMS.Application.DTOs.Schools;
using SMS.Application.DTOs.AcademicYears;
using SMS.Application.DTOs.EducationalStages;
using SMS.Application.DTOs.Units;
using SMS.Application.DTOs.Lessons;
using SMS.Application.DTOs.Fees;
using SMS.Domain.Entities;

namespace SMS.Application.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // User mapping
        CreateMap<ApplicationUser, UserInfoDto>()
            .ForMember(d => d.FullName, opt => opt.MapFrom(s => s.FullName))
            .ForMember(d => d.StudentId, opt => opt.MapFrom(s => s.Student != null ? s.Student.Id : (int?)null))
            .ForMember(d => d.TeacherId, opt => opt.MapFrom(s => s.Teacher != null ? s.Teacher.Id : (int?)null));

        // School Info mapping
        CreateMap<School, SchoolInfoDto>()
            .ForMember(d => d.EstablishmentDate, opt => opt.MapFrom(s => s.EstablishmentDate.HasValue ? s.EstablishmentDate.Value.ToString("yyyy-MM-dd") : null));
        CreateMap<CreateSchoolInfoDto, School>()
            .ForMember(d => d.EstablishmentDate, opt => opt.MapFrom(s => !string.IsNullOrEmpty(s.EstablishmentDate) ? DateTime.Parse(s.EstablishmentDate) : (DateTime?)null));
        CreateMap<UpdateSchoolInfoDto, School>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        // Grade mapping
        CreateMap<Grade, GradeDto>()
            .ForMember(d => d.SchoolName, opt => opt.MapFrom(s => s.School.NameEn));
        CreateMap<Grade, GradeLookupDto>();
        CreateMap<CreateGradeDto, Grade>();
        CreateMap<UpdateGradeDto, Grade>();

        // Section mapping (Class renamed to Section)
        CreateMap<Section, ClassDto>()
            .ForMember(d => d.GradeName, opt => opt.MapFrom(s => s.Grade.NameEn))
            .ForMember(d => d.CurrentEnrollment, opt => opt.MapFrom(s => s.Enrollments.Count(e => e.IsActive && !e.IsDeleted)));
        CreateMap<CreateClassDto, Section>();
        CreateMap<UpdateClassDto, Section>();

        // Subject mapping
        CreateMap<Subject, SubjectListDto>();
        CreateMap<Subject, SubjectDetailsDto>();
        CreateMap<Subject, SubjectDto>();
        CreateMap<Subject, SubjectLookupDto>();
        CreateMap<CreateSubjectDto, Subject>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.CreatedAt, opt => opt.Ignore())
            .ForMember(d => d.CreatedBy, opt => opt.Ignore())
            .ForMember(d => d.ModifiedAt, opt => opt.Ignore())
            .ForMember(d => d.ModifiedBy, opt => opt.Ignore())
            .ForMember(d => d.IsDeleted, opt => opt.Ignore())
            .ForMember(d => d.DeletedAt, opt => opt.Ignore())
            .ForMember(d => d.DeletedBy, opt => opt.Ignore())
            .ForMember(d => d.CreatedDate, opt => opt.Ignore())
            .ForMember(d => d.TeacherAssignments, opt => opt.Ignore())
            .ForMember(d => d.Homeworks, opt => opt.Ignore())
            .ForMember(d => d.Exams, opt => opt.Ignore());
        CreateMap<UpdateSubjectDto, Subject>()
            .ForMember(d => d.CreatedAt, opt => opt.Ignore())
            .ForMember(d => d.CreatedBy, opt => opt.Ignore())
            .ForMember(d => d.ModifiedAt, opt => opt.Ignore())
            .ForMember(d => d.ModifiedBy, opt => opt.Ignore())
            .ForMember(d => d.IsDeleted, opt => opt.Ignore())
            .ForMember(d => d.DeletedAt, opt => opt.Ignore())
            .ForMember(d => d.DeletedBy, opt => opt.Ignore())
            .ForMember(d => d.CreatedDate, opt => opt.Ignore())
            .ForMember(d => d.TeacherAssignments, opt => opt.Ignore())
            .ForMember(d => d.Homeworks, opt => opt.Ignore())
            .ForMember(d => d.Exams, opt => opt.Ignore());

        // Teacher mapping
        CreateMap<Teacher, TeacherDto>()
            .ForMember(d => d.FullName, opt => opt.MapFrom(s => s.User.FullName))
            .ForMember(d => d.Email, opt => opt.MapFrom(s => s.User.Email))
            .ForMember(d => d.PhoneNumber, opt => opt.MapFrom(s => s.User.PhoneNumber));

        CreateMap<TeacherAssignment, TeacherAssignmentDto>()
            .ForMember(d => d.TeacherName, opt => opt.MapFrom(s => s.Teacher.User.FullName))
            .ForMember(d => d.ClassName, opt => opt.MapFrom(s => s.Section.NameEn))
            .ForMember(d => d.SubjectName, opt => opt.MapFrom(s => s.Subject.NameEn));
        CreateMap<CreateTeacherAssignmentDto, TeacherAssignment>();

        // Student mapping
        CreateMap<Student, StudentDto>()
            .ForMember(d => d.FullName, opt => opt.MapFrom(s => s.User.FullName))
            .ForMember(d => d.Email, opt => opt.MapFrom(s => s.User.Email))
            .ForMember(d => d.PhoneNumber, opt => opt.MapFrom(s => s.User.PhoneNumber));

        CreateMap<Student, StudentListItemDto>()
            .ForMember(d => d.FullName, opt => opt.MapFrom(s => $"{s.FirstName} {s.SecondName} {s.ThirdName} {s.FourthName}".Trim()))
            .ForMember(d => d.Email, opt => opt.MapFrom(s => s.User.Email))
            .ForMember(d => d.PhoneNumber, opt => opt.MapFrom(s => s.User.PhoneNumber))
            .ForMember(d => d.GenderNameAr, opt => opt.MapFrom(s => s.Gender != null ? s.Gender.NameAr : null))
            .ForMember(d => d.GenderNameEn, opt => opt.MapFrom(s => s.Gender != null ? s.Gender.NameEn : null))
            // Localized value is set in services using ILanguageService
            .ForMember(d => d.GenderName, opt => opt.MapFrom(s => s.Gender != null ? s.Gender.NameAr : null))
            .ForMember(d => d.IsActive, opt => opt.MapFrom(s => !s.IsDeleted));

        CreateMap<Student, StudentLookupDto>()
            .ForMember(d => d.FullName, opt => opt.MapFrom(s => $"{s.FirstName} {s.SecondName} {s.ThirdName} {s.FourthName}".Trim()));

        // StudentSection mapping
        CreateMap<StudentSection, StudentSectionDto>()
            .ForMember(d => d.SchoolName, opt => opt.MapFrom(s => s.Grade != null && s.Grade.School != null ? s.Grade.School.SchoolName : null))
            .ForMember(d => d.AcademicYearName, opt => opt.MapFrom(s => s.AcademicYear != null ? s.AcademicYear.Name : null))
            .ForMember(d => d.SemesterName, opt => opt.MapFrom(s => s.Semester != null ? s.Semester.Name : null))
            .ForMember(d => d.StageNameAr, opt => opt.MapFrom(s => s.Stage != null ? s.Stage.NameAr : null))
            .ForMember(d => d.StageNameEn, opt => opt.MapFrom(s => s.Stage != null ? s.Stage.NameEn : null))
            .ForMember(d => d.GradeNameAr, opt => opt.MapFrom(s => s.Grade != null ? s.Grade.NameAr : null))
            .ForMember(d => d.GradeNameEn, opt => opt.MapFrom(s => s.Grade != null ? s.Grade.NameEn : null))
            .ForMember(d => d.SectionNameAr, opt => opt.MapFrom(s => s.Section != null ? s.Section.NameAr : null))
            .ForMember(d => d.SectionNameEn, opt => opt.MapFrom(s => s.Section != null ? s.Section.NameEn : null));

        CreateMap<StudentSectionUpsertDto, StudentSection>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.CreatedAt, opt => opt.Ignore())
            .ForMember(d => d.CreatedBy, opt => opt.Ignore())
            .ForMember(d => d.ModifiedAt, opt => opt.Ignore())
            .ForMember(d => d.ModifiedBy, opt => opt.Ignore())
            .ForMember(d => d.IsDeleted, opt => opt.Ignore())
            .ForMember(d => d.DeletedAt, opt => opt.Ignore())
            .ForMember(d => d.DeletedBy, opt => opt.Ignore())
            .ForMember(d => d.Student, opt => opt.Ignore())
            .ForMember(d => d.AcademicYear, opt => opt.Ignore())
            .ForMember(d => d.Semester, opt => opt.Ignore())
            .ForMember(d => d.Stage, opt => opt.Ignore())
            .ForMember(d => d.Grade, opt => opt.Ignore())
            .ForMember(d => d.Section, opt => opt.Ignore());

        CreateMap<Lookup, DTOs.Students.LookupDto>();

        CreateMap<Enrollment, EnrollmentDto>()
            .ForMember(d => d.StudentName, opt => opt.MapFrom(s => s.Student.User.FullName))
            .ForMember(d => d.ClassName, opt => opt.MapFrom(s => s.Section.NameEn));
        CreateMap<CreateEnrollmentDto, Enrollment>();

        // Attendance mapping
        CreateMap<AttendanceHeader, AttendanceHeaderDto>()
            .ForMember(d => d.ClassName, opt => opt.MapFrom(s => s.Section.NameEn))
            .ForMember(d => d.TeacherName, opt => opt.MapFrom(s => s.Teacher != null ? s.Teacher.User.FullName : null))
            .ForMember(d => d.Details, opt => opt.MapFrom(s => s.AttendanceDetails));

        CreateMap<AttendanceDetail, AttendanceDetailDto>()
            .ForMember(d => d.StudentName, opt => opt.MapFrom(s => s.Student.User.FullName));

        CreateMap<CreateAttendanceDto, AttendanceHeader>();
        CreateMap<CreateAttendanceDetailDto, AttendanceDetail>();

        // Homework mapping
        CreateMap<Homework, HomeworkDto>()
            .ForMember(d => d.SubjectName, opt => opt.MapFrom(s => s.Subject.NameEn))
            .ForMember(d => d.ClassName, opt => opt.MapFrom(s => s.Section.NameEn))
            .ForMember(d => d.TeacherName, opt => opt.MapFrom(s => s.Teacher.User.FullName))
            .ForMember(d => d.TotalSubmissions, opt => opt.MapFrom(s => s.Submissions.Count));

        CreateMap<CreateHomeworkDto, Homework>()
            .ForMember(d => d.AssignedDate, opt => opt.MapFrom(s => DateTime.UtcNow));

        CreateMap<HomeworkSubmission, HomeworkSubmissionDto>()
            .ForMember(d => d.HomeworkTitle, opt => opt.MapFrom(s => s.Homework.Title))
            .ForMember(d => d.StudentName, opt => opt.MapFrom(s => s.Student.User.FullName));

        // Exam mapping - Note: Exam module uses manual mapping in ExamService
        // Old mappings removed as Exam entity structure has changed to support many-to-many with sections
        
        CreateMap<ExamResult, ExamResultDto>()
            .ForMember(d => d.ExamTitle, opt => opt.MapFrom(s => s.Exam.Title))
            .ForMember(d => d.StudentName, opt => opt.MapFrom(s => s.Student.User.FullName));

        CreateMap<CreateExamResultDto, ExamResult>()
            .ForMember(d => d.RecordedAt, opt => opt.MapFrom(s => DateTime.UtcNow));

        // Academic year mapping
        CreateMap<AcademicYear, AcademicYearListDto>()
            .ForMember(d => d.SemestersCount, opt => opt.MapFrom(s => s.Semesters.Count));

        CreateMap<AcademicYear, AcademicYearDetailsDto>();
        CreateMap<Semester, SemesterDto>().ReverseMap();
        CreateMap<AcademicYearAddEditDto, AcademicYear>()
            .ForMember(d => d.Id, opt => opt.Condition(src => src.Id.HasValue && src.Id.Value > 0));

        // Educational Stage mapping
        CreateMap<EducationalStage, EducationalStageListDto>()
            .ForMember(d => d.AcademicYearName, opt => opt.MapFrom(s => s.AcademicYear.Name))
            .ForMember(d => d.GradeNumbers, opt => opt.MapFrom(s => s.Grades.Select(g => g.GradeNumber).ToList()));

        CreateMap<EducationalStage, EducationalStageDetailsDto>()
            .ForMember(d => d.AcademicYearName, opt => opt.MapFrom(s => s.AcademicYear.Name));

        CreateMap<EducationalStage, EducationalStageLookupDto>();

        CreateMap<EducationalStageGrade, EducationalStageGradeDto>();
        CreateMap<EducationalStageWorkingDay, EducationalStageWorkingDayDto>();
        CreateMap<EducationalStageBreak, EducationalStageBreakDto>();
        CreateMap<EducationalStageTimetable, EducationalStageTimetableDto>();

        CreateMap<AcademicYear, AcademicYearLookupDto>()
            .ForMember(d => d.Name, opt => opt.MapFrom(s => s.Name));

        // Unit mapping
        CreateMap<Unit, UnitDto>();
        CreateMap<UnitUpsertDto, Unit>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.CreatedAt, opt => opt.Ignore())
            .ForMember(d => d.CreatedBy, opt => opt.Ignore())
            .ForMember(d => d.ModifiedAt, opt => opt.Ignore())
            .ForMember(d => d.ModifiedBy, opt => opt.Ignore())
            .ForMember(d => d.IsDeleted, opt => opt.Ignore())
            .ForMember(d => d.DeletedAt, opt => opt.Ignore())
            .ForMember(d => d.DeletedBy, opt => opt.Ignore())
            .ForMember(d => d.Course, opt => opt.Ignore())
            .ForMember(d => d.Lessons, opt => opt.Ignore());

        // Lesson mapping
        CreateMap<Lesson, LessonDto>();
        CreateMap<LessonUpsertDto, Lesson>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.CreatedAt, opt => opt.Ignore())
            .ForMember(d => d.CreatedBy, opt => opt.Ignore())
            .ForMember(d => d.ModifiedAt, opt => opt.Ignore())
            .ForMember(d => d.ModifiedBy, opt => opt.Ignore())
            .ForMember(d => d.IsDeleted, opt => opt.Ignore())
            .ForMember(d => d.DeletedAt, opt => opt.Ignore())
            .ForMember(d => d.DeletedBy, opt => opt.Ignore())
            .ForMember(d => d.Unit, opt => opt.Ignore());

        // Fee mapping
        CreateMap<Fee, FeeListDto>();
        CreateMap<Fee, FeeDetailsDto>();
        CreateMap<Fee, FeeLookupDto>();
        CreateMap<CreateFeeDto, Fee>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.CreatedAt, opt => opt.Ignore())
            .ForMember(d => d.CreatedBy, opt => opt.Ignore())
            .ForMember(d => d.ModifiedAt, opt => opt.Ignore())
            .ForMember(d => d.ModifiedBy, opt => opt.Ignore())
            .ForMember(d => d.IsDeleted, opt => opt.Ignore())
            .ForMember(d => d.DeletedAt, opt => opt.Ignore())
            .ForMember(d => d.DeletedBy, opt => opt.Ignore());
        CreateMap<UpdateFeeDto, Fee>()
            .ForMember(d => d.CreatedAt, opt => opt.Ignore())
            .ForMember(d => d.CreatedBy, opt => opt.Ignore())
            .ForMember(d => d.ModifiedAt, opt => opt.Ignore())
            .ForMember(d => d.ModifiedBy, opt => opt.Ignore())
            .ForMember(d => d.IsDeleted, opt => opt.Ignore())
            .ForMember(d => d.DeletedAt, opt => opt.Ignore())
            .ForMember(d => d.DeletedBy, opt => opt.Ignore());

        // Fee Plan mapping
        CreateMap<FeePlan, FeePlanListDto>()
            .ForMember(d => d.StudentName, opt => opt.MapFrom(s => s.Student.User.FullName))
            .ForMember(d => d.StudentNumber, opt => opt.MapFrom(s => s.Student.StudentNumber))
            .ForMember(d => d.AcademicYearName, opt => opt.MapFrom(s => s.AcademicYear.Name));

        CreateMap<FeePlan, FeePlanDetailsDto>()
            .ForMember(d => d.StudentName, opt => opt.MapFrom(s => s.Student.User.FullName))
            .ForMember(d => d.StudentNumber, opt => opt.MapFrom(s => s.Student.StudentNumber))
            .ForMember(d => d.AcademicYearName, opt => opt.MapFrom(s => s.AcademicYear.Name))
            .ForMember(d => d.FeePlanItems, opt => opt.MapFrom(s => s.FeePlanItems))
            .ForMember(d => d.Installments, opt => opt.MapFrom(s => s.Installments));

        CreateMap<FeePlanItem, FeePlanItemDto>()
            .ForMember(d => d.FeeNameAr, opt => opt.MapFrom(s => s.Fee.NameAr))
            .ForMember(d => d.FeeNameEn, opt => opt.MapFrom(s => s.Fee.NameEn));

        CreateMap<FeePlanInstallment, FeePlanInstallmentDto>();

        CreateMap<CreateFeePlanDto, FeePlan>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.CreatedAt, opt => opt.Ignore())
            .ForMember(d => d.CreatedBy, opt => opt.Ignore())
            .ForMember(d => d.ModifiedAt, opt => opt.Ignore())
            .ForMember(d => d.ModifiedBy, opt => opt.Ignore())
            .ForMember(d => d.IsDeleted, opt => opt.Ignore())
            .ForMember(d => d.DeletedAt, opt => opt.Ignore())
            .ForMember(d => d.DeletedBy, opt => opt.Ignore())
            .ForMember(d => d.Student, opt => opt.Ignore())
            .ForMember(d => d.AcademicYear, opt => opt.Ignore())
            .ForMember(d => d.FeePlanItems, opt => opt.Ignore())
            .ForMember(d => d.Installments, opt => opt.Ignore())
            .ForMember(d => d.TotalAmount, opt => opt.Ignore())
            .ForMember(d => d.NetAmount, opt => opt.Ignore());

        CreateMap<UpdateFeePlanDto, FeePlan>()
            .ForMember(d => d.CreatedAt, opt => opt.Ignore())
            .ForMember(d => d.CreatedBy, opt => opt.Ignore())
            .ForMember(d => d.ModifiedAt, opt => opt.Ignore())
            .ForMember(d => d.ModifiedBy, opt => opt.Ignore())
            .ForMember(d => d.IsDeleted, opt => opt.Ignore())
            .ForMember(d => d.DeletedAt, opt => opt.Ignore())
            .ForMember(d => d.DeletedBy, opt => opt.Ignore())
            .ForMember(d => d.Student, opt => opt.Ignore())
            .ForMember(d => d.AcademicYear, opt => opt.Ignore())
            .ForMember(d => d.FeePlanItems, opt => opt.Ignore())
            .ForMember(d => d.Installments, opt => opt.Ignore())
            .ForMember(d => d.TotalAmount, opt => opt.Ignore())
            .ForMember(d => d.NetAmount, opt => opt.Ignore());

        // Payment mapping
        CreateMap<Payment, PaymentDto>()
            .ForMember(d => d.InstallmentNumber, opt => opt.MapFrom(s => s.FeePlanInstallment.Number))
            .ForMember(d => d.InstallmentDueDate, opt => opt.MapFrom(s => s.FeePlanInstallment.DueDate))
            .ForMember(d => d.InstallmentAmount, opt => opt.MapFrom(s => s.FeePlanInstallment.Amount));

        CreateMap<Payment, PaymentListDto>()
            .ForMember(d => d.InstallmentNumber, opt => opt.MapFrom(s => s.FeePlanInstallment.Number))
            .ForMember(d => d.StudentId, opt => opt.MapFrom(s => s.FeePlanInstallment.FeePlan.StudentId))
            .ForMember(d => d.StudentName, opt => opt.MapFrom(s => s.FeePlanInstallment.FeePlan.Student.User.FullName))
            .ForMember(d => d.StudentNumber, opt => opt.MapFrom(s => s.FeePlanInstallment.FeePlan.Student.StudentNumber))
            .ForMember(d => d.AcademicYearId, opt => opt.MapFrom(s => s.FeePlanInstallment.FeePlan.AcademicYearId))
            .ForMember(d => d.AcademicYearName, opt => opt.MapFrom(s => s.FeePlanInstallment.FeePlan.AcademicYear.Name));

        CreateMap<Payment, PaymentDetailsDto>()
            .ForMember(d => d.InstallmentNumber, opt => opt.MapFrom(s => s.FeePlanInstallment.Number))
            .ForMember(d => d.InstallmentDueDate, opt => opt.MapFrom(s => s.FeePlanInstallment.DueDate))
            .ForMember(d => d.InstallmentAmount, opt => opt.MapFrom(s => s.FeePlanInstallment.Amount))
            .ForMember(d => d.FeePlanId, opt => opt.MapFrom(s => s.FeePlanInstallment.FeePlanId))
            .ForMember(d => d.StudentId, opt => opt.MapFrom(s => s.FeePlanInstallment.FeePlan.StudentId))
            .ForMember(d => d.StudentName, opt => opt.MapFrom(s => s.FeePlanInstallment.FeePlan.Student.User.FullName))
            .ForMember(d => d.StudentNumber, opt => opt.MapFrom(s => s.FeePlanInstallment.FeePlan.Student.StudentNumber))
            .ForMember(d => d.AcademicYearId, opt => opt.MapFrom(s => s.FeePlanInstallment.FeePlan.AcademicYearId))
            .ForMember(d => d.AcademicYearName, opt => opt.MapFrom(s => s.FeePlanInstallment.FeePlan.AcademicYear.Name));

        CreateMap<CreatePaymentDto, Payment>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.CreatedAt, opt => opt.Ignore())
            .ForMember(d => d.CreatedBy, opt => opt.Ignore())
            .ForMember(d => d.ModifiedAt, opt => opt.Ignore())
            .ForMember(d => d.ModifiedBy, opt => opt.Ignore())
            .ForMember(d => d.IsDeleted, opt => opt.Ignore())
            .ForMember(d => d.DeletedAt, opt => opt.Ignore())
            .ForMember(d => d.DeletedBy, opt => opt.Ignore())
            .ForMember(d => d.FeePlanInstallment, opt => opt.Ignore());
    }
}


