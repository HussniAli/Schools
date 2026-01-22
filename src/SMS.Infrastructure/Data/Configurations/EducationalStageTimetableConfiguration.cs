using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMS.Domain.Entities;

namespace SMS.Infrastructure.Data.Configurations;

public class EducationalStageTimetableConfiguration : IEntityTypeConfiguration<EducationalStageTimetable>
{
    public void Configure(EntityTypeBuilder<EducationalStageTimetable> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.FromTime)
            .IsRequired()
            .HasConversion(
                v => v.ToTimeSpan(),
                v => TimeOnly.FromTimeSpan(v));

        builder.Property(x => x.ToTime)
            .IsRequired()
            .HasConversion(
                v => v.ToTimeSpan(),
                v => TimeOnly.FromTimeSpan(v));

        builder.HasIndex(x => new { x.EducationalStageId, x.DayOfWeek, x.PeriodNo })
            .IsUnique()
            .HasDatabaseName("IX_Timetable_StageId_Day_Period");

        builder.HasOne(x => x.EducationalStage)
            .WithMany(s => s.Timetable)
            .HasForeignKey(x => x.EducationalStageId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
