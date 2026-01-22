using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMS.Domain.Entities;

namespace SMS.Infrastructure.Data.Configurations;

public class EducationalStageConfiguration : IEntityTypeConfiguration<EducationalStage>
{
    public void Configure(EntityTypeBuilder<EducationalStage> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.NameAr)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.NameEn)
            .HasMaxLength(150);

        builder.Property(x => x.DayStart)
            .IsRequired()
            .HasConversion(
                v => v.ToTimeSpan(),
                v => TimeOnly.FromTimeSpan(v));

        builder.Property(x => x.DayEnd)
            .IsRequired()
            .HasConversion(
                v => v.ToTimeSpan(),
                v => TimeOnly.FromTimeSpan(v));

        builder.HasIndex(x => x.AcademicYearId);
        builder.HasIndex(x => new { x.AcademicYearId, x.StageOrder });

        builder.HasOne(x => x.AcademicYear)
            .WithMany()
            .HasForeignKey(x => x.AcademicYearId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Grades)
            .WithOne(g => g.EducationalStage)
            .HasForeignKey(g => g.EducationalStageId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.WorkingDays)
            .WithOne(w => w.EducationalStage)
            .HasForeignKey(w => w.EducationalStageId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.Breaks)
            .WithOne(b => b.EducationalStage)
            .HasForeignKey(b => b.EducationalStageId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.Timetable)
            .WithOne(t => t.EducationalStage)
            .HasForeignKey(t => t.EducationalStageId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
