using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMS.Domain.Entities;

namespace SMS.Infrastructure.Data.Configurations;

public class EducationalStageBreakConfiguration : IEntityTypeConfiguration<EducationalStageBreak>
{
    public void Configure(EntityTypeBuilder<EducationalStageBreak> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.StartTime)
            .IsRequired()
            .HasConversion(
                v => v.ToTimeSpan(),
                v => TimeOnly.FromTimeSpan(v));

        builder.Property(x => x.EndTime)
            .IsRequired()
            .HasConversion(
                v => v.ToTimeSpan(),
                v => TimeOnly.FromTimeSpan(v));

        builder.HasIndex(x => new { x.EducationalStageId, x.BreakNo })
            .IsUnique();

        builder.HasOne(x => x.EducationalStage)
            .WithMany(s => s.Breaks)
            .HasForeignKey(x => x.EducationalStageId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
