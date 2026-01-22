using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMS.Domain.Entities;

namespace SMS.Infrastructure.Data.Configurations;

public class ExamLessonConfiguration : IEntityTypeConfiguration<ExamLesson>
{
    public void Configure(EntityTypeBuilder<ExamLesson> builder)
    {
        builder.ToTable("ExamLessons");
        
        // Composite primary key
        builder.HasKey(el => new { el.ExamId, el.LessonId });
        
        // Relationships
        builder.HasOne(el => el.Exam)
            .WithMany(e => e.ExamLessons)
            .HasForeignKey(el => el.ExamId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasOne(el => el.Lesson)
            .WithMany(l => l.Exams)
            .HasForeignKey(el => el.LessonId)
            .OnDelete(DeleteBehavior.Cascade);
        
        // Indexes
        builder.HasIndex(el => el.ExamId);
        builder.HasIndex(el => el.LessonId);
    }
}
