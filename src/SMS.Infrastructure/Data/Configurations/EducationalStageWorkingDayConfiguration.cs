using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMS.Domain.Entities;

namespace SMS.Infrastructure.Data.Configurations;

public class EducationalStageWorkingDayConfiguration : IEntityTypeConfiguration<EducationalStageWorkingDay>
{
    public void Configure(EntityTypeBuilder<EducationalStageWorkingDay> builder)
    {
        builder.HasKey(x => x.Id);

        builder.HasIndex(x => new { x.EducationalStageId, x.DayOfWeek })
            .IsUnique();

        builder.HasOne(x => x.EducationalStage)
            .WithMany(s => s.WorkingDays)
            .HasForeignKey(x => x.EducationalStageId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
