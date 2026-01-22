using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMS.Domain.Entities;

namespace SMS.Infrastructure.Data.Configurations;

public class QuestionConfiguration : IEntityTypeConfiguration<Question>
{
    public void Configure(EntityTypeBuilder<Question> builder)
    {
        builder.ToTable("Questions");
        
        builder.HasKey(q => q.Id);
        
        builder.Property(q => q.QuestionText)
            .IsRequired()
            .HasColumnType("nvarchar(max)"); // Use max to accommodate HTML content with base64 images
        
        builder.Property(q => q.QuestionType)
            .IsRequired()
            .HasConversion<int>();
        
        builder.Property(q => q.DefaultMark)
            .IsRequired()
            .HasPrecision(5, 2);
        
        builder.Property(q => q.DifficultyLevel)
            .IsRequired()
            .HasConversion<int>();
        
        builder.Property(q => q.IsActive)
            .HasDefaultValue(true);
        
        builder.Property(q => q.CreatedAt)
            .IsRequired();
        
        builder.Property(q => q.CreatedBy)
            .HasMaxLength(100);
        
        builder.Property(q => q.ModifiedBy)
            .HasMaxLength(100);
        
        builder.Property(q => q.DeletedBy)
            .HasMaxLength(100);
        
        builder.Property(q => q.IsDeleted)
            .HasDefaultValue(false);
        
        // Relationships
        builder.HasOne(q => q.Lesson)
            .WithMany(l => l.Questions)
            .HasForeignKey(q => q.LessonId)
            .OnDelete(DeleteBehavior.Restrict);
        
        // Indexes
        builder.HasIndex(q => q.LessonId);
        builder.HasIndex(q => q.QuestionType);
        builder.HasIndex(q => q.DifficultyLevel);
        builder.HasIndex(q => q.IsActive);
        builder.HasIndex(q => q.IsDeleted);
        
        // Query filter for soft delete
        builder.HasQueryFilter(q => !q.IsDeleted);
    }
}
