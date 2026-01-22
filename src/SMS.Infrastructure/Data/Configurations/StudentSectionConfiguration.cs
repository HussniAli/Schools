using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMS.Domain.Entities;

namespace SMS.Infrastructure.Data.Configurations;

public class StudentSectionConfiguration : IEntityTypeConfiguration<StudentSection>
{
    public void Configure(EntityTypeBuilder<StudentSection> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.SeatNumber)
            .HasMaxLength(20);

        builder.HasOne(x => x.Student)
            .WithMany(x => x.StudentSections)
            .HasForeignKey(x => x.StudentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.AcademicYear)
            .WithMany()
            .HasForeignKey(x => x.AcademicYearId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Semester)
            .WithMany()
            .HasForeignKey(x => x.SemesterId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(x => x.Stage)
            .WithMany()
            .HasForeignKey(x => x.StageId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Grade)
            .WithMany()
            .HasForeignKey(x => x.GradeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Section)
            .WithMany()
            .HasForeignKey(x => x.SectionId)
            .OnDelete(DeleteBehavior.Restrict);

        // Index for active enrollments
        builder.HasIndex(x => new { x.StudentId, x.IsActive })
            .HasFilter("[IsActive] = 1 AND [IsDeleted] = 0");
    }
}
