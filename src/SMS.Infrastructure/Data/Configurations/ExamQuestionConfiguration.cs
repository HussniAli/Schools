using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMS.Domain.Entities;

namespace SMS.Infrastructure.Data.Configurations;

public class ExamQuestionConfiguration : IEntityTypeConfiguration<ExamQuestion>
{
    public void Configure(EntityTypeBuilder<ExamQuestion> builder)
    {
        builder.ToTable("ExamQuestions");
        
        builder.HasKey(eq => eq.Id);
        
        builder.Property(eq => eq.QuestionMark)
            .IsRequired()
            .HasPrecision(5, 2);
        
        builder.Property(eq => eq.QuestionOrder)
            .IsRequired();
        
        builder.Property(eq => eq.IsRequired)
            .IsRequired()
            .HasDefaultValue(true);
        
        builder.Property(eq => eq.CreatedAt)
            .IsRequired();
        
        builder.Property(eq => eq.CreatedBy)
            .HasMaxLength(100);
        
        builder.Property(eq => eq.ModifiedBy)
            .HasMaxLength(100);
        
        builder.Property(eq => eq.DeletedBy)
            .HasMaxLength(100);
        
        builder.Property(eq => eq.IsDeleted)
            .HasDefaultValue(false);
        
        // Relationships
        builder.HasOne(eq => eq.Exam)
            .WithMany(e => e.ExamQuestions)
            .HasForeignKey(eq => eq.ExamId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasOne(eq => eq.Question)
            .WithMany(q => q.ExamQuestions)
            .HasForeignKey(eq => eq.QuestionId)
            .OnDelete(DeleteBehavior.Restrict);
        
        // Unique constraint: One question can appear once per exam
        builder.HasIndex(eq => new { eq.ExamId, eq.QuestionId })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
        
        // Indexes
        builder.HasIndex(eq => eq.ExamId);
        builder.HasIndex(eq => eq.QuestionId);
        builder.HasIndex(eq => eq.QuestionOrder);
        builder.HasIndex(eq => eq.IsDeleted);
        
        // Query filter for soft delete
        builder.HasQueryFilter(eq => !eq.IsDeleted);
    }
}
