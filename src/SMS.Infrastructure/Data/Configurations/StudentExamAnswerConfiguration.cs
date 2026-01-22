using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMS.Domain.Entities;

namespace SMS.Infrastructure.Data.Configurations;

public class StudentExamAnswerConfiguration : IEntityTypeConfiguration<StudentExamAnswer>
{
    public void Configure(EntityTypeBuilder<StudentExamAnswer> builder)
    {
        builder.ToTable("StudentExamAnswers");
        
        builder.HasKey(sea => sea.Id);
        
        builder.Property(sea => sea.AnswerText)
            .HasMaxLength(5000);
        
        builder.Property(sea => sea.QuestionMark)
            .IsRequired()
            .HasPrecision(5, 2);
        
        builder.Property(sea => sea.ObtainedMark)
            .IsRequired()
            .HasPrecision(5, 2)
            .HasDefaultValue(0);
        
        builder.Property(sea => sea.IsGraded)
            .IsRequired()
            .HasDefaultValue(false);
        
        builder.Property(sea => sea.GradingNotes)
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
        builder.HasOne(sea => sea.StudentExamAttempt)
            .WithMany(sea => sea.StudentExamAnswers)
            .HasForeignKey(sea => sea.StudentExamAttemptId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasOne(sea => sea.ExamQuestion)
            .WithMany(eq => eq.StudentExamAnswers)
            .HasForeignKey(sea => sea.ExamQuestionId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasOne(sea => sea.Question)
            .WithMany(q => q.StudentExamAnswers)
            .HasForeignKey(sea => sea.QuestionId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasOne(sea => sea.SelectedOption)
            .WithMany()
            .HasForeignKey(sea => sea.SelectedOptionId)
            .OnDelete(DeleteBehavior.SetNull);
        
        // Unique constraint: One answer per question per attempt
        builder.HasIndex(sea => new { sea.StudentExamAttemptId, sea.ExamQuestionId })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
        
        // Indexes
        builder.HasIndex(sea => sea.StudentExamAttemptId);
        builder.HasIndex(sea => sea.ExamQuestionId);
        builder.HasIndex(sea => sea.QuestionId);
        builder.HasIndex(sea => sea.SelectedOptionId);
        builder.HasIndex(sea => sea.IsGraded);
        builder.HasIndex(sea => sea.IsDeleted);
        
        // Query filter for soft delete
        builder.HasQueryFilter(sea => !sea.IsDeleted);
    }
}
