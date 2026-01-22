using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMS.Domain.Entities;

namespace SMS.Infrastructure.Data.Configurations;

public class CourseConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> builder)
    {
        builder.HasKey(x => x.Id);

        // Properties
        builder.Property(x => x.BookNameAr)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.BookNameEn)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.EvaluationSystem)
            .IsRequired();

        builder.Property(x => x.BehavioralObjectives)
            .IsRequired();

        builder.Property(x => x.NumberOfSemesters)
            .IsRequired();

        builder.Property(x => x.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        // Relationships
        builder.HasOne(x => x.EducationalStage)
            .WithMany()
            .HasForeignKey(x => x.EducationalStageId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Grade)
            .WithMany()
            .HasForeignKey(x => x.GradeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Subject)
            .WithMany()
            .HasForeignKey(x => x.SubjectId)
            .OnDelete(DeleteBehavior.Restrict);

        // Indexes
        builder.HasIndex(x => x.EducationalStageId);
        builder.HasIndex(x => x.GradeId);
        builder.HasIndex(x => x.SubjectId);
        builder.HasIndex(x => x.IsActive);
    }
}
