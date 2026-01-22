using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMS.Domain.Entities;

namespace SMS.Infrastructure.Data.Configurations;

public class StudentExamAttemptConfiguration : IEntityTypeConfiguration<StudentExamAttempt>
{
    public void Configure(EntityTypeBuilder<StudentExamAttempt> builder)
    {
        builder.ToTable("StudentExamAttempts");
        
        builder.HasKey(sea => sea.Id);
        
        builder.Property(sea => sea.StartTime)
            .IsRequired();
        
        builder.Property(sea => sea.Status)
            .IsRequired()
            .HasConversion<int>()
            .HasDefaultValue(ExamStatus.Started);
        
        builder.Property(sea => sea.TotalMark)
            .IsRequired()
            .HasPrecision(10, 2)
            .HasDefaultValue(0);
        
        builder.Property(sea => sea.ObtainedMark)
            .IsRequired()
            .HasPrecision(10, 2)
            .HasDefaultValue(0);
        
        builder.Property(sea => sea.GradedBy)
            .HasMaxLength(100);
        
        builder.Property(sea => sea.Notes)
            .HasMaxLength(1000);
        
        builder.Property(sea => sea.CreatedAt)
            .IsRequired();
        
        builder.Property(sea => sea.CreatedBy)
            .HasMaxLength(100);
        
        builder.Property(sea => sea.ModifiedBy)
            .HasMaxLength(100);
        
        builder.Property(sea => sea.DeletedBy)
            .HasMaxLength(100);
        
        builder.Property(sea => sea.IsDeleted)
            .HasDefaultValue(false);
        
        // Relationships
        builder.HasOne(sea => sea.Exam)
            .WithMany(e => e.StudentExamAttempts)
            .HasForeignKey(sea => sea.ExamId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasOne(sea => sea.Student)
            .WithMany(s => s.StudentExamAttempts)
            .HasForeignKey(sea => sea.StudentId)
            .OnDelete(DeleteBehavior.Restrict);
        
        // Indexes
        builder.HasIndex(sea => sea.ExamId);
        builder.HasIndex(sea => sea.StudentId);
        builder.HasIndex(sea => new { sea.ExamId, sea.StudentId });
        builder.HasIndex(sea => sea.Status);
        builder.HasIndex(sea => sea.StartTime);
        builder.HasIndex(sea => sea.IsDeleted);
        
        // Query filter for soft delete
        builder.HasQueryFilter(sea => !sea.IsDeleted);
    }
}
