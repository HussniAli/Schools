using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SMS.Domain.Entities;

namespace SMS.Infrastructure.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        // Migrate database
        await context.Database.MigrateAsync();

        // Seed roles
        await SeedRolesAsync(roleManager);

        // Seed admin user
        await SeedAdminUserAsync(userManager, roleManager);

        // Seed sample data
        await SeedSampleDataAsync(context, userManager, roleManager);
        
        // Seed lookup data
        await SeedLookupDataAsync(context);
    }

    private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        string[] roles = { "Admin", "Teacher", "Student" };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
    }

    private static async Task SeedAdminUserAsync(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        var adminEmail = "admin@sms.com";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);

        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FirstName = "System",
                LastName = "Admin",
                EmailConfirmed = true,
                PhoneNumber = "1234567890",
                CreatedAt = DateTime.UtcNow,
                PreferredLanguage = "en"
            };

            await userManager.CreateAsync(adminUser, "Admin@123");
            await userManager.AddToRoleAsync(adminUser, "Admin");
        }
    }

    private static async Task SeedSampleDataAsync(ApplicationDbContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        if (!await context.Schools.AnyAsync())
        {
            // Create a default school
            var school2 = new School
            {
                NameEn = "Main School",
                NameAr = "المدرسة الرئيسية",
                DescriptionEn = "Main educational institution",
                DescriptionAr = "المؤسسة التعليمية الرئيسية",
                Address = "123 Main St",
                Phone = "555-0100",
                Email = "info@mainschool.com",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
            context.Schools.Add(school2);
            await context.SaveChangesAsync();
        }

        // Create Academic Years
     

        // Create Academic Year 2025-2026
        var academicYear = await context.AcademicYears.FirstOrDefaultAsync(ay => ay.Name == "2025-2026");
        if (academicYear == null)
        {
            academicYear = new AcademicYear
            {
                Name = "2025-2026",
                StartDate = new DateTime(2025, 9, 1),
                EndDate = new DateTime(2026, 6, 30),
                IsCurrentYear = false,
                CreatedAt = DateTime.UtcNow
            };
            context.AcademicYears.Add(academicYear);
            await context.SaveChangesAsync();

            // Create Semesters for 2025-2026
            var semesters2025 = new List<Semester>
            {
                new Semester
                {
                    AcademicYearId = academicYear.Id,
                    Name = "First Semester",
                    StartDate = new DateTime(2025, 9, 1),
                    EndDate = new DateTime(2025, 12, 31),
                    CreatedAt = DateTime.UtcNow
                },
                new Semester
                {
                    AcademicYearId = academicYear.Id,
                    Name = "Second Semester",
                    StartDate = new DateTime(2026, 1, 1),
                    EndDate = new DateTime(2026, 6, 30),
                    CreatedAt = DateTime.UtcNow
                }
            };
            context.Semesters.AddRange(semesters2025);
            await context.SaveChangesAsync();
        }

        var academicYear2024 = await context.AcademicYears.FirstOrDefaultAsync(ay => ay.Name == "2024-2025");
        if (academicYear2024 == null)
        {
            academicYear2024 = new AcademicYear
            {
                Name = "2024-2025",
                StartDate = new DateTime(2024, 9, 1),
                EndDate = new DateTime(2025, 6, 30),
                IsCurrentYear = true,
                CreatedAt = DateTime.UtcNow
            };
            context.AcademicYears.Add(academicYear2024);
            await context.SaveChangesAsync();

            // Create Semesters for 2024-2025
            var semesters2024 = new List<Semester>
            {
                new Semester
                {
                    AcademicYearId = academicYear2024.Id,
                    Name = "First Semester",
                    StartDate = new DateTime(2024, 9, 1),
                    EndDate = new DateTime(2024, 12, 31),
                    CreatedAt = DateTime.UtcNow
                },
                new Semester
                {
                    AcademicYearId = academicYear2024.Id,
                    Name = "Second Semester",
                    StartDate = new DateTime(2025, 1, 1),
                    EndDate = new DateTime(2025, 6, 30),
                    CreatedAt = DateTime.UtcNow
                }
            };
            context.Semesters.AddRange(semesters2024);
            await context.SaveChangesAsync();
        }
        // Create Educational Stages
        var stages = await context.EducationalStages.ToListAsync();
        if (stages.Count == 0)
        {
            // Ensure academicYear is available
            if (academicYear == null)
            {
                academicYear = await context.AcademicYears.FirstAsync();
            }
            
            stages = new List<EducationalStage>
            {
                new EducationalStage
                {
                    AcademicYearId = academicYear.Id,
                    NameAr = "الابتدائي",
                    NameEn = "Elementary",
                    StageOrder = 1,
                    DayStart = TimeOnly.Parse("07:00"),
                    DayEnd = TimeOnly.Parse("12:00"),
                    PeriodCount = 6,
                    PeriodDurationMinutes = 45,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new EducationalStage
                {
                    AcademicYearId = academicYear.Id,
                    NameAr = "المتوسط",
                    NameEn = "Middle",
                    StageOrder = 2,
                    DayStart = TimeOnly.Parse("07:30"),
                    DayEnd = TimeOnly.Parse("13:00"),
                    PeriodCount = 7,
                    PeriodDurationMinutes = 45,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new EducationalStage
                {
                    AcademicYearId = academicYear.Id,
                    NameAr = "الثانوي",
                    NameEn = "High School",
                    StageOrder = 3,
                    DayStart = TimeOnly.Parse("07:00"),
                    DayEnd = TimeOnly.Parse("13:30"),
                    PeriodCount = 8,
                    PeriodDurationMinutes = 45,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                }
            };
            context.EducationalStages.AddRange(stages);
            await context.SaveChangesAsync();
        }

        // Ensure stages exist before creating grades
        if (stages.Count == 0)
        {
            // Reload stages if they were just created
            stages = await context.EducationalStages.ToListAsync();
        }

        // Create Grades and link to Stages
        var grades = await context.Grades.ToListAsync();
        if (grades.Count == 0)
        {
            var school3 = await context.Schools.FirstAsync();
            
            if (stages.Count == 0)
            {
                throw new InvalidOperationException("Educational stages must be created before grades. Please ensure stages are seeded first.");
            }
            
            var elementaryStage = stages.First(s => s.NameEn == "Elementary");
            var middleStage = stages.First(s => s.NameEn == "Middle");
            var highSchoolStage = stages.First(s => s.NameEn == "High School");

            grades = new List<Grade>
            {
                // Elementary Grades
                new Grade { NameEn = "Grade 1", NameAr = "الصف الأول", Level = 1, SchoolId = school3.Id, StageId = elementaryStage.Id, SortOrder = 1, IsActive = true, CreatedAt = DateTime.UtcNow },
                new Grade { NameEn = "Grade 2", NameAr = "الصف الثاني", Level = 2, SchoolId = school3.Id, StageId = elementaryStage.Id, SortOrder = 2, IsActive = true, CreatedAt = DateTime.UtcNow },
                new Grade { NameEn = "Grade 3", NameAr = "الصف الثالث", Level = 3, SchoolId = school3.Id, StageId = elementaryStage.Id, SortOrder = 3, IsActive = true, CreatedAt = DateTime.UtcNow },
                new Grade { NameEn = "Grade 4", NameAr = "الصف الرابع", Level = 4, SchoolId = school3.Id, StageId = elementaryStage.Id, SortOrder = 4, IsActive = true, CreatedAt = DateTime.UtcNow },
                new Grade { NameEn = "Grade 5", NameAr = "الصف الخامس", Level = 5, SchoolId = school3.Id, StageId = elementaryStage.Id, SortOrder = 5, IsActive = true, CreatedAt = DateTime.UtcNow },
                new Grade { NameEn = "Grade 6", NameAr = "الصف السادس", Level = 6, SchoolId = school3.Id, StageId = elementaryStage.Id, SortOrder = 6, IsActive = true, CreatedAt = DateTime.UtcNow },
                
                // Middle Grades
                new Grade { NameEn = "Grade 7", NameAr = "الصف السابع", Level = 7, SchoolId = school3.Id, StageId = middleStage.Id, SortOrder = 1, IsActive = true, CreatedAt = DateTime.UtcNow },
                new Grade { NameEn = "Grade 8", NameAr = "الصف الثامن", Level = 8, SchoolId = school3.Id, StageId = middleStage.Id, SortOrder = 2, IsActive = true, CreatedAt = DateTime.UtcNow },
                new Grade { NameEn = "Grade 9", NameAr = "الصف التاسع", Level = 9, SchoolId = school3.Id, StageId = middleStage.Id, SortOrder = 3, IsActive = true, CreatedAt = DateTime.UtcNow },
                
                // High School Grades
                new Grade { NameEn = "Grade 10", NameAr = "الصف العاشر", Level = 10, SchoolId = school3.Id, StageId = highSchoolStage.Id, SortOrder = 1, IsActive = true, CreatedAt = DateTime.UtcNow },
                new Grade { NameEn = "Grade 11", NameAr = "الصف الحادي عشر", Level = 11, SchoolId = school3.Id, StageId = highSchoolStage.Id, SortOrder = 2, IsActive = true, CreatedAt = DateTime.UtcNow },
                new Grade { NameEn = "Grade 12", NameAr = "الصف الثاني عشر", Level = 12, SchoolId = school3.Id, StageId = highSchoolStage.Id, SortOrder = 3, IsActive = true, CreatedAt = DateTime.UtcNow }
            };
            context.Grades.AddRange(grades);
            await context.SaveChangesAsync();
        }

        // Ensure grades exist for sections
        if (grades.Count == 0)
        {
            grades = await context.Grades.ToListAsync();
        }

        // Create Sections
        var sections = await context.Sections.ToListAsync();
        if (sections.Count == 0)
        {
            sections = new List<Section>();
            var sectionNames = new[] { "أ", "ب", "ج", "د" }; // Arabic section letters
            
            foreach (var grade in grades)
            {
                for (int i = 0; i < 2; i++) // Create 2 sections per grade
                {
                    var sectionNum = grade.Level;
                    var sectionLetter = sectionNames[i];
                    sections.Add(new Section
                    {
                        NameEn = $"Grade {grade.Level}-{sectionLetter}",
                        NameAr = $"الصف {grade.Level}-{sectionLetter}",
                        GradeId = grade.Id,
                        RoomNumber = grade.Level * 100 + i + 1,
                        MaxCapacity = 30,
                        BuildingName = grade.Level <= 6 ? "Building A" : grade.Level <= 9 ? "Building B" : "Building C",
                        FloorNumber = (grade.Level - 1) / 3 + 1,
                        CreatedAt = DateTime.UtcNow
                    });
                }
            }
            context.Sections.AddRange(sections);
            await context.SaveChangesAsync();
        }

        // Create Subjects
        var subjects = await context.Subjects.ToListAsync();
        if (subjects.Count == 0)
        {
            subjects = new List<Subject>
            {
                new Subject { NameEn = "Mathematics", NameAr = "الرياضيات", Code = "MATH", DescriptionEn = "Math subject", DescriptionAr = "مادة الرياضيات", CreatedAt = DateTime.UtcNow },
                new Subject { NameEn = "Science", NameAr = "العلوم", Code = "SCI", DescriptionEn = "Science subject", DescriptionAr = "مادة العلوم", CreatedAt = DateTime.UtcNow },
                new Subject { NameEn = "English", NameAr = "اللغة الإنجليزية", Code = "ENG", DescriptionEn = "English subject", DescriptionAr = "مادة اللغة الإنجليزية", CreatedAt = DateTime.UtcNow },
                new Subject { NameEn = "Arabic", NameAr = "اللغة العربية", Code = "AR", DescriptionEn = "Arabic subject", DescriptionAr = "مادة اللغة العربية", CreatedAt = DateTime.UtcNow },
                new Subject { NameEn = "Islamic Education", NameAr = "التربية الإسلامية", Code = "ISL", DescriptionEn = "Islamic Education subject", DescriptionAr = "مادة التربية الإسلامية", CreatedAt = DateTime.UtcNow },
                new Subject { NameEn = "Social Studies", NameAr = "الدراسات الاجتماعية", Code = "SOC", DescriptionEn = "Social Studies subject", DescriptionAr = "مادة الدراسات الاجتماعية", CreatedAt = DateTime.UtcNow }
            };
            context.Subjects.AddRange(subjects);
            await context.SaveChangesAsync();
        }

        // Create Teachers
        var existingTeachers = await context.Teachers.CountAsync();
        if (existingTeachers < 10)
        {
            var teachersToCreate = 10 - existingTeachers;
            var specializations = new[] { "Mathematics", "Science", "English", "Arabic", "Islamic Education", "Social Studies", "Physical Education", "Art", "Music", "Computer Science" };

            for (int i = 0; i < teachersToCreate; i++)
            {
                var teacherUser = new ApplicationUser
                {
                    UserName = $"teacher{i + 1}@sms.com",
                    Email = $"teacher{i + 1}@sms.com",
                    FirstName = $"Teacher{i + 1}",
                    LastName = $"Smith{i + 1}",
                    EmailConfirmed = true,
                    PhoneNumber = $"555-{1000 + i}",
                    CreatedAt = DateTime.UtcNow,
                    PreferredLanguage = "en"
                };
                await userManager.CreateAsync(teacherUser, "Teacher@123");
                await userManager.AddToRoleAsync(teacherUser, "Teacher");

                var teacher = new Teacher
                {
                    UserId = teacherUser.Id,
                    EmployeeNumber = $"TEA{(existingTeachers + i + 1):D3}",
                    Specialization = specializations[i % specializations.Length],
                    HireDate = DateTime.UtcNow.AddYears(-(i % 5 + 1)),
                    Qualifications = $"Bachelor's in {specializations[i % specializations.Length]}",
                    CreatedAt = DateTime.UtcNow
                };
                context.Teachers.Add(teacher);
            }
            await context.SaveChangesAsync();
        }

        // Create Students and add to Student Sections
        var existingStudents = await context.Students.CountAsync();
        
        // Ensure academicYear and school are available
        if (academicYear == null)
        {
            academicYear = await context.AcademicYears.FirstAsync();
        }
        var school = await context.Schools.FirstAsync();
        var firstSemester = await context.Semesters.FirstOrDefaultAsync(s => s.AcademicYearId == academicYear.Id);
        
        // Get all sections with their grade and stage relationships
        var allSections = await context.Sections
            .Include(s => s.Grade)
                .ThenInclude(g => g.Stage)
            .ToListAsync();
        
        if (existingStudents < 50)
        {
            var studentsToCreate = 50 - existingStudents;
            var studentSections = new List<StudentSection>();

            for (int i = 0; i < studentsToCreate; i++)
            {
                // Distribute students across different sections
                var section = allSections[i % allSections.Count];
                var grade = section.Grade;
                
                if (grade == null || grade.StageId == null)
                    continue; // Skip if section doesn't have valid grade/stage
                
                var stage = await context.EducationalStages.FirstOrDefaultAsync(s => s.Id == grade.StageId);
                if (stage == null)
                    continue;
                
                var studentUser = new ApplicationUser
                {
                    UserName = $"student{i + 1}@sms.com",
                    Email = $"student{i + 1}@sms.com",
                    FirstName = $"Student{i + 1}",
                    LastName = $"Johnson{i + 1}",
                    EmailConfirmed = true,
                    PhoneNumber = $"555-{2000 + i}",
                    CreatedAt = DateTime.UtcNow,
                    PreferredLanguage = "en"
                };
                await userManager.CreateAsync(studentUser, "Student@123");
                await userManager.AddToRoleAsync(studentUser, "Student");

                var student = new Student
                {
                    UserId = studentUser.Id,
                    StudentNumber = $"STU{(existingStudents + i + 1):D3}",
                    FirstName = $"Student{i + 1}",
                    NationalId = $"{(1000000000 + i)}",
                    BirthDate = DateTime.UtcNow.AddYears(-(10 + i % 8)),
                    CreatedAt = DateTime.UtcNow
                };
                context.Students.Add(student);
                await context.SaveChangesAsync(); // Save to get student ID

                // Add student to StudentSection with full relationship
                studentSections.Add(new StudentSection
                {
                    StudentId = student.Id,
                    SchoolId = school.Id,
                    AcademicYearId = academicYear.Id,
                    SemesterId = firstSemester?.Id,
                    StageId = stage.Id,
                    GradeId = grade.Id,
                    SectionId = section.Id,
                    SeatNumber = $"{(i % 30) + 1}", // Seat numbers 1-30
                    EnrollmentDate = DateTime.UtcNow,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                });
            }
            
            if (studentSections.Count > 0)
            {
                context.StudentSections.AddRange(studentSections);
                await context.SaveChangesAsync();
            }
        }
        
        // If students exist but don't have StudentSection records, add them
        var studentsWithoutSections = await context.Students
            .Where(s => !context.StudentSections.Any(ss => ss.StudentId == s.Id && ss.IsActive))
            .ToListAsync();
        
        if (studentsWithoutSections.Count > 0 && allSections.Count > 0)
        {
            var studentSections = new List<StudentSection>();
            
            for (int i = 0; i < studentsWithoutSections.Count; i++)
            {
                var student = studentsWithoutSections[i];
                var section = allSections[i % allSections.Count];
                var grade = section.Grade;
                
                if (grade == null || grade.StageId == null)
                    continue;
                
                var stage = await context.EducationalStages.FirstOrDefaultAsync(s => s.Id == grade.StageId);
                if (stage == null)
                    continue;
                
                studentSections.Add(new StudentSection
                {
                    StudentId = student.Id,
                    SchoolId = school.Id,
                    AcademicYearId = academicYear.Id,
                    SemesterId = firstSemester?.Id,
                    StageId = stage.Id,
                    GradeId = grade.Id,
                    SectionId = section.Id,
                    SeatNumber = $"{(i % 30) + 1}",
                    EnrollmentDate = DateTime.UtcNow,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                });
            }
            
            if (studentSections.Count > 0)
            {
                context.StudentSections.AddRange(studentSections);
                await context.SaveChangesAsync();
            }
        }

        // Create Courses, Units, and Lessons
        if (!await context.Courses.AnyAsync())
        {
            var allSubjects = await context.Subjects.ToListAsync();
            var allGrades = await context.Grades.Include(g => g.Stage).Where(g => g.StageId.HasValue).ToListAsync();
            
            if (allSubjects.Count > 0 && allGrades.Count > 0)
            {
                var courses = new List<Course>();
                
                // Create courses for each grade and subject combination
                foreach (var grade in allGrades)
                {
                    if (!grade.StageId.HasValue)
                        continue;
                    
                    foreach (var subject in allSubjects)
                    {
                        // Create course for this grade and subject
                        var course = new Course
                        {
                            EducationalStageId = grade.StageId.Value,
                            GradeId = grade.Id,
                            SubjectId = subject.Id,
                            BookNameAr = $"{subject.NameAr} - {grade.NameAr}",
                            BookNameEn = $"{subject.NameEn} - {grade.NameEn}",
                            EvaluationSystem = EvaluationSystem.Percentage,
                            BehavioralObjectives = BehavioralObjectives.Knowledge,
                            NumberOfSemesters = 2,
                            IsActive = true,
                            CreatedAt = DateTime.UtcNow
                        };
                        courses.Add(course);
                    }
                }
                
                context.Courses.AddRange(courses);
                await context.SaveChangesAsync();
                
                // Create Units for each course
                var units = new List<Unit>();
                foreach (var course in courses)
                {
                    // Create 4 units per course
                    for (int unitOrder = 1; unitOrder <= 4; unitOrder++)
                    {
                        var unit = new Unit
                        {
                            CourseId = course.Id,
                            NameAr = $"الوحدة {unitOrder} - {course.BookNameAr}",
                            NameEn = $"Unit {unitOrder} - {course.BookNameEn}",
                            Order = unitOrder,
                            IsActive = true,
                            CreatedAt = DateTime.UtcNow
                        };
                        units.Add(unit);
                    }
                }
                
                context.Units.AddRange(units);
                await context.SaveChangesAsync();
                
                // Create Lessons for each unit
                var lessons = new List<Lesson>();
                foreach (var unit in units)
                {
                    // Create 5 lessons per unit
                    for (int lessonOrder = 1; lessonOrder <= 5; lessonOrder++)
                    {
                        var lesson = new Lesson
                        {
                            UnitId = unit.Id,
                            NameAr = $"الدرس {lessonOrder} - {unit.NameAr}",
                            NameEn = $"Lesson {lessonOrder} - {unit.NameEn}",
                            Order = lessonOrder,
                            IsActive = true,
                            CreatedAt = DateTime.UtcNow
                        };
                        lessons.Add(lesson);
                    }
                }
                
                context.Lessons.AddRange(lessons);
                await context.SaveChangesAsync();
            }
        }

        // Assign Teachers to Sections and Subjects
        if (!await context.TeacherAssignments.AnyAsync())
        {
            var teachers = await context.Teachers.ToListAsync();
            var allSubjects = await context.Subjects.ToListAsync();
            var allSections2 = await context.Sections.Take(teachers.Count).ToListAsync();
            
            if (academicYear == null)
            {
                academicYear = await context.AcademicYears.FirstAsync();
            }

            for (int i = 0; i < Math.Min(teachers.Count, allSections2.Count); i++)
            {
                var subject = allSubjects[i % allSubjects.Count];
                var assignment = new TeacherAssignment
                {
                    TeacherId = teachers[i].Id,
                    SectionId = allSections2[i].Id,
                    SubjectId = subject.Id,
                    AcademicYear = academicYear.Name,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };
                context.TeacherAssignments.Add(assignment);
            }
            await context.SaveChangesAsync();
        }
    }

    private static async Task SeedLookupDataAsync(ApplicationDbContext context)
    {
        // Seed Gender (الجنس)
        if (!await context.Lookups.AnyAsync(l => l.Type == "Gender"))
        {
            var genders = new List<Lookup>
            {
                new Lookup
                {
                    Type = "Gender",
                    Code = "MALE",
                    NameEn = "Male",
                    NameAr = "ذكر",
                    SortOrder = 1,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Lookup
                {
                    Type = "Gender",
                    Code = "FEMALE",
                    NameEn = "Female",
                    NameAr = "أنثى",
                    SortOrder = 2,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                }
            };
            context.Lookups.AddRange(genders);
            await context.SaveChangesAsync();
        }

        // Seed Nationality (الجنسية)
        if (!await context.Lookups.AnyAsync(l => l.Type == "Nationality"))
        {
            var nationalities = new List<Lookup>
            {
                new Lookup
                {
                    Type = "Nationality",
                    Code = "SA",
                    NameEn = "Saudi Arabian",
                    NameAr = "سعودي",
                    SortOrder = 1,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Lookup
                {
                    Type = "Nationality",
                    Code = "EG",
                    NameEn = "Egyptian",
                    NameAr = "مصري",
                    SortOrder = 2,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Lookup
                {
                    Type = "Nationality",
                    Code = "SY",
                    NameEn = "Syrian",
                    NameAr = "سوري",
                    SortOrder = 3,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Lookup
                {
                    Type = "Nationality",
                    Code = "JO",
                    NameEn = "Jordanian",
                    NameAr = "أردني",
                    SortOrder = 4,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Lookup
                {
                    Type = "Nationality",
                    Code = "YE",
                    NameEn = "Yemeni",
                    NameAr = "يمني",
                    SortOrder = 5,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Lookup
                {
                    Type = "Nationality",
                    Code = "IQ",
                    NameEn = "Iraqi",
                    NameAr = "عراقي",
                    SortOrder = 6,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Lookup
                {
                    Type = "Nationality",
                    Code = "PK",
                    NameEn = "Pakistani",
                    NameAr = "باكستاني",
                    SortOrder = 7,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Lookup
                {
                    Type = "Nationality",
                    Code = "BD",
                    NameEn = "Bangladeshi",
                    NameAr = "بنغلاديشي",
                    SortOrder = 8,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Lookup
                {
                    Type = "Nationality",
                    Code = "IN",
                    NameEn = "Indian",
                    NameAr = "هندي",
                    SortOrder = 9,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Lookup
                {
                    Type = "Nationality",
                    Code = "PH",
                    NameEn = "Filipino",
                    NameAr = "فلبيني",
                    SortOrder = 10,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Lookup
                {
                    Type = "Nationality",
                    Code = "OTHER",
                    NameEn = "Other",
                    NameAr = "أخرى",
                    SortOrder = 99,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                }
            };
            context.Lookups.AddRange(nationalities);
            await context.SaveChangesAsync();
        }

        // Seed Religion (الديانة)
        if (!await context.Lookups.AnyAsync(l => l.Type == "Religion"))
        {
            var religions = new List<Lookup>
            {
                new Lookup
                {
                    Type = "Religion",
                    Code = "ISLAM",
                    NameEn = "Islam",
                    NameAr = "الإسلام",
                    SortOrder = 1,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Lookup
                {
                    Type = "Religion",
                    Code = "CHRISTIANITY",
                    NameEn = "Christianity",
                    NameAr = "المسيحية",
                    SortOrder = 2,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Lookup
                {
                    Type = "Religion",
                    Code = "JUDAISM",
                    NameEn = "Judaism",
                    NameAr = "اليهودية",
                    SortOrder = 3,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Lookup
                {
                    Type = "Religion",
                    Code = "OTHER",
                    NameEn = "Other",
                    NameAr = "أخرى",
                    SortOrder = 99,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                }
            };
            context.Lookups.AddRange(religions);
            await context.SaveChangesAsync();
        }
    }
}


