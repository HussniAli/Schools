using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMS.Domain.Entities;

namespace SMS.Infrastructure.Data.Configurations;

public class ExamConfiguration : IEntityTypeConfiguration<Exam>
{
    public void Configure(EntityTypeBuilder<Exam> builder)
    {
        builder.ToTable("Exams");
        
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(e => e.ExamType)
            .IsRequired()
            .HasDefaultValue(0);
        
        builder.Property(e => e.Description)
            .HasMaxLength(1000);
        
        builder.Property(e => e.DurationMinutes)
            .IsRequired();
        
        builder.Property(e => e.StartDate)
            .IsRequired();
        
        builder.Property(e => e.EndDate)
            .IsRequired();
        
        builder.Property(e => e.IsPublished)
            .HasDefaultValue(false);
        
        builder.Property(e => e.CreatedAt)
            .IsRequired();
        
        builder.Property(e => e.CreatedBy)
            .HasMaxLength(100);
        
        builder.Property(e => e.ModifiedBy)
            .HasMaxLength(100);
        
        builder.Property(e => e.DeletedBy)
            .HasMaxLength(100);
        
        builder.Property(e => e.IsDeleted)
            .HasDefaultValue(false);
        
        // Relationships
        builder.HasOne(e => e.Course)
            .WithMany()
            .HasForeignKey(e => e.CourseId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasOne(e => e.AcademicYear)
            .WithMany()
            .HasForeignKey(e => e.AcademicYearId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasOne(e => e.Semester)
            .WithMany()
            .HasForeignKey(e => e.SemesterId)
            .OnDelete(DeleteBehavior.Restrict);
        
        // Indexes
        builder.HasIndex(e => e.CourseId);
        builder.HasIndex(e => e.AcademicYearId);
        builder.HasIndex(e => e.SemesterId);
        builder.HasIndex(e => e.StartDate);
        builder.HasIndex(e => e.IsPublished);
        builder.HasIndex(e => e.IsDeleted);
        builder.HasIndex(e => e.Title);
        builder.HasIndex(e => e.ExamType);
        
        // Query filter for soft delete
        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}
